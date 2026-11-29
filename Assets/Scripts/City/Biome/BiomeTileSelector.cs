using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BiomeTileSelector : MonoBehaviour
{
    [Header("Biome Configuration")]
    public BiomeTileSet[] biomeConfigs;
    public UrbanContext urbanContext;

    private Dictionary<Terrain, BiomeTileSet> biomeLookup;
    private Dictionary<Vector2Int, DecorationData> placedDecorations = new Dictionary<Vector2Int, DecorationData>();

    [System.Serializable]
    public class DecorationData
    {
        public TileBase tile;
        public GameObject instance;
        public bool blocksBuilding;
        public Vector2Int gridPosition;
    }

    private void Awake()
    {
        BuildBiomeLookup();
    }

    private void BuildBiomeLookup()
    {
        biomeLookup = new Dictionary<Terrain, BiomeTileSet>();
        foreach (var config in biomeConfigs)
        {
            if (!biomeLookup.ContainsKey(config.biomeType))
                biomeLookup[config.biomeType] = config;
        }
    }

    public TileBase SelectTileForPosition(int x, int y, UrbanContext context)
    {
        var biomeSet = GetBiomeSet(context.Biome);
        if (biomeSet == null)
            return GetFallbackTile(context);

        // 1. Check for rare tile spawns first (lava, ice, etc.)
        TileBase rareTile = CheckForRareTileSpawn(x, y, biomeSet, context);
        if (rareTile != null)
            return rareTile;

        // 2. Check for weather overrides
        TileBase weatherTile = CheckWeatherOverride(biomeSet, context);
        if (weatherTile != null)
            return weatherTile;

        // 3. Check for density-based tiles
        TileBase densityTile = CheckDensityTile(biomeSet, context);
        if (densityTile != null)
            return densityTile;

        // 4. Fall back to seasonal primary tiles
        return SelectSeasonalTile(biomeSet, context);
    }

    private TileBase CheckForRareTileSpawn(int x, int y, BiomeTileSet biomeSet, UrbanContext context)
    {
        if (biomeSet.rareTileSpawns == null)
            return null;

        foreach (var rareSpawn in biomeSet.rareTileSpawns)
        {
            // Check if environment tags match
            if (!EnvironmentTagsMatch(rareSpawn.requiredTags, context.EnvironmentWeights))
                continue;

            // Random chance check
            if (UnityEngine.Random.value > rareSpawn.spawnChance)
                continue;

            // Check if we're creating a patch (lava field, ice patch)
            if (IsPartOfRarePatch(x, y, rareSpawn))
            {
                return rareSpawn.rareTiles[UnityEngine.Random.Range(0, rareSpawn.rareTiles.Length)];
            }
        }

        return null;
    }

    private bool IsPartOfRarePatch(int x, int y, RareTileSpawn rareSpawn)
    {
        // Use Perlin noise or similar to create natural-looking patches
        float noise = Mathf.PerlinNoise(x * 0.1f, y * 0.1f);
        float scaledNoise = noise * (rareSpawn.maxPatchSize - rareSpawn.minPatchSize) + rareSpawn.minPatchSize;

        // Check surrounding tiles for same rare tile to extend patch
        int patchCount = CountNeighborRareTiles(x, y, rareSpawn);
        return patchCount < scaledNoise;
    }

    private int CountNeighborRareTiles(int x, int y, RareTileSpawn rareSpawn)
    {
        // Implementation would check surrounding tiles in the map
        return 0; // Simplified for example
    }

    private TileBase CheckWeatherOverride(BiomeTileSet biomeSet, UrbanContext context)
    {
        if (biomeSet.weatherOverrides == null)
            return null;

        foreach (var weatherOverride in biomeSet.weatherOverrides)
        {
            if (weatherOverride.weatherCondition == context.CurrentWeatherCondition)
            {
                if (UnityEngine.Random.value < weatherOverride.overrideProbability)
                    return weatherOverride.overrideTile;
            }
        }

        return null;
    }

    private TileBase CheckDensityTile(BiomeTileSet biomeSet, UrbanContext context)
    {
        if (biomeSet.densityMappings == null)
            return null;

        float density = context.DensityTarget;

        foreach (var mapping in biomeSet.densityMappings)
        {
            if (density >= mapping.minDensity && density < mapping.maxDensity)
            {
                if (UnityEngine.Random.value < mapping.probability)
                    return mapping.tile;
            }
        }

        return null;
    }

    private TileBase SelectSeasonalTile(BiomeTileSet biomeSet, UrbanContext context)
    {
        if (biomeSet.seasonalTiles == null)
            return GetFallbackTile(context);

        foreach (var seasonalSet in biomeSet.seasonalTiles)
        {
            if (seasonalSet.season == context.CurrentSeason)
            {
                return SelectWeightedTile(seasonalSet.primaryTiles, seasonalSet.probabilities);
            }
        }

        // Fall back to first season set
        return SelectWeightedTile(biomeSet.seasonalTiles[0].primaryTiles,
                                biomeSet.seasonalTiles[0].probabilities);
    }

    private TileBase SelectWeightedTile(TileBase[] tiles, float[] probabilities)
    {
        if (tiles == null || tiles.Length == 0)
            return null;

        float total = 0f;
        foreach (float p in probabilities) total += p;

        float roll = UnityEngine.Random.value * total;
        float cumulative = 0f;

        for (int i = 0; i < tiles.Length; i++)
        {
            cumulative += probabilities[i];
            if (roll <= cumulative)
                return tiles[i];
        }

        return tiles[0];
    }

    private bool EnvironmentTagsMatch(EnvironmentTag[] requiredTags, Dictionary<EnvironmentTag, float> weights)
    {
        if (requiredTags == null || requiredTags.Length == 0)
            return true;

        foreach (var tag in requiredTags)
        {
            if (weights.ContainsKey(tag) && weights[tag] > 0.5f)
                return true;
        }

        return false;
    }

    public DecorationData TryPlaceDecoration(int x, int y, UrbanContext context)
    {
        var biomeSet = GetBiomeSet(context.Biome);
        if (biomeSet?.decorations == null)
            return null;

        foreach (var decoSet in biomeSet.decorations)
        {
            if (!EnvironmentTagsMatch(decoSet.requiredTags, context.EnvironmentWeights))
                continue;

            // Check if this tile should have decoration based on density
            float densityCheck = UnityEngine.Random.value;
            if (densityCheck > decoSet.density)
                continue;

            // Check if tile is empty (not a building, street, etc.)
            if (!IsTileAvailableForDecoration(x, y))
                continue;

            // Place decoration
            TileBase decoTile = decoSet.decorationTiles[UnityEngine.Random.Range(0, decoSet.decorationTiles.Length)];

            DecorationData data = new DecorationData
            {
                tile = decoTile,
                gridPosition = new Vector2Int(x, y),
                blocksBuilding = decoSet.blocksBuilding
            };

            placedDecorations[new Vector2Int(x, y)] = data;
            return data;
        }

        return null;
    }

    private bool IsTileAvailableForDecoration(int x, int y)
    {
        // Check if tile is not occupied by building, street, or other decoration
        Vector2Int key = new Vector2Int(x, y);
        return !placedDecorations.ContainsKey(key);
    }

    private BiomeTileSet GetBiomeSet(Terrain biome)
    {
        return biomeLookup.TryGetValue(biome, out BiomeTileSet set) ? set : null;
    }

    private TileBase GetFallbackTile(UrbanContext context)
    {
        // Return appropriate default tile based on context
        switch (context.Biome)
        {
            case Terrain.Vulcano: return Resources.Load<TileBase>("Tiles/Ground/DirtTile");
            case Terrain.Desert: return Resources.Load<TileBase>("Tiles/Ground/SandTile");
            case Terrain.Snow: return Resources.Load<TileBase>("Tiles/Ground/SnowTile1");
            default: return Resources.Load<TileBase>("Tiles/Ground/GrassTile");
        }
    }
}