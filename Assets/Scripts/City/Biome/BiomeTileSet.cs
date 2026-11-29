using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Unity.VisualScripting;
using System;
[System.Serializable]
public class BiomeTileSet
{
    public Terrain biomeType;
    public Climate climateType = Climate.moderate;

    // Primary tiles with seasonal variations
    public SeasonalTileSet[] seasonalTiles;

    // Weather-affected tiles
    public WeatherTileOverride[] weatherOverrides;

    // Rare tile spawns (lava spots, ice patches, etc.)
    public RareTileSpawn[] rareTileSpawns;

    // Decoration tiles (trees, rocks, etc.)
    public DecorationTileSet[] decorations;

    // Density-based tile selection
    public DensityTileMapping[] densityMappings;
}

[System.Serializable]
public class SeasonalTileSet
{
    public Season season;
    public TileBase[] primaryTiles;
    public float[] probabilities; // Must sum to 1.0
}

[System.Serializable]
public class WeatherTileOverride
{
    public WeatherCondition weatherCondition;
    public TileBase overrideTile;
    public float overrideProbability; // 0-1 chance to use override
}

[System.Serializable]
public class RareTileSpawn
{
    public EnvironmentTag[] requiredTags; // e.g., [Volcanic, Industrial]
    public TileBase[] rareTiles;
    public float spawnChance; // 0-1 per tile
    public int minPatchSize = 1;
    public int maxPatchSize = 3;
}

[System.Serializable]
public class DecorationTileSet
{
    public EnvironmentTag[] requiredTags;
    public TileBase[] decorationTiles;
    public float density; // How many per tile area
    public bool blocksBuilding; // Trees block buildings, grass doesn't
}

[System.Serializable]
public class DensityTileMapping
{
    public float minDensity;
    public float maxDensity;
    public TileBase tile;
    public float probability;
}
