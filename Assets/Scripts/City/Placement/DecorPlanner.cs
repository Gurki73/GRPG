using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DecorPlanner : MonoBehaviour
{
    private static BuildingData[] _eyeCandy;
    private readonly LocationResolver locationResolver = new LocationResolver();

    [Header("Decoration Balance")]
    [Min(0f)]
    public float decorationsPer100Tiles = 3f;

    [Range(0f, 1f)]
    public float fillerShare = 0.7f;

    [Range(0f, 1f)]
    public float treeRatio = 0.6f;

    public List<DecorRequest> Plan(CityMap city, Location location, Terrain biome)
    {
        List<DecorRequest> requests = new List<DecorRequest>();
        if (city == null || location == null)
            return requests;

        List<Vector2Int> availableCells = GetAvailableCells(city);
        int targetCount = Mathf.Min(
            Mathf.RoundToInt(city.Columns * city.Rows * decorationsPer100Tiles / 100f),
            availableCells.Count);

        if (targetCount <= 0)
            return requests;

        Shuffle(availableCells);

        int fillerTarget = Mathf.RoundToInt(targetCount * Mathf.Clamp01(fillerShare));
        List<BiomFillerDefinition> fillers =
            BiomFillerProvider.GetFillers(biome, fillerTarget, treeRatio);

        foreach (BiomFillerDefinition filler in fillers)
        {
            if (filler == null || filler.sprite == null)
                continue;

            Vector2Int size = new Vector2Int(
                Mathf.Max(1, filler.footprint.x),
                Mathf.Max(1, filler.footprint.y));

            if (!TryReserveCell(city, availableCells, size, out Vector2Int origin))
                continue;

            requests.Add(new DecorRequest
            {
                sprite = filler.sprite,
                label = filler.name,
                origin = new Vector3Int(origin.x, origin.y, 0),
                size = size
            });
        }

        int eyeCandyTarget = targetCount - requests.Count;
        List<WeightedBuilding> eyeCandy = GetEyeCandyCandidates(location);
        if (fillerTarget > 0 && requests.Count == 0)
        {
            Debug.LogWarning(
                $"[DecorPlanner] No renderable tree/rock fillers are configured for {biome}. " +
                "Check Resources/BiomFiller and each asset's allowedBiomes.");
        }

        if (eyeCandyTarget > 0 && eyeCandy.Count == 0)
        {
            Debug.LogWarning(
                $"[DecorPlanner] No culturally and thematically suitable EyeCandy assets are available for {location.name}.");
        }

        for (int i = 0; i < eyeCandyTarget && eyeCandy.Count > 0; i++)
        {
            BuildingData building = PickEyeCandy(eyeCandy);
            if (building == null || building.sprite == null)
                continue;

            Vector2Int size = new Vector2Int(
                Mathf.Max(1, building.tileSize.x),
                Mathf.Max(1, building.tileSize.y));

            if (!TryReserveCell(city, availableCells, size, out Vector2Int origin))
                continue;

            requests.Add(new DecorRequest
            {
                sprite = building.sprite,
                label = building.name,
                origin = new Vector3Int(origin.x, origin.y, 0),
                size = size
            });
        }

        return requests;
    }

    public List<DecorRequest> PlanSafetyIslandDecor(
        CityMap city,
        Location location,
        Terrain biome)
    {
        List<DecorRequest> requests = new List<DecorRequest>();
        if (city == null ||
            location == null ||
            city.SafetyIslands == null ||
            city.SafetyIslands.Count == 0)
            return requests;

        List<BiomFillerDefinition> fillers =
            BiomFillerProvider.GetSafetyIslandFillers(biome);
        List<WeightedBuilding> eyeCandy = GetEyeCandyCandidates(location);
        eyeCandy.RemoveAll(candidate =>
            candidate == null ||
            candidate.building == null ||
            candidate.building.sprite == null ||
            candidate.building.tileSize != Vector2Int.one);

        foreach (Vector2Int island in city.SafetyIslands)
        {
            bool useFiller = fillers.Count > 0 &&
                (eyeCandy.Count == 0 ||
                 SeededRandom.GetRandomIntInRange(0, 2) == 0);

            if (useFiller)
            {
                BiomFillerDefinition filler = PickSafetyIslandFiller(fillers);
                requests.Add(new DecorRequest
                {
                    sprite = filler.sprite,
                    label = filler.name,
                    origin = new Vector3Int(island.x, island.y, 0),
                    size = filler.footprint,
                    positionAtCellCorner = true,
                    visualScaleMultiplier = new Vector3(0.75f, 0.75f, 1f)
                });
            }
            else if (eyeCandy.Count > 0)
            {
                BuildingData building = PickEyeCandy(eyeCandy);
                requests.Add(new DecorRequest
                {
                    sprite = building.sprite,
                    label = building.name,
                    origin = new Vector3Int(island.x, island.y, 0),
                    size = Vector2Int.one,
                    positionAtCellCorner = true,
                    visualScaleMultiplier = new Vector3(0.75f, 0.75f, 1f)
                });
            }
        }

        return requests;
    }

    private static BiomFillerDefinition PickSafetyIslandFiller(
        List<BiomFillerDefinition> candidates)
    {
        int totalWeight = 0;
        foreach (BiomFillerDefinition candidate in candidates)
            totalWeight += Mathf.Max(1, candidate.rarity);

        int roll = SeededRandom.GetRandomIntInRange(0, totalWeight);
        foreach (BiomFillerDefinition candidate in candidates)
        {
            roll -= Mathf.Max(1, candidate.rarity);
            if (roll < 0)
                return candidate;
        }

        return candidates[candidates.Count - 1];
    }

    private static List<Vector2Int> GetAvailableCells(CityMap city)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        for (int y = 0; y < city.Rows; y++)
        {
            for (int x = 0; x < city.Columns; x++)
            {
                if (city.GetMapElement(y, x) is EmptyTile)
                    cells.Add(new Vector2Int(x, y));
            }
        }

        return cells;
    }

    private static bool TryReserveCell(
        CityMap city,
        List<Vector2Int> availableCells,
        Vector2Int size,
        out Vector2Int origin)
    {
        foreach (Vector2Int candidate in availableCells)
        {
            if (!HasEmptyFootprint(city, candidate, size))
                continue;

            origin = candidate;
            for (int y = candidate.y; y < candidate.y + size.y; y++)
            {
                for (int x = candidate.x; x < candidate.x + size.x; x++)
                    city.SetMapElement(y, x, new OccupiedBuildingTile(false, false, false, false));
            }

            return true;
        }

        origin = default;
        return false;
    }

    private static bool HasEmptyFootprint(CityMap city, Vector2Int origin, Vector2Int size)
    {
        if (origin.x + size.x > city.Columns || origin.y + size.y > city.Rows)
            return false;

        for (int y = origin.y; y < origin.y + size.y; y++)
        {
            for (int x = origin.x; x < origin.x + size.x; x++)
            {
                if (!(city.GetMapElement(y, x) is EmptyTile))
                    return false;
            }
        }

        return true;
    }

    private List<WeightedBuilding> GetEyeCandyCandidates(Location location)
    {
        if (_eyeCandy == null)
        {
            BuildingData[] allBuildings = Resources.LoadAll<BuildingData>("Buildings");
            List<BuildingData> eyeCandyAssets = new List<BuildingData>();
            foreach (BuildingData building in allBuildings)
            {
                if (building != null &&
                    building.buildingType == BuildingType.EyeCandy &&
                    building.sprite != null)
                    eyeCandyAssets.Add(building);
            }

            _eyeCandy = eyeCandyAssets.ToArray();
        }

        List<BuildingMatch> matches =
            locationResolver.FindBuildingMatches(location, _eyeCandy);
        BuildingMatch match = matches.Find(item => item.type == BuildingType.EyeCandy);
        if (match == null)
        {
            Debug.Log(
                $"[roster-theme-eye-candy] city={location.name} theme={location.theme} " +
                $"culturallyMatched=0 eligible=0");
            return new List<WeightedBuilding>();
        }

        List<WeightedBuilding> themeMatches = match.buildings.FindAll(
            item => item != null &&
                    item.building != null &&
                    (item.building.themes == null ||
                    item.building.themes.Count == 0 ||
                    item.building.themes.Contains(location.theme)));

        StringBuilder log = new StringBuilder();
        log.AppendLine(
            $"[roster-theme-eye-candy] city={location.name} theme={location.theme} " +
            $"culturallyMatched={match.buildings.Count} eligible={themeMatches.Count}");
        foreach (WeightedBuilding item in match.buildings)
        {
            if (item == null || item.building == null)
                continue;

            bool hasThemeTags = item.building.themes != null && item.building.themes.Count > 0;
            bool themeEligible = !hasThemeTags || item.building.themes.Contains(location.theme);
            log.AppendLine(
                $"  asset={item.building.name} themes=[{FormatThemes(item.building.themes)}] " +
                $"cultureWeight={item.weight} result={(themeEligible ? "eligible" : "excluded:theme-mismatch")}");
        }
        Debug.Log(log.ToString());

        // Never fall back to a culturally valid asset tagged for a different theme.
        return themeMatches;
    }

    private static string FormatThemes(List<Theme> themes)
    {
        if (themes == null || themes.Count == 0)
            return "<none>";

        StringBuilder result = new StringBuilder();
        for (int i = 0; i < themes.Count; i++)
        {
            if (i > 0)
                result.Append(",");
            result.Append(themes[i]);
        }
        return result.ToString();
    }

    private static BuildingData PickEyeCandy(List<WeightedBuilding> candidates)
    {
        int totalWeight = 0;
        foreach (WeightedBuilding candidate in candidates)
            totalWeight += Mathf.Max(1, candidate.weight);

        if (totalWeight <= 0)
            return null;

        int roll = SeededRandom.GetRandomIntInRange(0, totalWeight);
        foreach (WeightedBuilding candidate in candidates)
        {
            roll -= Mathf.Max(1, candidate.weight);
            if (roll < 0)
                return candidate.building;
        }

        return candidates[candidates.Count - 1].building;
    }

    private static void Shuffle(List<Vector2Int> cells)
    {
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int swapIndex = SeededRandom.GetRandomIntInRange(0, i + 1);
            Vector2Int value = cells[i];
            cells[i] = cells[swapIndex];
            cells[swapIndex] = value;
        }
    }
}
