using UnityEngine;

public enum BiomFillerType { Rock, Tree }

[CreateAssetMenu(menuName = "CityGen/Filler Definition", fileName = "Filler_")]
public class BiomFillerDefinition : ScriptableObject
{
    [Header("Visual")]
    public Sprite sprite;

    [Header("Logic")]
    public BiomFillerType type;

    [Tooltip("Footprint in grid tiles. x = width, y = height.")]
    public Vector2Int footprint = Vector2Int.one;

    [Tooltip("Higher = more common. Use 1 for very rare, 100 for very common.")]
    [Min(1)] public int rarity = 10;

    [Header("Biomes")]
    [Tooltip("Biomes where this filler may spawn.")]
    public Terrain[] allowedBiomes;

    public bool IsAllowedIn(Terrain biome)
    {
        if (allowedBiomes == null)
            return false;

        foreach (var b in allowedBiomes)
            if (b == biome) return true;
        return false;
    }
}