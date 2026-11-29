// Assets/Scripts/City/CityEventSystem.cs
using System.Collections.Generic;
using UnityEngine;

public static class CityEventSystem
{
    // City-specific events based on time, weather, and location
    public static List<ActiveEvent> GetEventsForCity(Location location, int year, int month, int day, Weather weather)
    {
        List<ActiveEvent> events = new List<ActiveEvent>();

        if (location == null) return events;

        // Determine season from month
        Season season = GetSeason(month);
        bool isWeekend = IsWeekend(day);

        // Check for city-specific events
        switch (season)
        {
            case Season.Spring:
                // Farmers markets in farming/rural cities in spring
                if ((location.terrainCity == Terrain.Farm || location.terrainCity == Terrain.Rural) &&
                    month == 4 && isWeekend)
                {
                    events.Add(CreateEvent(EventType.FarmersMarket, location));
                }
                break;

            case Season.Summer:
                // Beach events in coastal cities
                if (IsCoastal(location) && (weather == Weather.Sunny || weather == Weather.Cloudy))
                {
                    events.Add(CreateEvent(EventType.BeachDay, location));

                    if (isWeekend)
                        events.Add(CreateEvent(EventType.OutdoorConcert, location));
                }

                // BBQs in residential cities on weekends
                if (location.theme == Theme.Residential && isWeekend)
                {
                    events.Add(CreateEvent(EventType.FrontYardBBQ, location));
                }
                break;

            case Season.Fall:
                // Harvest festivals in farming cities
                if (location.terrainCity == Terrain.Farm && isWeekend)
                {
                    events.Add(CreateEvent(EventType.FarmersMarket, location));
                }
                break;

            case Season.Winter:
                // Holiday markets in commercial/banking cities
                if ((location.theme == Theme.Commercial || location.theme == Theme.Banking) &&
                    month == 12 && day > 15)
                {
                    events.Add(CreateEvent(EventType.HolidayMarket, location));
                }
                break;
        }

        // Culture-specific events
        if (location.Conti == Continent.Asia && month == 1 && day == 1)
        {
            events.Add(CreateEvent(EventType.Festival, location));
        }

        return events;
    }

    private static Season GetSeason(int month)
    {
        if (month >= 3 && month <= 5) return Season.Spring;
        if (month >= 6 && month <= 8) return Season.Summer;
        if (month >= 9 && month <= 11) return Season.Fall;
        return Season.Winter;
    }

    private static bool IsWeekend(int day)
    {
        return day % 7 == 0 || day % 7 == 6;
    }

    private static bool IsCoastal(Location location)
    {
        return location.BorderingSeas != null && location.BorderingSeas.Length > 0;
    }

    private static ActiveEvent CreateEvent(EventType type, Location location)
    {
        ActiveEvent evt = new ActiveEvent();
        evt.Type = type;
        evt.EventName = type.ToString();
        evt.Location = location;

        switch (type)
        {
            case EventType.FarmersMarket:
                evt.AssociatedThemes = new List<Theme> { Theme.Farming, Theme.Cooking };
                evt.AllowedBuildingTypes = new List<BuildingType> { BuildingType.Filler, BuildingType.Shop };
                evt.BuildingDensityModifier = 0.5f;
                evt.EventDescription = "Local farmers selling fresh produce";
                break;

            case EventType.OutdoorConcert:
                evt.AssociatedThemes = new List<Theme> { Theme.Music, Theme.Cultural };
                evt.BlockedBuildingTypes = new List<BuildingType> { BuildingType.Home, BuildingType.Accommodation };
                evt.EventDescription = "Live music in the city center";
                break;

            case EventType.BeachDay:
                evt.AssociatedThemes = new List<Theme> { Theme.Travel, Theme.Luxury };
                evt.BuildingDensityModifier = 0.3f;
                evt.EventDescription = "Towels on the beach - perfect weather!";
                break;

            case EventType.FrontYardBBQ:
                evt.AssociatedThemes = new List<Theme> { Theme.Cooking, Theme.Residential };
                evt.EventDescription = "Neighborhood BBQ parties";
                break;

            case EventType.HolidayMarket:
                evt.AssociatedThemes = new List<Theme> { Theme.Holiday, Theme.Commercial };
                evt.BuildingDensityModifier = 1.5f;
                evt.EventDescription = "Festive holiday market stalls";
                break;

            case EventType.Festival:
                evt.AssociatedThemes = new List<Theme> { Theme.Cultural, Theme.Holiday };
                evt.BuildingDensityModifier = 1.2f;
                evt.EventDescription = "Cultural festival celebration";
                break;
        }

        return evt;
    }
}

// These enums and classes can go here or in their own files

[System.Serializable]
public class ActiveEvent
{
    public string EventName;
    public string EventDescription;
    public EventType Type;
    public Season Season;
    public Location Location;
    public List<Theme> AssociatedThemes;
    public float BuildingDensityModifier = 1.0f;
    public List<BuildingType> AllowedBuildingTypes;
    public List<BuildingType> BlockedBuildingTypes;

    public bool IsBuildingAllowed(BuildingData building)
    {
        if (BlockedBuildingTypes != null && BlockedBuildingTypes.Contains(building.buildingType))
            return false;

        if (AllowedBuildingTypes != null && AllowedBuildingTypes.Count > 0)
            return AllowedBuildingTypes.Contains(building.buildingType);

        return true;
    }

    public float GetBuildingScoreBoost(BuildingData building)
    {
        if (AssociatedThemes != null && building.themes != null)
        {
            foreach (var theme in AssociatedThemes)
            {
                if (building.themes.Contains(theme))
                    return 40;
            }
        }
        return 0;
    }
}

public enum EventType
{
    FarmersMarket,
    OutdoorConcert,
    BeachDay,
    FrontYardBBQ,
    Festival,
    HolidayMarket
}