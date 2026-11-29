using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Timeline;

public enum Continent { Asia, Africa, NorthAmerica, SouthAmerica, Europe, Oceania, World, Sea };
public enum Climate { Arctic, moderate, mediterane, tropic };
public enum Terrain { Urban, Rural, Farm, Forest, Desert, Swamp, Mountain, Snow, Beach, Jungle, Plains, Industrial, Vulcano, Sewer, Cave }

public enum Theme
{
    Residential,     // housing, couchsurfing, social home base
    Commercial,      // generic shops, everyday economy
    Industrial,      // factories, vending machines, fast food, cheap processed goods

    Banking,         // currency exchange, transfers, financial services
    Shady,           // black markets, gambling, illegal trade
    Bureaucratic,    // visas, police, documents, restrictions

    Farming,         // bulk ingredients, raw food supply
    Recycling,       // trash conversion, salvage economy

    Travel,          // logistics, inventory expansion, travel services
    Luxury,          // high-end services, time-saving efficiency

    Fashion,         // clothing, styling, appearance systems
    Health,          // healing, condition reset, body modifications

    Cooking,         // restaurants, cooking tools, culinary density
    Learning,        // schools, books, knowledge systems
    Cultural,        // museums, exhibitions, “credits”, history

    Animals,         // zoos, animal interactions, creature systems
    Music,           // concerts, instruments, environmental audio effects
    Sport,           // gyms, physical stat modifiers, stadium events

    WeatherControl,  // forecasting influence, climate services, gear shops
    Holiday,         // temporary festivals, tourism spikes

    Spooky           // anomalies, perception distortion, strange events
}



[CreateAssetMenu(fileName = "new Location", menuName = "Location/Location")]
public class Location : ScriptableObject
{
    public Sprite Flag;

    public Theme theme;

    public enum CountrySize { Tiny, small, mediocre, big, huge };
    public CountrySize countrySize;
    public CurrencyName localCurrency;

    public Terrain terrainCity;
    public Terrain terrainCountry;

    public bool isRegion;
    public Location partOf;

    public ItemFoods NationalFood;
    public Transform Coords;
    public Transform CountryOutline;
    public Continent Conti;

    public Location[] Neigbohrs;

    public Location[] BorderingSeas;
    public AudioClip clip;

    public bool hasAirport;

    private List<Location> allConnections;

    public Location GetContinentLocation()
    {
        Location continent = null;
        Location current = this;
        var visited = new HashSet<Location>();

        while (current != null && visited.Add(current))
        {
            if (current.Conti != Continent.World && current.Conti != Continent.Sea)
                continent = current;

            if (current.partOf == null)
                break;

            if (current.partOf.Conti == Continent.World)
                return continent;

            current = current.partOf;
        }

        return continent;
    }

    public IEnumerable<Location> GetConnections()
    {
        if (allConnections == null)
        {
            allConnections = new List<Location>();
        }
        if (allConnections.Count < 1)
        {
            allConnections = Neigbohrs != null
                ? Neigbohrs.ToList()
                : new List<Location>();
            Location airport = hasAirport
                ? Resources.Load<Location>("Airport")
                : null;
            if (airport != null && !allConnections.Contains(airport))
            {
                allConnections.Add(airport);
            }

            Location beach = allConnections.Count == 1
                ? Resources.Load<Location>("Beach")
                : null;
            if (beach != null && !allConnections.Contains(beach))
            {
                allConnections.Add(beach);
            }
        }
        return allConnections;
    }
    public Vector2Int GetCountrysize()
    {
        switch (countrySize)
        {
            case CountrySize.Tiny: return new Vector2Int(2, 2);
            case CountrySize.small: return new Vector2Int(1, 4);
            case CountrySize.mediocre: return new Vector2Int(3, 8);
            case CountrySize.big: return new Vector2Int(2, 12);
            case CountrySize.huge: return new Vector2Int(2, 14);
        }
        return new Vector2Int(2, 5);
    }
    public int GetConnectionCount()
    {
        allConnections = GetConnections().ToList();
        return GetConnections().Count();
    }

    public Location GetLocationByInt(int index)
    {
        return GetConnections().ElementAt(index);
    }
}
