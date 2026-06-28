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
- `EngineHeavy`: about `240 hp / 180 kW`, comparable to a truck or bus engine.
- `EngineTurbine`: about `1000 hp / 750 kW`, for tanks, turbine locomotives, and other high-power ground vehicles.
- `EngineJet`: about `20 kN` dry thrust, for aircraft rather than shaft-drive generator duty.

Medium, heavy, turbine, and jet engines also receive scaled costs and updated descriptions to better reflect their intended real-world roles.

---

## Vanilla power generation

### Wood-Fired Generator
- Removes `ComponentIndustrial` from the build cost.
- Adds `1x EngineSteam`.
- Adds `1x VVE_CarAlternator`.
- Keeps power output at `2500 W`.
- Sets fuel capacity to `188` wood.
- Sets fuel consumption to `188` wood per day.

### Chemfuel Powered Generator
- Removes `ComponentIndustrial` from the build cost.
- Adds `1x EngineLight`.
- Adds `1x VVE_CarAlternator`.
- Raises power output to `15,000 W` to match a light-engine generator set.
- Increases fuel capacity to `200` chemfuel.
- Increases fuel consumption to `200` chemfuel per day.

### Geothermal Generator
- Geothermal power research now also requires the new `generators` project.
- Geothermal power research cost is reduced to `800`.
- Removes `ComponentIndustrial` from the build cost.
- Adds `400x Steel`.
- Adds `1x EngineSteam`.
- Adds `2x VVE_CarAlternator`.
- Keeps power output at `5,000 W`.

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
  - `5x Silver`
  - `5x Chemfuel`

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
- Removes `ComponentIndustrial` from the build cost.
- Adds `1x EngineMedium`.
- Adds `1x VVE_CarAlternator`.
- Raises power output to `80,000 W`, matching a medium-engine generator set.
- Increases fuel rate to `1600`.

### LargeFuelPowerplant
- Removes `ComponentIndustrial` from the build cost.
- Adds `3x EngineHeavy`.
- Adds `3x VVE_CarAlternator`.
- Raises power output to `480,000 W`, matching a three-heavy-engine generator set.
- Increases fuel rate to `6666`.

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

- The mod uses XML patches plus keyed language overrides.
- Rimefeller support is soft-compatible. Nothing fails if Rimefeller is not installed.
- Generator recipes and values are documented here exactly as they are currently patched by the mod.


The semiconductor pane recipe accepts either Dubs Skylights glass panes or Glass+Lights glass when both definitions exist. If Open The Windows removes GlassPane, the recipe automatically uses Glass only. The recipe compatibility operations are independent from optional building-cost patches.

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
