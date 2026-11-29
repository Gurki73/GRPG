using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Converts a city's Location.theme into roster density and building-category preferences.
/// </summary>
public class ThemeProvider
{
    // Overall desired city density.
    // 0 = very sparse, 1 = very dense.
    public const float DefaultTargetDensity = 0.5f;

    public Theme GetTheme(Location city)
    {
        return city != null ? city.theme : Theme.Residential;
    }

    public float GetTargetDensity(Location city) => DefaultTargetDensity;

    // Relative preferences, not fixed building counts.
    public List<BuildingTypeWeight> GetBuildingTypeWeights(Location city)
    {
        var weights = new Dictionary<BuildingType, float>
        {
            [BuildingType.Home] = 1f,
            [BuildingType.Shop] = 1f,
            [BuildingType.Restaurant] = 1f,
            [BuildingType.Accommodation] = 1f,
            [BuildingType.Service] = 1f,
            [BuildingType.EyeCandy] = 1f
        };

        switch (GetTheme(city))
        {
            case Theme.Residential:
                Boost(weights, BuildingType.Home, 3f);
                Boost(weights, BuildingType.Accommodation, 1f);
                break;
            case Theme.Commercial:
                Boost(weights, BuildingType.Shop, 3f);
                Boost(weights, BuildingType.Restaurant, 1f);
                Boost(weights, BuildingType.Service, 1f);
                break;
            case Theme.Industrial:
                Boost(weights, BuildingType.EyeCandy, 4f);
                Boost(weights, BuildingType.Service, 1f);
                break;
            case Theme.Banking:
            case Theme.Shady:
            case Theme.Bureaucratic:
            case Theme.Recycling:
            case Theme.Health:
            case Theme.Learning:
            case Theme.WeatherControl:
                Boost(weights, BuildingType.Service, 3f);
                Boost(weights, BuildingType.Shop, 1f);
                break;
            case Theme.Farming:
            case Theme.Cooking:
                Boost(weights, BuildingType.Restaurant, 3f);
                Boost(weights, BuildingType.Shop, 1f);
                break;
            case Theme.Travel:
            case Theme.Luxury:
            case Theme.Holiday:
                Boost(weights, BuildingType.Accommodation, 3f);
                Boost(weights, BuildingType.Restaurant, 1f);
                Boost(weights, BuildingType.Shop, 1f);
                break;
            case Theme.Fashion:
                Boost(weights, BuildingType.Shop, 3f);
                break;
            case Theme.Cultural:
            case Theme.Animals:
            case Theme.Music:
            case Theme.Sport:
            case Theme.Spooky:
                Boost(weights, BuildingType.EyeCandy, 3f);
                Boost(weights, BuildingType.Service, 1f);
                break;
        }

        var result = new List<BuildingTypeWeight>(weights.Count);
        foreach (KeyValuePair<BuildingType, float> entry in weights)
        {
            result.Add(new BuildingTypeWeight
            {
                buildingType = entry.Key,
                weight = entry.Value
            });
        }

        string weightLog = string.Empty;
        for (int i = 0; i < result.Count; i++)
        {
            if (i > 0) weightLog += ", ";
            weightLog += $"{result[i].buildingType}:{result[i].weight:0.##}";
        }

        Debug.Log(
            $"[roster-theme] weights city={city?.name ?? "<null>"} " +
            $"theme={GetTheme(city)} categories=[{weightLog}]");

        return result;
    }

    private static void Boost(
        Dictionary<BuildingType, float> weights,
        BuildingType type,
        float amount)
    {
        weights[type] += amount;
    }
}

[System.Serializable]
public class BuildingTypeWeight
{
    public BuildingType buildingType;
    public float weight = 1f;
}
