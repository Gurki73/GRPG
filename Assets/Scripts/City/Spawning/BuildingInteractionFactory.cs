// ============================================================
// BuildingInteractionFactory
// ============================================================
// INTENT:
//   Single construction point for BuildingInteractionInfo.
//   Both the normal-building path (was CityBuilder.SpawnBuilding)
//   and the special-structure path (was
//   CityBuilder.CreateInteractionInfo / RegisterTileForInteraction)
//   MUST route through this factory, so the DTO is always fully
//   populated and Data is never null.
//
// RESPONSIBILITIES:
//   - Take a BuildingData template (required) + instance context.
//   - Return a BuildingInteractionInfo with every field set,
//     including Data, duration, location.
//   - Throw ArgumentNullException if template is null.
//     Do NOT silently substitute an empty template. The exception
//     is the signal that the caller needs to pass a template.
//
// NOT RESPONSIBLE FOR:
//   - Spawning GameObjects (that's BuildingSpawner).
//   - Choosing which building to place (that's RosterBuilder).
//   - Validating placement / occupancy (that's BuildingPlacer).
//   - Resolving location-tree culture variants (that's
//     CultureProvider / LocationResolver — not used here).
//   - Randomization of any kind.
//
// KEY METHOD:
//   public static BuildingInteractionInfo From(
//       BuildingData template,
//       string instanceId,
//       string spawnedObjectName,
//       int instanceNumber,
//       Vector3Int origin,
//       Vector2Int size,
//       Location city)
//
// DATA NOTES:
//   - BuildingInteractionInfo.duration is int (0–3).
//     Source: template.duration. (BuildingData needs this field
//     added as part of this step.)
//   - BuildingInteractionInfo.location is Location. (Needs to be
//     added to the DTO as part of this step.) This is the
//     city Location, used later for WorldStateManager.SetSubLocation.
//   - BuildingInteractionInfo.previewRequirements is PreviewRequirements
//     (schedule-only holder). Leave NULL here intentionally.
//     BuildingPreview.IsBuildingOpen() falls back to
//     Data.previewSchedule — that fallback is the design.
//   - BuildingId composition: keep the existing convention.
//     Normal buildings today:
//         string.IsNullOrEmpty(template.GetTypeID())
//             ? $"{template.name}_{instanceNumber}"
//             : $"{template.GetTypeID()}_{instanceNumber}"
//     Special structures today pass a literal id ("Airport",
//     "Harbour", "BorderControl", "Bridge"). Both patterns must
//     still work. Do not change the id format.
//
// IMPORTANT — DO NOT:
//   - Rename any field on BuildingInteractionInfo or BuildingData.
//   - Populate previewRequirements (see DATA NOTES).
//   - Call UnityEngine.Random, SeededRandom, or DynamicRandom.
//   - Move the id-composition logic to a different place —
//     callers rely on the existing format.
// ============================================================

using System;
using UnityEngine;

public static class BuildingInteractionFactory
{
    public static BuildingInteractionInfo From(
        BuildingData template,
        string instanceId,
        string spawnedObjectName,
        int instanceNumber,
        Vector3Int origin,
        Vector2Int size,
        Location city)
    {
        if (template == null)
            throw new ArgumentNullException(nameof(template), "A BuildingData template is required for every interaction.");

        return new BuildingInteractionInfo
        {
            BuildingId = instanceId,
            BuildingName = string.IsNullOrEmpty(template.buildingName) ? template.name : template.buildingName,
            SpawnedObjectName = spawnedObjectName,
            CollectionArrayName = template.collectionArrayName,
            ArrayIndex = template.arrayIndex,
            InstanceNumber = instanceNumber,
            duration = template.duration,
            previewRequirements = null,
            OriginTile = origin,
            FootprintSize = size,
            Data = template,
            location = city
        };
    }
}
