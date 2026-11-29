// Assets/Scripts/City/UrbanContext.cs
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UrbanContext
{
    public Location CurrentLocation;
    public Theme PrimaryTheme;
    public Terrain Biome;
    public Climate Climate;
    public float DensityTarget;

    // From TimeManager
    public int CurrentYear;
    public int CurrentMonth;
    public int CurrentDay;
    public Season CurrentSeason;
    public bool IsWeekend;

    // From WeatherManager
    public Weather CurrentWeather;
    public WeatherCondition CurrentWeatherCondition;

    // City-specific events
    public List<ActiveEvent> ActiveEvents;

    // Building collection
    public BuildingCollectionSO BuildingCollection;

    // Computed at runtime
    public Dictionary<EnvironmentTag, float> EnvironmentWeights;
    public List<Theme> ActiveThemes;

    public void Refresh(Location location)
    {
        CurrentLocation = location;
        PrimaryTheme = location.theme;
        Biome = location.terrainCountry;
        Climate = DetermineClimate(location);
        DensityTarget = GetDensityForTheme(PrimaryTheme);

        // Read from TimeManager (global time)
        CurrentYear = TimeManager.CurrentYear;
        CurrentMonth = TimeManager.CurrentMonth;
        CurrentDay = TimeManager.CurrentDay;
        CurrentSeason = GetSeason(TimeManager.CurrentMonth);
        IsWeekend = IsWeekendDay(TimeManager.CurrentDay);

        // Read from WeatherManager (global weather)
        if (WeatherManager.Instance != null)
        {
            CurrentWeather = WeatherManager.Instance.CurrentWeather;
            // CurrentWeatherCondition = WeatherConditionConverter.ConvertToCondition(CurrentWeather);
        }

        // City-specific events (depends on location + time + weather)
        ActiveEvents = CityEventSystem.GetEventsForCity(
            location,
            TimeManager.CurrentYear,
            TimeManager.CurrentMonth,
            TimeManager.CurrentDay,
            CurrentWeather
        );

        BuildEnvironmentWeights();
        BuildActiveThemes();
    }

    private Season GetSeason(int month)
    {
        if (month >= 3 && month <= 5) return Season.Spring;
        if (month >= 6 && month <= 8) return Season.Summer;
        if (month >= 9 && month <= 11) return Season.Fall;
        return Season.Winter;
    }

    private bool IsWeekendDay(int day)
    {
        return day % 7 == 0 || day % 7 == 6;
    }

    private float GetDensityForTheme(Theme theme)
    {
        switch (theme)
        {
            case Theme.Farming: return 0.2f;
            case Theme.Residential: return 0.5f;
            case Theme.Banking: return 0.8f;
            case Theme.Bureaucratic: return 0.7f;
            case Theme.Luxury: return 0.6f;
            case Theme.Industrial: return 0.4f;
            default: return 0.5f;
        }
    }

    private void BuildEnvironmentWeights()
    {
        EnvironmentWeights = new Dictionary<EnvironmentTag, float>();

        switch (Biome)
        {
            case Terrain.Urban:
                EnvironmentWeights[EnvironmentTag.Urban] = 1.0f;
                EnvironmentWeights[EnvironmentTag.Center] = 0.7f;
                break;
            case Terrain.Rural:
            case Terrain.Farm:
                EnvironmentWeights[EnvironmentTag.Rural] = 1.0f;
                EnvironmentWeights[EnvironmentTag.Nature] = 0.6f;
                break;
            case Terrain.Beach:
                EnvironmentWeights[EnvironmentTag.Coastal] = 1.0f;
                EnvironmentWeights[EnvironmentTag.Tourist] = 0.8f;
                break;
            case Terrain.Desert:
                EnvironmentWeights[EnvironmentTag.Desert] = 1.0f;
                break;
            case Terrain.Snow:
                EnvironmentWeights[EnvironmentTag.Cold] = 1.0f;
                break;
            case Terrain.Jungle:
                EnvironmentWeights[EnvironmentTag.Tropical] = 1.0f;
                break;
            case Terrain.Mountain:
                EnvironmentWeights[EnvironmentTag.Mountain] = 1.0f;
                break;
        }

        switch (PrimaryTheme)
        {
            case Theme.Luxury:
                EnvironmentWeights[EnvironmentTag.Urban] = 0.8f;
                EnvironmentWeights[EnvironmentTag.Tourist] = 0.6f;
                break;
            case Theme.Industrial:
                EnvironmentWeights[EnvironmentTag.Industrial] = 1.0f;
                break;
        }
    }

    private void BuildActiveThemes()
    {
        ActiveThemes = new List<Theme> { PrimaryTheme };

        if (CurrentLocation.Neigbohrs != null)
        {
            foreach (var neighbor in CurrentLocation.Neigbohrs)
            {
                if (neighbor != null && !ActiveThemes.Contains(neighbor.theme))
                {
                    ActiveThemes.Add(neighbor.theme);
                }
            }
        }
    }

    private Climate DetermineClimate(Location location)
    {
        switch (location.terrainCity)
        {
            case Terrain.Snow: return Climate.Arctic;
            case Terrain.Desert: return Climate.mediterane;
            case Terrain.Jungle: return Climate.tropic;
            default: return Climate.moderate;
        }
    }
}