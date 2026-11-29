// ============================================================
// DecorRequest
// ============================================================
// INTENT:
//   DTO between DecorPlanner and DecorSpawner. Trees, rocks,
//   benches, palm trees — visual fillers, NOT interactable.
//
// RESPONSIBILITIES:
//   - Carry the prefab + tile position + size.
//
// NOT RESPONSIBLE FOR:
//   - Anything. Plain data struct.
//
// FIELDS:
//   public GameObject prefab;      // Optional prefab-based decor.
//   public Sprite sprite;          // Sprite-backed filler or EyeCandy.
//   public Vector3Int origin;
//   public Vector2Int size;
//   public bool positionAtCellCorner;
//   public Vector3 visualScaleMultiplier; // Zero keeps the spawner's normal scale.
//
// IMPORTANT — DO NOT:
//   - Give decor a BuildingInteractionInfo. Decor is not enterable.
// ============================================================

using UnityEngine;

public struct DecorRequest
{
    public GameObject prefab;
    public Sprite sprite;
    public string label;
    public Vector3Int origin;
    public Vector2Int size;
    public bool positionAtCellCorner;
    public Vector3 visualScaleMultiplier;
}
