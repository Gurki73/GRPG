// ============================================================
// PlacementRequest
// ============================================================
// INTENT:
//   DTO between BuildingPlacer (which decides WHERE) and
//   BuildingSpawner (which makes the GameObject).
//
// RESPONSIBILITIES:
//   - Carry the template + the tile position + the footprint.
//
// NOT RESPONSIBLE FOR:
//   - Anything. This is a plain data struct.
//
// FIELDS:
//   public BuildingData template;
//   public Vector3Int origin;      // origin tile
//   public Vector2Int size;        // footprint in tiles
//
// IMPORTANT — DO NOT:
//   - Add methods, behaviour, or Unity references.
//   - Add fields beyond the three above without a reason.
// ============================================================

using UnityEngine;

public struct PlacementRequest
{
    public BuildingData template;
    public Vector3Int origin;
    public Vector2Int size;
}
