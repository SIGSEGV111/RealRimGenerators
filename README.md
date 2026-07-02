# [RealRim] Energy & Generators

[RealRim] Energy & Generators is a broad rebalance of RimWorld's early industrial power infrastructure.

It overhauls vanilla generators, solar panels, engines, alternators, batteries, and related research. Engine Industries, Vanilla Vehicles Expanded, and optional Rimefeller content are tied together into a more coherent progression built around explicit mechanical and electrical hardware.

The goal is to make colony power generation feel industrial instead of abstract: generators need actual machinery, vehicle electrical parts matter outside vehicles, research progression is more explicit, and Rimefeller no longer labels every stored fuel amount as liters in the UI.

---

## Requirements

### Required
- Engine Industries
- Vanilla Vehicles Expanded
- Simple Chains: Steel
- Dubs Skylights

### Optional compatibility
- Dubs Rimefeller
- Dubs Bad Hygiene
- [RealRim] Water & Pumps

### Recommended load order
- Engine Industries
- Vanilla Vehicles Expanded
- Simple Chains: Steel
- Dubs Skylights
- Dubs Rimefeller
- Dubs Bad Hygiene
- [RealRim] Energy & Generators

---

## What this mod changes


## Engine Industries integration

### Engine ratings and roles
- `EngineSteam`: about `8 hp / 6 kW`, for stationary external-combustion duty.
- `EngineLight`: about `22 hp / 16 kW`, for compact vehicles and light generator sets.
- `EngineMedium`: about `120 hp / 90 kW`, comparable to a modern road-vehicle engine.
- `EngineHeavy`: about `300 hp / 224 kW`, comparable to a truck or bus engine.
- `EngineTurbine`: about `1000 hp / 750 kW`, for tanks, turbine locomotives, and other high-power ground vehicles.
- `EngineJet`: about `20 kN` dry thrust, for aircraft rather than shaft-drive generator duty.

Medium, heavy, turbine, and jet engines also receive scaled costs and updated descriptions to better reflect their intended real-world roles.

---

## Vanilla power generation

### Wood-Fired Generator
- Build cost: `50x Steel`, `1x ComponentIndustrial`, `1x EngineSteam`, `1x VVE_CarAlternator`.
- Power output: `2,000 W`.
- Fuel capacity: `450` wood.
- Fuel consumption: `225` wood per day.

### Chemfuel Powered Generator
- Build cost: `20x Steel`, `1x ComponentIndustrial`, `10x Chemfuel`, `1x EngineLight`, `1x VVE_CarAlternator`.
- Power output: `14,500 W`.
- Fuel capacity: `200` chemfuel.
- Fuel consumption: `2,150` chemfuel per day.

### Geothermal Generator
- Geothermal power research also requires the new `generators` project and costs `800` research.
- Build cost: `600x Steel`, `1x ComponentIndustrial`, `1x EngineSteam`, `1x VVE_CarAlternator`.
- Power output: `5,000 W`.

### New research: Generators
- Cost: `2000`
- Requires: `Electricity`, `Smithing`
- Sits between early electricity and geothermal infrastructure in the main research tree.

### Alternators and motors
- Renamed from the old alternator-only research.
- Moved from the Vehicles tab to the main research tab.
- Covers alternators, starter motors, pump motors, and related control gear.
- Still gates `VVE_BasicVehicles`.
- Also gates Dubs Bad Hygiene `Electric Pumps` when that mod is active.

---


## Solar power

Real photovoltaic systems rely on semiconductor materials, most commonly high-purity silicon. This mod adds a simple crafted semiconductor part to represent that layer in colony-scale solar construction.

### Semiconductor pane
- New crafted resource: `RR_SemiconductorPane`
- Crafted at: `TableFabrication`
- Work: `300`
- Ingredients:
  - `5x Steel`
  - `1x GlassPane` or `1x Glass`
  - `1x Silver`
  - `5x Chemfuel`

### Semiconductor panes x10
- Produces: `10x RR_SemiconductorPane`
- Crafted at: `TableFabrication`
- Work: `2700` (nine times the single-pane recipe)
- Ingredients:
  - `50x Steel`
  - `10x GlassPane` or `10x Glass`
  - `10x Silver`
  - `50x Chemfuel`

### Solar Generator
- Keeps the same build work
- Changes build cost to:
  - `50x Steel`
  - `4x RR_SemiconductorPane`
  - `4x GlassPane`
  - `1x ComponentIndustrial`
- Lowers max output to `800 W`

### Solar roofing (Expanded Roofing / scalable solar roofing)
- Keeps the same build work
- Changes build cost to:
  - `5x Steel`
  - `1x RR_SemiconductorPane`
  - `1x GlassPane`
- Keeps the mod's native output of `200 W` per solar roof tile

---

## Chemfuel economy

### Chemfuel item value
- Reduces the market value of chemfuel to `0.36`.

This changes the trade value basis of chemfuel without changing the base item weight.

---

## Rimefeller compatibility

These changes only apply when **Dubs Rimefeller** is active.

### FuelPowerplant
- Build cost: `50x Steel`, `1x ComponentIndustrial`, `10x Chemfuel`, `1x EngineMedium`, `2x VVE_CarAlternator`.
- Power output: `82,000 W`.
- Fuel rate: `10,800`.

### LargeFuelPowerplant
- Build cost: `400x Steel`, `2x ComponentIndustrial`, `50x Chemfuel`, `2x EngineHeavy`, `8x VVE_CarAlternator`.
- Power output: `400,000 W`.
- Fuel rate: `45,000`.

### CrudeCracker
- Increases production to `5` per second.

### FuelStorage
- Increases storage capacity to `180000`.

### OilStorage
- Increases storage capacity to `250000`.

### OilWell
- Adds `ShallowCapacity = 4000` to the oil derrick comp.

### DeepOilWell
- Adds `DeepCapacity = 8000` to the oil derrick comp.

### Rimefeller UI labels
- Overrides the Rimefeller keyed language strings so fuel and oil amounts are shown as **units** instead of **liters**.
- Includes language overrides for all language folders currently shipped by Rimefeller in this mod.

---

---
## Vanilla Vehicles Expanded integration

### Alternator
- Renamed `VVE_CarAlternator` to **alternator**.
- Changes the default VVE alternator recipe to:
	- `50x` any metal or wood structural material
	- `10x Silver`
	- `10x Owl_Iron`
	- `10x Chemfuel`
	- `5x WDCoal`
	- `400` work on `VVE_GarageBench`
- Adds additional alternator recipes:
	- `MachiningTable`: `320` work
	- `FueledSmithy` / `ElectricSmithy`: `2000` work
- Adds a dedicated `RR_Alternators` research project, now labeled **alternators and motors**.
- Makes `VVE_BasicVehicles` require `RR_Alternators`.

### Lead-acid battery
- Renames `VVE_CarBattery` to **large lead-acid battery**.
- Changes the recipe to:
	- `1000x Chemfuel`
	- `300x Steel`
	- `1x ComponentIndustrial`
	- `10x Silver`
	- `50` work

### Wind power
- Windmills and wind turbines require `1x VVE_CarAlternator`.
- Removes `ComponentIndustrial` from their build cost.


## Notes

- The mod uses XML patches, keyed language overrides, and a small compiled component for the Infinite chemreactor.
- Rimefeller support is soft-compatible. When it is installed, the integration uses only the verified public `CompPipe.pipeNet`, `PipelineNet.AnyFuelStorage`, and `PipelineNet.PushFuel(float)` API. Missing or changed API members produce a red error and disable the integration; no guessed fallback is attempted.
- Generator recipes and values are documented here exactly as they are currently patched by the mod.


Both semiconductor pane recipes accept either Dubs Skylights glass panes or Glass+Lights glass when both definitions exist. If Open The Windows removes GlassPane, the recipe automatically uses Glass only. The recipe compatibility operations are independent from optional building-cost patches.

---

## Bulk biofuel refining

### Organics to chemfuel x10
- Available at the `BiofuelRefinery`.
- Consumes `35` nutrition worth of valid organic feedstock.
- Produces `350x Chemfuel`.
- Keeps the vanilla recipe's `2500` work amount.
- The description explains that most of the elapsed work represents the chemical reaction inside the refinery vessel, so a larger charge does not take longer to process.

### Fecal sludge to chemfuel x10
- Added only when **Dubs Bad Hygiene** is active.
- Available at the `BiofuelRefinery`.
- Consumes `750x FecalSludge`.
- Produces `350x Chemfuel`.
- Keeps Dubs Bad Hygiene's `3000` work amount.
- Uses the same chemical-reaction explanation as the organic bulk recipe.

---

## Vanilla Vehicles Expanded fuel realism

### Conversion and world-scale assumptions
- One chemfuel unit is treated as `0.05 kg`.
- Chemfuel is treated as a gasoline-like liquid with a density of `0.75 kg/L`, giving `15 chemfuel units per liter`.
- RimWorld does not define a canonical physical length for a world tile. This patch uses `5 km per tile` as a gameplay calibration.
- Ground and sea consumption is calibrated at the vehicle's base world speed on a path-cost multiplier of `1`. Vehicle Framework consumes caravan fuel per tick, so fast roads reduce and difficult terrain increases effective fuel used per kilometer.
- Local-map `fuelConsumptionRate` values remain unchanged. The patch changes `fuelConsumptionWorldMultiplier` for caravan travel and the launcher multiplier for aircraft.
- Vehicle Framework settings that were manually overridden by the player take precedence over XML defaults. Reset the affected vehicle in Vehicle Framework's mod settings if an old override remains active.

### Tier 1 — approximately 1970-era efficiency

| Vehicle | Target consumption | Tank | Chemfuel units | Nominal range |
|---|---:|---:|---:|---:|
| Bang Bus | 16 L/100 km | 70 L | 1,050 | 438 km |
| Bunsen | 100 L/100 km | 450 L | 6,750 | 450 km |
| Dinghy | 20 L/100 km | 50 L | 750 | 250 km |
| Dirtbike | 6 L/100 km | 15 L | 225 | 250 km |
| Frog | 300 L/100 km equivalent | 500 L | 7,500 | 167 km |
| Highwayman | 75 L/100 km | 460 L | 6,900 | 613 km |
| Mule | 28 L/100 km | 200 L | 3,000 | 714 km |
| Prowler | 18 L/100 km | 90 L | 1,350 | 500 km |
| Roadkill | 250 L/100 km | 1,400 L | 21,000 | 560 km |
| Scytheman | 35 L/100 km | 200 L | 3,000 | 571 km |
| Toad | 700 L/100 km equivalent | 1,500 L | 22,500 | 214 km |
| Traveller | 14 L/100 km | 70 L | 1,050 | 500 km |

### Tier 2 — approximately 2010-era efficiency

| Vehicle | Target consumption | Tank | Chemfuel units | Nominal range |
|---|---:|---:|---:|---:|
| Bulldog | 250 L/100 km | 1,200 L | 18,000 | 480 km |
| Charley | 4.5 L/100 km | 20 L | 300 | 444 km |
| Mosquito | 200 L/100 km equivalent | 700 L | 10,500 | 350 km |
| Roadrunner | 25 L/100 km | 150 L | 2,250 | 600 km |
| Smuggler | 100 L/100 km equivalent | 2,000 L | 30,000 | 2,000 km |
| Snatcher | 10 L/100 km | 80 L | 1,200 | 800 km |
| Tango | 55 L/100 km | 400 L | 6,000 | 727 km |
| Trawler | 80 L/100 km | 1,000 L | 15,000 | 1,250 km |
| Wagon | 8 L/100 km | 70 L | 1,050 | 875 km |
| Warbird | 400 L/100 km equivalent | 3,000 L | 45,000 | 750 km |
| Wisent | 35 L/100 km | 300 L | 4,500 | 857 km |

The Roadrunner's original `120`-unit tank is replaced with the requested `150 L` tank, which equals `2,250` chemfuel units at the conversion above. Other capacities are class-specific rather than applying the same volume to motorcycles, armored vehicles, boats, and aircraft.

---

## Infinite chemreactor

The vanilla quest-only **Infinite chemreactor** is converted into a normal buildable production machine.

### Construction and research
- Build category: `Production`
- Cost:
  - `300x Steel`
  - `50x Plasteel`
  - `12x ComponentIndustrial`
- Construction skill: `10`
- New research: `industrial chemfuel synthesis`
  - Cost: `3000`
  - Tech level: `Industrial`
  - Prerequisite: vanilla `BiofuelRefining` (Chemfuel refining)

### Energy and production
- Electrical demand while operating: `20,000 W`
- Chemfuel production: `225 units/day`
- Chemfuel mass basis: `0.05 kg` per unit
- Chemical output: `11.25 kg/day`, approximately `15 L/day`
- Assumed gasoline-like lower heating value: approximately `46 MJ/kg`
- Effective electrical-to-chemical conversion efficiency: approximately `30%`
- Direct room heat: `10 kW` (`50%` of electrical input)
- Recoverable heating-network output: up to `4 kW` (`20%` of electrical input)
- If the heating network cannot accept the full `4 kW`, the rejected portion is released into the room instead.

### Operation and status
- The building displays its current operating state, electrical demand, output rate, conversion efficiency, heat routing, output mode, and internal buffer in the inspect pane.
- It shuts down instead of consuming power when switched off, broken down, unpowered, or unable to discharge its internal chemfuel buffer.
- Without Dubs Rimefeller, it places chemfuel stacks in `25`-unit batches.

### Optional integrations
- **[RealRim] Water & Pumps:** adds a heating-network port. Up to `4 kW` of process heat is transferred to the connected heating network.
- **Dubs Rimefeller:** adds a Rimefeller pipe component and sends production directly to connected chemfuel storage instead of creating item stacks.

---

## Building from source

Requirements:

- .NET SDK with support for SDK-style projects
- Internet access for the initial NuGet restore, unless the packages are already cached

Build from the mod root:

```bash
./build.sh
```

Build directly from `Source/`:

```bash
(
	cd Source/
	dotnet build -c Release
)
```

Build through the solution:

```bash
dotnet build RealRim.Energy.sln -c Release
```

The compiled DLL and portable PDB are written directly to `Assemblies/`.
`build.sh` removes stale build output first and verifies that `VERSION` matches
`About/About.xml` before compiling.

Create a release archive:

```bash
./package.sh
```

The default output is `../RealRimEnergyGenerators-<version>.tar.xz`.

## Versioning and patches

- `VERSION` is the canonical version used by the C# project and packaging script.
- `About/About.xml` contains the same version for RimWorld and is checked by `build.sh`.
- Every update increments the semantic-version patch component.
- Every distributed update includes a Git patch against the immediately previous version.
