using System;
using System.Globalization;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace RealRim.Energy
{
	[StaticConstructorOnStartup]
	internal static class StartupValidator
	{
		static StartupValidator()
		{
			ThingDef reactor_def = DefDatabase<ThingDef>.GetNamedSilentFail("InfiniteChemreactor");
			if (reactor_def == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: required RimWorld 1.6 ThingDef InfiniteChemreactor was not found. The reactor patch cannot apply; no alternate-name or label guessing will be attempted.", 17352147);
				return;
			}

			if (reactor_def.GetCompProperties<CompProperties_InfiniteChemreactor>() == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor does not contain RealRim.Energy.CompProperties_InfiniteChemreactor after XML patching. The reactor is disabled.", 17352148);
			}
		}
	}

	public sealed class CompProperties_InfiniteChemreactor : CompProperties
	{
		public float units_per_day = 225f;
		public float input_power_watts = 20000f;
		public float room_heat_kw = 10f;
		public float heating_network_kw = 4f;
		public float output_buffer_capacity = 75f;
		public int output_batch_units = 25;

		public CompProperties_InfiniteChemreactor()
		{
			compClass = typeof(CompInfiniteChemreactor);
		}
	}

	public sealed class CompInfiniteChemreactor : ThingComp
	{
		private enum RimefellerOutputState
		{
			Unknown,
			Ready,
			NotConnected,
			NoFuelStorage,
			StorageUnavailable,
			InterfaceUnavailable,
		}

		private const int UPDATE_INTERVAL_TICKS = 60;
		private const float TICKS_PER_DAY = 60000f;
		private const float SECONDS_PER_DAY = 86400f;
		private const float RIMWORLD_HEAT_UNITS_PER_KW_SECOND = 1000f / 3025f;
		private const float CHEMFUEL_KG_PER_UNIT = 0.05f;
		private const float CHEMFUEL_DENSITY_KG_PER_LITER = 0.75f;
		private const float FLOAT_TOLERANCE = 0.001f;

		private float buffered_units;
		private float last_room_heat_kw;
		private float last_network_heat_kw;
		private string status_text = "Initializing";
		private bool configuration_valid;
		private bool rimefeller_loaded;
		private bool water_loaded;
		private CompPowerTrader power_comp;
		private CompFlickable flick_comp;
		private CompBreakdownable breakdown_comp;
		private ThingComp rimefeller_pipe_comp;
		private RimefellerApi rimefeller_api;
		private WaterApi water_api;
		private RimefellerOutputState rimefeller_output_state = RimefellerOutputState.Unknown;

		private CompProperties_InfiniteChemreactor getProperties()
		{
			return (CompProperties_InfiniteChemreactor)props;
		}

		public override void PostSpawnSetup(bool respawning_after_load)
		{
			base.PostSpawnSetup(respawning_after_load);
			power_comp = parent.TryGetComp<CompPowerTrader>();
			flick_comp = parent.TryGetComp<CompFlickable>();
			breakdown_comp = parent.TryGetComp<CompBreakdownable>();
			configuration_valid = validateConfiguration();
			rimefeller_api = RimefellerApi.create(out rimefeller_loaded);
			water_api = WaterApi.create(out water_loaded);
			rimefeller_pipe_comp = rimefeller_api?.findPipeComponent(parent as ThingWithComps);
			rimefeller_output_state = RimefellerOutputState.Unknown;

			if (power_comp == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor is missing CompPowerTrader; the reactor has been disabled.", 17352120);
				configuration_valid = false;
			}
			if (rimefeller_loaded && rimefeller_api != null && rimefeller_pipe_comp == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: Rimefeller is loaded, but InfiniteChemreactor is missing Rimefeller.CompPipe. Check patch application and load order.", 17352121);
			}
			if (water_loaded && water_api != null && !water_api.hasFluidNode(parent as ThingWithComps))
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: Water & Pumps is loaded, but InfiniteChemreactor is missing RealRim.WaterAndPumps.CompFluidNode. Check patch application and load order.", 17352122);
			}

			setPowerDemand(0f);
		}

		public override void PostDeSpawn(Map map, DestroyMode mode = DestroyMode.Vanish)
		{
			setPowerDemand(0f);
			rimefeller_pipe_comp = null;
			rimefeller_output_state = RimefellerOutputState.Unknown;
			base.PostDeSpawn(map, mode);
		}

		public override void PostExposeData()
		{
			base.PostExposeData();
			Scribe_Values.Look(ref buffered_units, "buffered_units", 0f);
		}

		public override void CompTick()
		{
			base.CompTick();
			if (parent.IsHashIntervalTick(UPDATE_INTERVAL_TICKS))
			{
				tickReactor(UPDATE_INTERVAL_TICKS);
			}
		}

		public override string CompInspectStringExtra()
		{
			CompProperties_InfiniteChemreactor reactor_properties = getProperties();
			float kg_per_day = reactor_properties.units_per_day * CHEMFUEL_KG_PER_UNIT;
			float liters_per_day = kg_per_day / CHEMFUEL_DENSITY_KG_PER_LITER;
			string output_mode = rimefeller_loaded ? "Rimefeller pipe network" : "chemfuel item stacks";
			string heat_line = water_loaded
				? string.Format(CultureInfo.InvariantCulture, "Heat: {0:0.0} kW to room, {1:0.0} kW accepted by heating network", last_room_heat_kw, last_network_heat_kw)
				: string.Format(CultureInfo.InvariantCulture, "Heat: {0:0.0} kW to room", last_room_heat_kw);

			return string.Format(
				CultureInfo.InvariantCulture,
				"Status: {0}\nElectrical input: {1:0.0} kW\nChemfuel output: {2:0.#} units/day ({3:0.00} kg/day, about {4:0.0} L/day)\nConversion efficiency: about 30%\n{5}\nOutput: {6}\nInternal output buffer: {7:0.0}/{8:0.#} units",
				status_text,
				reactor_properties.input_power_watts / 1000f,
				reactor_properties.units_per_day,
				kg_per_day,
				liters_per_day,
				heat_line,
				output_mode,
				buffered_units,
				reactor_properties.output_buffer_capacity);
		}

		private bool validateConfiguration()
		{
			CompProperties_InfiniteChemreactor reactor_properties = getProperties();
			bool valid = true;
			valid &= validatePositive(nameof(reactor_properties.units_per_day), reactor_properties.units_per_day, 17352123);
			valid &= validatePositive(nameof(reactor_properties.input_power_watts), reactor_properties.input_power_watts, 17352124);
			valid &= validateNonnegative(nameof(reactor_properties.room_heat_kw), reactor_properties.room_heat_kw, 17352125);
			valid &= validateNonnegative(nameof(reactor_properties.heating_network_kw), reactor_properties.heating_network_kw, 17352126);
			valid &= validatePositive(nameof(reactor_properties.output_buffer_capacity), reactor_properties.output_buffer_capacity, 17352127);
			if (reactor_properties.output_batch_units <= 0)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor output_batch_units must be greater than zero.", 17352128);
				valid = false;
			}
			buffered_units = Mathf.Clamp(buffered_units, 0f, Mathf.Max(0f, reactor_properties.output_buffer_capacity));
			return valid;
		}

		private static bool validatePositive(string field_name, float value, int log_key)
		{
			if (value > 0f && !float.IsNaN(value) && !float.IsInfinity(value))
			{
				return true;
			}
			Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor " + field_name + " must be finite and greater than zero.", log_key);
			return false;
		}

		private static bool validateNonnegative(string field_name, float value, int log_key)
		{
			if (value >= 0f && !float.IsNaN(value) && !float.IsInfinity(value))
			{
				return true;
			}
			Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor " + field_name + " must be finite and nonnegative.", log_key);
			return false;
		}

		private void tickReactor(int elapsed_ticks)
		{
			flushBufferedOutput();
			last_room_heat_kw = 0f;
			last_network_heat_kw = 0f;

			if (!configuration_valid)
			{
				stopReactor("Configuration error");
				return;
			}
			if (flick_comp != null && !flick_comp.SwitchIsOn)
			{
				stopReactor("Switched off");
				return;
			}
			if (breakdown_comp != null && breakdown_comp.BrokenDown)
			{
				stopReactor("Broken down");
				return;
			}

			CompProperties_InfiniteChemreactor reactor_properties = getProperties();
			if (buffered_units >= reactor_properties.output_buffer_capacity - FLOAT_TOLERANCE)
			{
				stopReactor(getBlockedStatus());
				return;
			}

			setPowerDemand(reactor_properties.input_power_watts);
			if (!power_comp.PowerOn)
			{
				status_text = "No power";
				return;
			}

			float elapsed_seconds = elapsed_ticks * SECONDS_PER_DAY / TICKS_PER_DAY;
			buffered_units = Mathf.Min(
				reactor_properties.output_buffer_capacity,
				buffered_units + reactor_properties.units_per_day * elapsed_ticks / TICKS_PER_DAY);

			float requested_kj = reactor_properties.heating_network_kw * elapsed_seconds;
			float accepted_kj = addHeatingNetworkEnergy(requested_kj);
			last_network_heat_kw = elapsed_seconds > 0f ? accepted_kj / elapsed_seconds : 0f;
			last_room_heat_kw = reactor_properties.room_heat_kw + Mathf.Max(0f, reactor_properties.heating_network_kw - last_network_heat_kw);
			GenTemperature.PushHeat(parent, last_room_heat_kw * RIMWORLD_HEAT_UNITS_PER_KW_SECOND * elapsed_seconds);

			flushBufferedOutput();
			if (buffered_units >= reactor_properties.output_buffer_capacity - FLOAT_TOLERANCE)
			{
				stopReactor(getBlockedStatus());
				return;
			}
			status_text = "Running";
		}

		private string getBlockedStatus()
		{
			return rimefeller_loaded ? getRimefellerBlockedStatus() : "Output blocked: no free item placement space";
		}

		private void stopReactor(string reason)
		{
			setPowerDemand(0f);
			status_text = reason;
			last_room_heat_kw = 0f;
			last_network_heat_kw = 0f;
		}

		private void setPowerDemand(float watts)
		{
			if (power_comp != null)
			{
				power_comp.PowerOutput = -Mathf.Max(0f, watts);
			}
		}

		private void flushBufferedOutput()
		{
			if (buffered_units < FLOAT_TOLERANCE || parent.Map == null)
			{
				return;
			}
			if (rimefeller_loaded)
			{
				float accepted_units = injectRimefeller(buffered_units, out rimefeller_output_state);
				buffered_units = Mathf.Max(0f, buffered_units - accepted_units);
				return;
			}

			int batch_units = getProperties().output_batch_units;
			while (buffered_units + FLOAT_TOLERANCE >= batch_units)
			{
				if (!placeChemfuelBatch(batch_units))
				{
					return;
				}
				buffered_units = Mathf.Max(0f, buffered_units - batch_units);
			}
		}

		private bool placeChemfuelBatch(int count)
		{
			ThingDef chemfuel_def = DefDatabase<ThingDef>.GetNamedSilentFail("Chemfuel");
			if (chemfuel_def == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: required ThingDef Chemfuel was not found; InfiniteChemreactor output is disabled.", 17352129);
				return false;
			}
			if (count > chemfuel_def.stackLimit)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: InfiniteChemreactor output_batch_units exceeds Chemfuel.stackLimit; output is disabled to prevent item loss.", 17352130);
				return false;
			}

			Thing chemfuel = ThingMaker.MakeThing(chemfuel_def);
			chemfuel.stackCount = count;
			IntVec3 output_cell = parent.InteractionCell;
			if (!output_cell.IsValid || !output_cell.InBounds(parent.Map))
			{
				output_cell = parent.Position;
			}
			return GenPlace.TryPlaceThing(chemfuel, output_cell, parent.Map, ThingPlaceMode.Near);
		}

		private float addHeatingNetworkEnergy(float requested_kj)
		{
			return water_loaded && water_api != null && requested_kj > 0f
				? water_api.addThermalEnergy(parent, requested_kj)
				: 0f;
		}

		private float injectRimefeller(float requested_units, out RimefellerOutputState output_state)
		{
			output_state = RimefellerOutputState.InterfaceUnavailable;
			if (requested_units <= 0f || rimefeller_api == null || rimefeller_pipe_comp == null)
			{
				return 0f;
			}

			object pipe_net = rimefeller_api.getPipeNet(rimefeller_pipe_comp);
			if (pipe_net == null)
			{
				output_state = RimefellerOutputState.NotConnected;
				return 0f;
			}
			if (!rimefeller_api.hasFuelStorage(pipe_net))
			{
				output_state = RimefellerOutputState.NoFuelStorage;
				return 0f;
			}

			float remaining_units = rimefeller_api.pushFuel(pipe_net, requested_units);
			float accepted_units = requested_units - Mathf.Clamp(remaining_units, 0f, requested_units);
			output_state = accepted_units > FLOAT_TOLERANCE
				? RimefellerOutputState.Ready
				: RimefellerOutputState.StorageUnavailable;
			return accepted_units;
		}

		private string getRimefellerBlockedStatus()
		{
			switch (rimefeller_output_state)
			{
				case RimefellerOutputState.NotConnected:
					return "Output blocked: not connected to a Rimefeller pipe network";
				case RimefellerOutputState.NoFuelStorage:
					return "Output blocked: connected Rimefeller network has no chemfuel storage";
				case RimefellerOutputState.StorageUnavailable:
					return "Output blocked: connected chemfuel storage is full or not accepting input";
				case RimefellerOutputState.InterfaceUnavailable:
					return "Output blocked: Rimefeller integration error";
				default:
					return "Output blocked: Rimefeller output unavailable";
			}
		}
	}

	internal sealed class RimefellerApi
	{
		private const string ASSEMBLY_NAME = "Rimefeller";
		private const string PIPE_COMPONENT_TYPE_NAME = "Rimefeller.CompPipe";
		private const string PIPELINE_NET_TYPE_NAME = "Rimefeller.PipelineNet";

		private readonly Type pipe_component_type;
		private readonly PropertyInfo pipe_net_property;
		private readonly PropertyInfo any_fuel_storage_property;
		private readonly MethodInfo push_fuel_method;

		private RimefellerApi(Type pipe_component_type, PropertyInfo pipe_net_property, PropertyInfo any_fuel_storage_property, MethodInfo push_fuel_method)
		{
			this.pipe_component_type = pipe_component_type;
			this.pipe_net_property = pipe_net_property;
			this.any_fuel_storage_property = any_fuel_storage_property;
			this.push_fuel_method = push_fuel_method;
		}

		public static RimefellerApi create(out bool assembly_loaded)
		{
			Assembly assembly = OptionalApiUtility.findAssembly(ASSEMBLY_NAME);
			assembly_loaded = assembly != null;
			if (!assembly_loaded)
			{
				return null;
			}

			Type pipe_component_type = OptionalApiUtility.requireType(assembly, PIPE_COMPONENT_TYPE_NAME, 17352131);
			Type pipeline_net_type = OptionalApiUtility.requireType(assembly, PIPELINE_NET_TYPE_NAME, 17352132);
			if (pipe_component_type == null || pipeline_net_type == null)
			{
				return null;
			}

			PropertyInfo pipe_net_property = pipe_component_type.GetProperty("pipeNet", BindingFlags.Instance | BindingFlags.Public);
			if (pipe_net_property == null || !pipe_net_property.CanRead || pipe_net_property.PropertyType != pipeline_net_type)
			{
				OptionalApiUtility.logMissingMember(PIPE_COMPONENT_TYPE_NAME + ".pipeNet : " + PIPELINE_NET_TYPE_NAME, 17352133);
				return null;
			}
			PropertyInfo any_fuel_storage_property = pipeline_net_type.GetProperty("AnyFuelStorage", BindingFlags.Instance | BindingFlags.Public);
			if (any_fuel_storage_property == null || !any_fuel_storage_property.CanRead || any_fuel_storage_property.PropertyType != typeof(bool))
			{
				OptionalApiUtility.logMissingMember(PIPELINE_NET_TYPE_NAME + ".AnyFuelStorage : System.Boolean", 17352134);
				return null;
			}
			MethodInfo push_fuel_method = pipeline_net_type.GetMethod("PushFuel", BindingFlags.Instance | BindingFlags.Public, null, new[] { typeof(float) }, null);
			if (push_fuel_method == null || push_fuel_method.ReturnType != typeof(float))
			{
				OptionalApiUtility.logMissingMember(PIPELINE_NET_TYPE_NAME + ".PushFuel(System.Single) : System.Single", 17352135);
				return null;
			}
			return new RimefellerApi(pipe_component_type, pipe_net_property, any_fuel_storage_property, push_fuel_method);
		}

		public ThingComp findPipeComponent(ThingWithComps thing)
		{
			if (thing == null)
			{
				return null;
			}
			for (int index = 0; index < thing.AllComps.Count; index++)
			{
				ThingComp component = thing.AllComps[index];
				if (component != null && component.GetType() == pipe_component_type)
				{
					return component;
				}
			}
			return null;
		}

		public object getPipeNet(ThingComp pipe_component)
		{
			try
			{
				return pipe_net_property.GetValue(pipe_component, null);
			}
			catch (Exception exception)
			{
				OptionalApiUtility.logInvocationError(PIPE_COMPONENT_TYPE_NAME + ".pipeNet", exception, 17352136);
				return null;
			}
		}

		public bool hasFuelStorage(object pipe_net)
		{
			try
			{
				return (bool)any_fuel_storage_property.GetValue(pipe_net, null);
			}
			catch (Exception exception)
			{
				OptionalApiUtility.logInvocationError(PIPELINE_NET_TYPE_NAME + ".AnyFuelStorage", exception, 17352137);
				return false;
			}
		}

		public float pushFuel(object pipe_net, float requested_units)
		{
			try
			{
				return (float)push_fuel_method.Invoke(pipe_net, new object[] { requested_units });
			}
			catch (Exception exception)
			{
				OptionalApiUtility.logInvocationError(PIPELINE_NET_TYPE_NAME + ".PushFuel(System.Single)", exception, 17352138);
				return requested_units;
			}
		}
	}

	internal sealed class WaterApi
	{
		private const string ASSEMBLY_NAME = "RealRim.WaterAndPumps";
		private const string FLUID_UTILITY_TYPE_NAME = "RealRim.WaterAndPumps.FluidUtility";
		private const string FLUID_NETWORK_TYPE_ENUM_NAME = "RealRim.WaterAndPumps.FluidNetworkType";
		private const string FLUID_NETWORK_TYPE_NAME = "RealRim.WaterAndPumps.FluidNetwork";
		private const string FLUID_NODE_TYPE_NAME = "RealRim.WaterAndPumps.CompFluidNode";

		private readonly Type fluid_node_type;
		private readonly object heating_network_type;
		private readonly MethodInfo get_network_method;
		private readonly MethodInfo add_thermal_energy_method;

		private WaterApi(Type fluid_node_type, object heating_network_type, MethodInfo get_network_method, MethodInfo add_thermal_energy_method)
		{
			this.fluid_node_type = fluid_node_type;
			this.heating_network_type = heating_network_type;
			this.get_network_method = get_network_method;
			this.add_thermal_energy_method = add_thermal_energy_method;
		}

		public static WaterApi create(out bool assembly_loaded)
		{
			Assembly assembly = OptionalApiUtility.findAssembly(ASSEMBLY_NAME);
			assembly_loaded = assembly != null;
			if (!assembly_loaded)
			{
				return null;
			}

			Type utility_type = OptionalApiUtility.requireType(assembly, FLUID_UTILITY_TYPE_NAME, 17352139);
			Type network_type_enum = OptionalApiUtility.requireType(assembly, FLUID_NETWORK_TYPE_ENUM_NAME, 17352140);
			Type network_type = OptionalApiUtility.requireType(assembly, FLUID_NETWORK_TYPE_NAME, 17352141);
			Type node_type = OptionalApiUtility.requireType(assembly, FLUID_NODE_TYPE_NAME, 17352142);
			if (utility_type == null || network_type_enum == null || network_type == null || node_type == null)
			{
				return null;
			}
			if (!network_type_enum.IsEnum || !Enum.IsDefined(network_type_enum, "Heating"))
			{
				OptionalApiUtility.logMissingMember(FLUID_NETWORK_TYPE_ENUM_NAME + ".Heating", 17352143);
				return null;
			}

			MethodInfo get_network_method = utility_type.GetMethod("getNetwork", BindingFlags.Static | BindingFlags.Public, null, new[] { typeof(Thing), network_type_enum }, null);
			if (get_network_method == null || get_network_method.ReturnType != network_type)
			{
				OptionalApiUtility.logMissingMember(FLUID_UTILITY_TYPE_NAME + ".getNetwork(Verse.Thing, " + FLUID_NETWORK_TYPE_ENUM_NAME + ") : " + FLUID_NETWORK_TYPE_NAME, 17352144);
				return null;
			}
			MethodInfo add_energy_method = network_type.GetMethod("addThermalEnergy", BindingFlags.Instance | BindingFlags.Public, null, new[] { typeof(float) }, null);
			if (add_energy_method == null || add_energy_method.ReturnType != typeof(float))
			{
				OptionalApiUtility.logMissingMember(FLUID_NETWORK_TYPE_NAME + ".addThermalEnergy(System.Single) : System.Single", 17352145);
				return null;
			}
			return new WaterApi(node_type, Enum.Parse(network_type_enum, "Heating"), get_network_method, add_energy_method);
		}

		public bool hasFluidNode(ThingWithComps thing)
		{
			if (thing == null)
			{
				return false;
			}
			for (int index = 0; index < thing.AllComps.Count; index++)
			{
				ThingComp component = thing.AllComps[index];
				if (component != null && component.GetType() == fluid_node_type)
				{
					return true;
				}
			}
			return false;
		}

		public float addThermalEnergy(Thing thing, float requested_kj)
		{
			try
			{
				object network = get_network_method.Invoke(null, new[] { thing, heating_network_type });
				if (network == null)
				{
					return 0f;
				}
				float accepted_kj = (float)add_thermal_energy_method.Invoke(network, new object[] { requested_kj });
				return Mathf.Clamp(accepted_kj, 0f, requested_kj);
			}
			catch (Exception exception)
			{
				OptionalApiUtility.logInvocationError(FLUID_NETWORK_TYPE_NAME + ".addThermalEnergy(System.Single)", exception, 17352146);
				return 0f;
			}
		}
	}

	internal static class OptionalApiUtility
	{
		public static Assembly findAssembly(string simple_name)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int index = 0; index < assemblies.Length; index++)
			{
				if (string.Equals(assemblies[index].GetName().Name, simple_name, StringComparison.OrdinalIgnoreCase))
				{
					return assemblies[index];
				}
			}
			return null;
		}

		public static Type requireType(Assembly assembly, string full_name, int log_key)
		{
			Type type = assembly.GetType(full_name, false);
			if (type == null)
			{
				Log.ErrorOnce("[RealRim] Energy & Generators: required optional-mod type was not found: " + full_name + ". Integration is disabled; no fallback member guessing will be attempted.", log_key);
			}
			return type;
		}

		public static void logMissingMember(string signature, int log_key)
		{
			Log.ErrorOnce("[RealRim] Energy & Generators: required optional-mod member was not found or had the wrong signature: " + signature + ". Integration is disabled; no fallback member guessing will be attempted.", log_key);
		}

		public static void logInvocationError(string signature, Exception exception, int log_key)
		{
			Exception actual_exception = exception is TargetInvocationException && exception.InnerException != null
				? exception.InnerException
				: exception;
			Log.ErrorOnce("[RealRim] Energy & Generators: optional-mod member failed: " + signature + ". " + actual_exception.GetType().Name + ": " + actual_exception.Message, log_key);
		}
	}
}
