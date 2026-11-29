# City Architecture — Constraint Document

## Overview

CityBuilder is being unwound from a monolith into the classes below.
**Do not merge classes back together.** Each has one job.

## The dependency graph (must not be violated)

ThemeProvider ─┐
               ├→ RosterBuilder → BuildingPlacer → BuildingSpawner → BuildingInteractionFactory
Location ──────┘                                        ▲
                                                        │
CultureProvider ────────────────────────────────────────┘ (sprite variants)

BiomeTileProvider → CityMapRenderer
                  └→ DecorPlanner → DecorSpawner

## Global DO NOT (applies to ALL files)

- **Do not rename** any field on BuildingInteractionInfo, BuildingData,
  BuildingInstance, ExitLocationData, Location, or StateManager.GameState.
  Other systems depend on these names; a rename breaks them silently.

- **Do not change RNG calls.** Preserve every call to
  UnityEngine.Random, SeededRandom, and DynamicRandom:
  same class, same arguments, same order. Seeded output
  stability depends on this. If a method containing an RNG
  call moves, the RNG call moves with it — same call order.

- **Do not add** interfaces, events, dependency injection, or
  ScriptableObject registries unless explicitly listed below.

- **Do not "optimize".** Move code, don't rewrite it.

- **Do not change the order of operations** in CityBuilder.DrawCity:
  InitializeDefaultBuildings → CreateTilemap → InitializeCamera
  → PlaceBuildings → RegisterSpecialStructureTilesForInteraction.
  Camera init depends on tilemap; placement depends on tiles.

- **Do not silently substitute null.** If a required
  BuildingData template is missing, throw.

## Known bugs this refactor will close

1. Data == null for airports, harbours, border controls.
   Root cause: CityBuilder.CreateInteractionInfo did not pass a
   BuildingData template. Fix: route through
   BuildingInteractionFactory.From, which throws on null.
2. duration icons are always off. Root cause:
   BuildingInteractionInfo.duration was never populated.
   Fix: factory reads template.duration.
3. WorldStateManager.SetSubLocation has no Location to set.
   Root cause: BuildingInteractionInfo had no location field.
   Fix: factory takes city Location and populates it.

## Refactor order (each step must compile and run)

1. BuildingInteractionFactory (fill body, route both sites)
2. BuildingSpawner (extract SpawnBuilding and prefab fields)
3. BuildingPlacer (extract PlaceBuildings, FindBuildingPlace,
   IsSpaceAvailable, FilterPlacesWithoutStreet, ChooseByDensity)
4. CityMapRenderer (extract DrawMap, DrawBridge, SelectStreetTile,
   DrawBiomeTileFallback, PlaceDecorationOnTile, CreateTilemap)
5. ExitPlanner (extract GenerateProceduralExits and friends)
6. Author BuildingData templates for airport / harbour / border
7. After green: fill RosterBuilder, ThemeProvider, CultureProvider,
   BiomeTileProvider, DecorPlanner, DecorSpawner, LocationResolver

**Steps 1–6 are refactor + gap-fill. Step 7 is new features.**
Do not mix them. If step 7 code sneaks into step 1–6, the diff
becomes unauditable.

## Verification after each step

After each class extraction, the game must:
- Compile.
- Spawn the same number of buildings for the same city.
- HOD preview still works for normal buildings.
- PlayerExplorer movement + enter still works.
- Camera still initializes.

Report: which methods moved, which call sites were rewired,
and any compile errors that required a workaround.