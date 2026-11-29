// Assets\Scripts\City\Biome\BiomeTileProvider.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class ContinentDistortion
{
    public Continent continent;

    [Range(0f, 1f)]
    public float warpX = 0.25f;

    [Range(0f, 1f)]
    public float warpY = 0.25f;
}


[System.Serializable]
public class WeightedGroundTile
{
    public TileBase tile;

    [Min(0f)]
    public float weight = 1f;
}

[System.Serializable]
public class GroundTileSet
{
    public Terrain biome;
    public List<WeightedGroundTile> tiles = new List<WeightedGroundTile>();
}

public enum BeachRule
{
    TwoRows,
    OneRow,
    Forbidden,
    Mixed
}

[CreateAssetMenu(
    fileName = "BiomeTileProvider",
    menuName = "Location/BiomeTileProvider")]
public class BiomeTileProvider : ScriptableObject
{
    // =====================================================
    // GROUND TILE CONFIGURATION
    // =====================================================

    [Header("Ground Tiles")]

    [SerializeField]
    private List<GroundTileSet> groundTileSets =
        new List<GroundTileSet>();

    // Responsibility is intentionally limited to terrain appearance.
    // Biome, weather and coastline rules determine tile selection.
    // Buildings, decorations and gameplay rules do not belong here.


    // =====================================================
    // GROUND TILE SELECTION
    // =====================================================

    public TileBase GetGroundTile(
        int x,
        int y,
        UrbanContext context)
    {
        if (context == null)
            return null;

        GroundTileSet tileSet = groundTileSets.Find(
            set => set != null &&
                   set.biome == context.Biome);

        if (tileSet == null || tileSet.tiles == null)
            return null;

        float totalWeight = 0f;

        foreach (WeightedGroundTile entry in tileSet.tiles)
        {
            if (entry != null &&
                entry.tile != null &&
                entry.weight > 0f)
            {
                totalWeight += entry.weight;
            }
        }

        if (totalWeight <= 0f)
            return null;

        float roll =
            GetCellRoll(x, y, context.Biome) * totalWeight;

        foreach (WeightedGroundTile entry in tileSet.tiles)
        {
            if (entry == null ||
                entry.tile == null ||
                entry.weight <= 0f)
                continue;

            roll -= entry.weight;

            if (roll < 0f)
                return entry.tile;
        }

        // Protect against floating-point rounding.
        for (int i = tileSet.tiles.Count - 1; i >= 0; i--)
        {
            WeightedGroundTile entry = tileSet.tiles[i];

            if (entry != null &&
                entry.tile != null &&
                entry.weight > 0f)
                return entry.tile;
        }

        return null;
    }


    // =====================================================
    // BEACH GENERATION RULES
    // =====================================================

    public BeachRule GetBeachRule(Location location)
    {
        if (location == null)
            return BeachRule.Mixed;

        // Terrain-based restrictions.
        switch (location.terrainCountry)
        {
            case Terrain.Beach:
                return BeachRule.TwoRows;

            case Terrain.Desert:
                return BeachRule.OneRow;

            case Terrain.Mountain:
            case Terrain.Snow:
            case Terrain.Vulcano:
                return BeachRule.Forbidden;
        }

        // Theme-based rules.
        if (location.theme == Theme.Travel ||
            location.theme == Theme.Luxury)
        {
            return BeachRule.OneRow;
        }

        // All remaining terrain types.
        return BeachRule.Mixed;
    }


    // =====================================================
    // DETERMINISTIC TILE RANDOMIZATION
    // =====================================================

    private static float GetCellRoll(
        int x,
        int y,
        Terrain biome)
    {
        // Deterministic pseudo-random value based on coordinates
        // and biome. Same map = same tile selection.

        unchecked
        {
            uint hash = (uint)(
                x * 73856093 ^
                y * 19349663 ^
                (int)biome * 83492791);

            hash ^= hash >> 16;
            hash *= 2246822519u;
            hash ^= hash >> 13;
            hash *= 3266489917u;
            hash ^= hash >> 16;

            return (hash & 0x00FFFFFFu) / 16777216f;
        }
    }
}
