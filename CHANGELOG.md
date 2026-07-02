# Changelog

The canonical mod version is stored in `VERSION`. Every update increments the
patch component and is accompanied by a Git patch against the immediately
preceding version.

## 1.0.11 - 2026-07-02

- Added a ten-pane semiconductor batch recipe at the fabrication bench.
- The batch consumes ten times the single-pane ingredients, produces ten panes, and uses nine times the work.
- Extended Glass+Lights and Open The Windows compatibility to the new batch recipe.
- Corrected the README's documented Silver cost for the single-pane recipe to match the definition.

## 1.0.10 - 2026-07-02

- Replaced all Rimefeller storage scanning and numeric-member mutation fallbacks with the verified public pipeline API.
- Replaced Water & Pumps adjacency and component-lifecycle fallbacks with its verified public network API.
- Added red `Log.ErrorOnce` diagnostics for missing optional-mod types, methods, properties, components, and invalid reactor configuration.
- Removed dead code, reflection name lists, physical network reconstruction, stale registration refreshes, and generated `Source/obj` artifacts.
- Removed a dead alternator Silver patch that was overwritten later by the complete VVE alternator cost patch.
- Restricted Infinite chemreactor XML targeting to the canonical RimWorld 1.6 `InfiniteChemreactor` defName.
- Normalized XML formatting and synchronized README values with the actual patches.

## 1.0.9 - 2026-07-02

- Uses Rimefeller's actual `CompPipe.pipeNet` and `PipelineNet.PushFuel(float)` API for Infinite chemreactor output.
- Correctly treats `PushFuel`'s return value as the unaccepted remainder rather than the accepted amount.
- Uses physically connected pipes to recover the live pipeline network after relocation.
- Adds an exact `CompStorageTank.Storage` fallback for stale Rimefeller network registration.
- Distinguishes disconnected, missing-storage, and full-or-closed-storage status messages.

## 1.0.8 - 2026-07-02

- Re-registers the Infinite chemreactor with Water & Pumps and Rimefeller after it is minified and installed again.
- Invalidates stale optional-network state one second after respawning, after all building components have completed their normal spawn setup.
- Falls back to an adjacent Water & Pumps heating node when the reactor node itself has not yet been indexed.
- Falls back to physical Rimefeller pipe connectivity when Rimefeller retains stale network tokens after relocation.

## 1.0.7 - 2026-07-02

- Added `RealRim.Energy.sln` at the mod root.
- Added an SDK-style `Source/RealRim.Energy.csproj` targeting .NET Framework 4.7.2.
- Added `build.sh` with clean, restore, build, output, and version checks.
- Added `package.sh` for reproducible `.tar.xz` release archives.
- Added canonical `VERSION` tracking and synchronized `About.xml` to `1.0.7`.
- Added build-output documentation and standard Git ignores.
- Made `(cd Source/ && dotnet build -c Release)` a supported build command.

## 1.0.6 - 2026-07-02

- Made the Infinite chemreactor buildable and research-gated.
- Added realistic electrical input, chemfuel output, room heat, and status reporting.
- Added optional Water & Pumps heat-network and Rimefeller pipe integrations.

## 1.0.5 - 2026-07-02

- Corrected the bulk-organics recipe work-speed stat to `GeneralLaborSpeed`.

## 1.0.4 - 2026-07-02

- Rebalanced Vanilla Vehicles Expanded caravan fuel consumption and tank capacity.

## 1.0.3 - 2026-07-02

- Added ten-times-throughput chemfuel recipes for organics and Dubs Bad Hygiene fecal sludge.

## 1.0.2 - 2026-07-02

- Made the semiconductor-pane recipe accept both Dubs Skylights glass panes and Glass+Lights glass.
