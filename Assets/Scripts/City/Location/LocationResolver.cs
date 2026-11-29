
using System.Collections.Generic;

[System.Serializable]
public class WeightedBuilding
{
    public BuildingData building;
    public int weight;
}

[System.Serializable]
public class BuildingMatch
{
    public BuildingType type;
    public List<WeightedBuilding> buildings = new List<WeightedBuilding>();
}

public class LocationResolver
{
    // More specific locations receive higher weights.
    private const int CountryWeight = 10;
    private const int RegionWeight = 7;
    private const int ContinentWeight = 3;
    private const int WorldWeight = 1;

    public List<BuildingMatch> FindBuildingMatches(
        Location playerLocation,
        IReadOnlyList<BuildingData> candidates)
    {
        List<BuildingMatch> results = new List<BuildingMatch>();

        if (playerLocation == null || candidates == null)
            return results;

        // Build the player's location hierarchy and its weights.
        Dictionary<Location, int> scopeWeights = new Dictionary<Location, int>();

        Location current = playerLocation;
        int depth = 0;
        var visitedLocations = new HashSet<Location>();

        while (current != null && visitedLocations.Add(current))
        {
            int weight = GetWeight(depth);
            scopeWeights[current] = weight;

            current = current.partOf;
            depth++;
        }

        // Find matching buildings and group them by BuildingType.
        foreach (BuildingData building in candidates)
        {
            if (building == null)
                continue;

            int bestWeight = building.cultures == null || building.cultures.Count == 0
                ? WorldWeight
                : 0;

            if (building.cultures != null)
            {
                foreach (Location scope in building.cultures)
                {
                    if (scope == null)
                        continue;

                    if (scopeWeights.TryGetValue(scope, out int weight))
                    {
                        if (weight > bestWeight)
                            bestWeight = weight;
                    }
                }
            }

            // No geographical match: don't include this building.
            if (bestWeight == 0)
                continue;

            BuildingMatch group = results.Find(
                match => match.type == building.buildingType);

            if (group == null)
            {
                group = new BuildingMatch
                {
                    type = building.buildingType
                };

                results.Add(group);
            }

            group.buildings.Add(new WeightedBuilding
            {
                building = building,
                weight = bestWeight
            });
        }

        return results;
    }

    private int GetWeight(int depth)
    {
        switch (depth)
        {
            case 0: return CountryWeight;
            case 1: return RegionWeight;
            case 2: return ContinentWeight;
            default: return WorldWeight;
        }
    }
}
