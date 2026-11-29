// Assets\Scripts\City\Exits\ExitPlanner.cs

using System;
using System.Collections.Generic;
using UnityEngine;

public class ExitPlanner
{
    public bool placeBorderControls = true;
    public bool placeHarbour = true;
    public bool placeAirport = true;

    private CityMap city;
    private Location currentLocation;

    private struct ReservedTileArea
    {
        public Vector2Int origin;
        public Vector2Int size;
        public ReservedTileArea(Vector2Int o, Vector2Int s) { origin = o; size = s; }
    }

    public List<ExitLocationData> Plan(CityMap cityMap, Location location)
    {
        city = cityMap;
        currentLocation = location;
        var exits = new List<ExitLocationData>();
        if (city == null) return exits;

        if (placeBorderControls) exits.AddRange(GenerateBorderControls());
        if (placeHarbour && LocationTouchesOcean()) exits.AddRange(GenerateHarbourLocations());
        if (placeAirport && currentLocation != null && currentLocation.hasAirport)
        {
            var ap = GenerateAirportLocation();
            if (ap != null) exits.Add(ap);
        }
        return exits;
    }

    private List<ExitLocationData> GenerateBorderControls()
    {
        var result = new List<ExitLocationData>();
        MapPoint[] borderExits = city.GetBorderCrossingPositions();
        if (borderExits.Length == 0)
            borderExits = city.GetStreetExitPositions();

        int neighbours = currentLocation?.Neigbohrs?.Length ?? 0;
        if (neighbours == 0) return result;
        if (borderExits.Length == 0)
        {
            Debug.LogWarning("No street exits on city border for border controls");
            return result;
        }

        int requestedCount = neighbours;
        if (!LocationTouchesOcean())
            requestedCount = Mathf.Max(2, neighbours + 1);

        int count = Mathf.Min(borderExits.Length, requestedCount);
        for (int i = 0; i < count; i++)
        {
            MapPoint p = borderExits[i];
            ExitDirection dir = GetExitDirection(p);
            Location neighbour = currentLocation.Neigbohrs[i % neighbours];

            result.Add(new ExitLocationData
            {
                exitType = ExitType.BorderControl,
                direction = dir,
                gridPosition = new Vector2Int(p.x, p.y),
                footprint = Vector2Int.one,
                targetCityName = neighbour != null ? neighbour.name : "UnknownCity",
                neighbour = neighbour,
                isActive = true
            });
        }
        return result;
    }

    private ExitDirection GetExitDirection(MapPoint e)
    {
        if (e.y == city.Rows - 1) return ExitDirection.North;
        if (e.y == 0) return ExitDirection.South;
        if (e.x == city.Columns - 1) return ExitDirection.East;
        return ExitDirection.West;
    }

    private bool LocationTouchesOcean() =>
        currentLocation != null && currentLocation.BorderingSeas != null &&
        currentLocation.BorderingSeas.Length > 0;

    private List<ExitLocationData> GenerateHarbourLocations()
    {
        var result = new List<ExitLocationData>();
        foreach (var area in FindReservedTileAreas(e => e is HabourTile))
        {
            result.Add(new ExitLocationData
            {
                exitType = ExitType.Harbour,
                direction = DetermineHarbourDirection(area.origin),
                gridPosition = area.origin,
                footprint = area.size,
                targetCityName = "Harbour",
                isActive = true
            });
        }
        return result;
    }

    private ExitDirection DetermineHarbourDirection(Vector2Int p)
    {
        // Ocean is always south in your world.
        return ExitDirection.South;
    }

    private ExitLocationData GenerateAirportLocation()
    {
        var areas = FindReservedTileAreas(e => e is AirportTile);
        if (areas.Count == 0) return null;

        var area = areas[0];
        AirportReach reach = AirportManager.Instance != null
            ? AirportManager.Instance.GetReach(currentLocation)
            : AirportReach.None;

        return new ExitLocationData
        {
            exitType = ExitType.Airport,
            direction = DetermineAirportDirection(area.origin),
            gridPosition = area.origin,
            footprint = area.size,
            targetCityName = "Airport",
            airportReach = reach,
            isActive = true
        };
    }

    private ExitDirection DetermineAirportDirection(Vector2Int p)
    {
        if (p.y >= city.Rows / 2) return ExitDirection.North;
        if (p.x >= city.Columns / 2) return ExitDirection.East;
        if (p.x < city.Columns / 2) return ExitDirection.West;
        return ExitDirection.South;
    }

    private List<ReservedTileArea> FindReservedTileAreas(Predicate<MapElement> matches)
    {
        var areas = new List<ReservedTileArea>();
        bool[,] visited = new bool[city.Rows, city.Columns];

        for (int y = 0; y < city.Rows; y++)
            for (int x = 0; x < city.Columns; x++)
            {
                if (visited[y, x] || !matches(city.GetMapElement(y, x))) continue;

                var q = new Queue<Vector2Int>();
                q.Enqueue(new Vector2Int(x, y));
                visited[y, x] = true;
                int minX = x, maxX = x, minY = y, maxY = y;

                while (q.Count > 0)
                {
                    var c = q.Dequeue();
                    minX = Mathf.Min(minX, c.x); maxX = Mathf.Max(maxX, c.x);
                    minY = Mathf.Min(minY, c.y); maxY = Mathf.Max(maxY, c.y);
                    TryEnqueue(c.x + 1, c.y, matches, visited, q);
                    TryEnqueue(c.x - 1, c.y, matches, visited, q);
                    TryEnqueue(c.x, c.y + 1, matches, visited, q);
                    TryEnqueue(c.x, c.y - 1, matches, visited, q);
                }

                areas.Add(new ReservedTileArea(
                    new Vector2Int(minX, minY),
                    new Vector2Int(maxX - minX + 1, maxY - minY + 1)));
            }
        return areas;
    }

    private void TryEnqueue(int x, int y, Predicate<MapElement> m, bool[,] v, Queue<Vector2Int> q)
    {
        if (x < 0 || y < 0 || x >= city.Columns || y >= city.Rows || v[y, x]) return;
        if (!m(city.GetMapElement(y, x))) return;
        v[y, x] = true;
        q.Enqueue(new Vector2Int(x, y));
    }
}
