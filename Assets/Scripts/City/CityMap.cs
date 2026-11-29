using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;
using System;

public struct MapPoint
{
    public int x;
    public int y;
    public Direction lastDirection;

    public MapPoint(int x, int y, Direction lastDirection = Direction.None)
    {
        this.x = x;
        this.y = y;
        this.lastDirection = lastDirection;
    }
}

public class CityMap
{
    private static readonly (int dx, int dy, Direction direction)[] orthogonalDirections =
 {
        (0, 1, Direction.North),   // Up
        (0, -1, Direction.South),  // Down
        (1, 0, Direction.East),    // Right
        (-1, 0, Direction.West)    // Left
    };
    private int TimeOut = 5000;
    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public List<Street> Streets { get; private set; }

    public CityGenerationStats Stats { get; set; }
    private int minDistanceCorner;
    private int minDistanceBorder;
    private int minDistanceStreet;

    private Vector2Int citySize;
    private readonly BeachRule beachRule;
    float minBuildThreshold = 0.2f;
    private List<Vector2Int> bridgeSpawnPoints;
    private List<Vector2Int> borderCrossingCells;
    private Location currentLocation;
    private bool mapHasRiver = false;
    private bool haborIsWestOfRiver = false;
    private MapElement[,] Matrix;
    private bool[,] Connections;
    private int degreeOfFreedom = 0;
    private List<MapPoint> CulDeSacs;
    private bool[,] culDeSacStreetCells;
    private MapElement[] allConnextions;

    private List<Vector2Int> densityHubs = new List<Vector2Int>();
    private List<Vector2Int> haborPlaces;

    public struct WaterCorner
    {
        public Vector2Int cell;
        // public CornerKind corner;   // NW, NE, SE, SW
    }
    // public IReadOnlyList<WaterCorner> WaterCorners => waterCorners;

    private float[,] densityMap;  // Add density map field

    public float[,] DensityMap => densityMap;
    public Location CurrentLocation => currentLocation;

    private List<Vector2Int> bridgeLocations;
    private List<Vector2Int> safetyIslands;
    public IReadOnlyList<Vector2Int> SafetyIslands => safetyIslands;

    public IReadOnlyList<Vector2Int> BridgeLocations => bridgeLocations;

    public CityMap(Vector2Int citySize, Location currentLocation)
        : this(citySize, currentLocation, BeachRule.OneRow)
    {
    }

    public CityMap(
        Vector2Int citySize,
        Location currentLocation,
        BeachRule beachRule)
    {
        this.citySize = citySize;
        this.Rows = citySize.y;
        this.Columns = citySize.x;
        Matrix = new MapElement[Rows, Columns];
        culDeSacStreetCells = new bool[Rows, Columns];
        this.currentLocation = currentLocation;
        this.beachRule = beachRule;
        this.Streets = new List<Street>();
        this.minDistanceCorner = CityConstants.MinDistanceCorner;
        this.minDistanceBorder = CityConstants.MinDistanceBorder;
        this.minDistanceStreet = CityConstants.MinDistanceStreet;
        CulDeSacs = new List<MapPoint>();
        this.densityMap = new float[Rows, Columns];
        this.bridgeLocations = new List<Vector2Int>();
        GenerateCity();
    }



    //       SSSSSSSSS     TTTTTTTTT      AAAAAAA      RRRRRRRRR      TTTTTTTTTT
    //      SSS               TT         AAA   AAA     RRR    RRR          TT
    //      SSSSSSSSSS        TT         AAAAAAAAA     RRRRRRRRRR          TT
    //             SSS        TT         AAA   AAA     RRR   RRR           TT
    //      SSSSSSSSS         TT         AAA   AAA     RRR     RRR         TT


    private void GenerateCity()
    {
        bridgeLocations.Clear();
        InitializeMapMatrix();

        int waterType;
        if (currentLocation.BorderingSeas != null &&
            currentLocation.BorderingSeas.Length > 0)
        {
            waterType = UnityEngine.Random.Range(1, 5);
        }
        else
        {
            waterType = UnityEngine.Random.Range(5, 8);
        }

        char[,] waterMatrix = CreateEmptyWaterMatrix();

        switch (waterType)
        {
            case 1:
                waterMatrix = PlaceOcean(waterMatrix);
                break;
            case 2:
                waterMatrix = PlaceRiverToOcean(waterMatrix);
                break;
            case 3:
                waterMatrix = PlaceOceanAndPond(waterMatrix);
                break;
            case 4:
                waterMatrix = PlaceOceanbPondAndRiver(waterMatrix);
                break;
            case 5:
                waterMatrix = PlaceRiver(waterMatrix);
                break;
            case 6:
                waterMatrix = PlacePond(waterMatrix);
                break;
            case 7:
                waterMatrix = PlaceRiverAndPond(waterMatrix);
                break;
            default:
                waterMatrix = CreateEmptyWaterMatrix();
                break;
        }
        DrawBeach();
        DrawWetBeach();
        PlanBorderCrossings();
        haborPlaces = FindHabourPlaces(waterMatrix);

        List<Vector2Int> AirportPlaces = FindAirportPlaces('X', waterMatrix);

        GenerateDensityCenters();
        GenerateDensityMap();

        MapPoint[] firstStreet = PlanFirstStreet(haborPlaces, AirportPlaces, bridgeSpawnPoints, waterMatrix);
        PlaceStreetOnMap(firstStreet);

        finishStreetNetwork();
        PlaceDisconnectedBridge();
        PlaceCulDeSacs();
        UpdateDensityWithStreets();
        CollectSafetyIslands();
    }

    // <summary>
    // Gets the MapElement at the specified row and column. 
    // Row corresponds to Y-axis (height), Column corresponds to X-axis (width).
    // </summary>
    // <param name="row">Y position (0 to Rows-1)</param>
    // <param name="col">X position (0 to Columns-1)</param>
    // <returns>MapElement at the specified position, clamped to valid bounds if out of range</returns>

    private void GenerateDensityCenters()
    {
        densityHubs.Clear();

        if (bridgeSpawnPoints?.Count > 0)
            densityHubs.Add(bridgeSpawnPoints[0]);

        if (haborPlaces?.Count > 0)
            densityHubs.Add(haborPlaces[0]);

        if (HasLandmark())
            densityHubs.Add(GetLandmarkCenter());

        if (densityHubs.Count == 0)
            densityHubs.Add(GetRandomCenter());
    }

    // NEW: Generate the actual density map
    private void GenerateDensityMap()
    {
        float maxRadius = 15f;
        float falloffStrength = 1.5f;
        float streetInfluenceRadius = 4f;

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                float density = 0f;

                // Hub influence
                foreach (var hub in densityHubs)
                {
                    float dist = Vector2Int.Distance(new Vector2Int(c, r), hub);
                    float t = Mathf.Clamp01(dist / maxRadius);
                    density += Mathf.Pow(1f - t, falloffStrength);
                }

                // Perlin noise variation
                float noise = Mathf.PerlinNoise(c * 0.1f, r * 0.1f) * 0.2f;
                density += noise;

                // Continent modifier (you'll need to implement this)
                float continentModifier = GetContinentDensityModifier();
                density += continentModifier;

                density = Mathf.Clamp01(density);

                // Apply minimum build threshold
                float minBuildThreshold = 0.2f;
                if (density < minBuildThreshold)
                    density = 0f;

                densityMap[r, c] = density;
            }
        }
    }

    // NEW: Update density based on streets (call after placing streets)
    private void UpdateDensityWithStreets()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                float distanceToStreet = GetDistanceToNearestStreet(c, r);
                float streetBoost = Mathf.Clamp01(1f - (distanceToStreet / 4f));
                densityMap[r, c] += streetBoost * 0.5f;
                densityMap[r, c] = Mathf.Clamp01(densityMap[r, c]);
            }
        }
    }

    // NEW: Helper to find nearest street distance
    private float GetDistanceToNearestStreet(int x, int y)
    {
        float minDist = float.MaxValue;
        int searchRadius = 10;

        for (int dy = -searchRadius; dy <= searchRadius; dy++)
        {
            for (int dx = -searchRadius; dx <= searchRadius; dx++)
            {
                int nx = x + dx;
                int ny = y + dy;

                if (IsInBounds(nx, ny, Rows, Columns) && Matrix[ny, nx] is StreetTile)
                {
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist < minDist)
                        minDist = dist;
                }
            }
        }

        return minDist == float.MaxValue ? searchRadius : minDist;
    }

    // Helper methods you need to implement
    private bool HasLandmark() { return false; } // Implement based on your needs
    private Vector2Int GetLandmarkCenter() { return new Vector2Int(Columns / 2, Rows / 2); }
    private Vector2Int GetRandomCenter()
    {
        return new Vector2Int(
            UnityEngine.Random.Range(Columns / 3, 2 * Columns / 3),
            UnityEngine.Random.Range(Rows / 3, 2 * Rows / 3)
        );
    }
    private float GetContinentDensityModifier() { return 0f; } // Implement based on continent type

    // Modified method to include density influence in pathfinding
    private int GetTileCost(MapPoint point)
    {
        int additionalBorderCost = 5;
        int baseCost;

        if (Matrix[point.y, point.x] is EmptyTile) baseCost = 1;
        else if (Matrix[point.y, point.x] is StreetTile) baseCost = 2;
        else if (Matrix[point.y, point.x] is BuildingTile) baseCost = 3;
        else return int.MaxValue;

        int borderCost = IsNearBorder(point) ? additionalBorderCost : 0;

        // NEW: Density influence - higher density areas are more expensive to build through
        float densityCost = 0f;
        if (densityMap != null && point.y < Rows && point.x < Columns)
        {
            // Prefer building through lower density areas (cheaper)
            densityCost = (1f - densityMap[point.y, point.x]) * 2f;
        }

        return baseCost + borderCost + (int)densityCost;
    }

    public MapElement GetMapElement(int row, int col)
    {
        if (col < 0)
        {
            Debug.LogError("GET MAP ELEMENT ==> Column=" + col + " for matrix is less than 0");
            col = 0;
        }
        if (row < 0)
        {
            Debug.LogError("GET MAP ELEMENT ==> Row=" + row + " for matrix is less than 0");
            row = 0;
        }
        if (col > Matrix.GetLength(1) - 1)
        {
            Debug.LogError("GET MAP ELEMENT ==> Column=" + col + " for matrix is greater than " + (Matrix.GetLength(1) - 1));
            col = Matrix.GetLength(1) - 1;
        }
        if (row > Matrix.GetLength(0) - 1)
        {
            Debug.LogError("GET MAP ELEMENT ==> Row=" + row + " for matrix is greater than " + (Matrix.GetLength(0) - 1));
            row = Matrix.GetLength(0) - 1;
        }
        return Matrix[row, col];
    }

    public void SetMapElement(int row, int col, MapElement element)
    {
        if (col < 0 || row < 0 || col >= Matrix.GetLength(1) || row >= Matrix.GetLength(0))
        {
            Debug.LogError($"SET MAP ELEMENT ==> Invalid position ({row}, {col}) for matrix");
            return;
        }
        Matrix[row, col] = element;
    }

    private void InitializeMapMatrix()
    {
        for (int r = 0; r < Matrix.GetLength(0); r++)
        {
            for (int c = 0; c < Matrix.GetLength(1); c++)
            {
                Matrix[r, c] = new EmptyTile();
            }
        }
    }

    private string GetTileCode(bool west, bool north, bool east, bool south)
    {
        string code = "Tile_";

        if (west) code += "w";
        if (north) code += "n";
        if (east) code += "e";
        if (south) code += "s";

        return code;
    }


    //      SSSSSSSSS     TTTTTTTTTT     RRRRRRRRR      EEEEEEEEEE    EEEEEEEEEE   TTTTTTTTTT
    //     SSS                TT         RRR    RRR     EEE           EEE              TT
    //     SSSSSSSSSS         TT         RRRRRRRRRR     EEEEEEEEE     EEEEEEEEE        TT
    //            SSS         TT         RRR   RRR      EEE           EEE              TT
    //     SSSSSSSSS          TT         RRR    RRR     EEEEEEEEEE    EEEEEEEEEE       TT    

    #region 
    private void finishStreetNetwork()
    {
        if (borderCrossingCells == null) return;
        foreach (var crossing in borderCrossingCells)
        {
            if (Matrix[crossing.y, crossing.x] is StreetTile) continue;   // already linked
            // Reconnect crossings deterministically without advancing Unity's RNG stream.
            Vector2Int start = GetNearestCenterStreetTile(crossing);
            var from = new MapPoint(crossing.x, crossing.y, Direction.None);
            var to = new MapPoint(start.x, start.y, Direction.None);
            var path = GetPathAvoidingBuildings(from, to);
            if (path != null && path.Count > 0) PlaceStreetOnMap(path.ToArray());
        }
    }

    private Vector2Int GetNearestCenterStreetTile(Vector2Int origin)
    {
        Vector2Int nearestStreet = new Vector2Int(Columns / 2, Rows / 2);
        int nearestDistance = int.MaxValue;

        for (int r = minDistanceBorder; r < Rows - minDistanceBorder; r++)
        {
            for (int c = minDistanceBorder; c < Columns - minDistanceBorder; c++)
            {
                if (!(Matrix[r, c] is StreetTile)) continue;

                int distance = Mathf.Abs(c - origin.x) + Mathf.Abs(r - origin.y);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestStreet = new Vector2Int(c, r);
                }
            }
        }

        return nearestStreet;
    }

    private MapPoint[] PlanFirstStreet(List<Vector2Int> habors, List<Vector2Int> airports, List<Vector2Int> bridges, char[,] waterMatrix)
    {
        MapPoint[] firstStreet = new MapPoint[0];

        if (bridges == null) bridges = new List<Vector2Int>();

        if (bridges.Count < 1 && habors.Count < 1 && !currentLocation.hasAirport) return ConnectSingle();

        if (bridges.Count > 0 && habors.Count > 0 && currentLocation.hasAirport)
        {
            MapPoint[] bridge = ConnectSingleBridge(bridgeSpawnPoints, 0);
            degreeOfFreedom += 2;

            MapPoint[] haboursSlipRoads = ConnectSingleHabour(habors, 1, waterMatrix);
            degreeOfFreedom += 1;

            MapPoint[] airportSlipRoads = ConnectSingleAirport(airports, 0, waterMatrix);
            degreeOfFreedom += 1;

            firstStreet = ConnectAllThree(bridge, airportSlipRoads, haboursSlipRoads);
        }
        else if (bridges.Count > 0 && habors.Count > 0)
        {
            MapPoint[] bridge = ConnectSingleBridge(bridgeSpawnPoints, 0);
            degreeOfFreedom += 2;

            MapPoint[] haboursSlipRoads = ConnectSingleHabour(habors, 1, waterMatrix);
            degreeOfFreedom += 1;

            firstStreet = ConnectBridgeAndHarbor(haboursSlipRoads, bridge);
        }
        else if (bridges.Count > 0 && currentLocation.hasAirport)
        {
            MapPoint[] bridge = ConnectSingleBridge(bridgeSpawnPoints, 0);
            degreeOfFreedom += 2;

            MapPoint[] airportSlipRoads = ConnectSingleAirport(airports, 0, waterMatrix);
            degreeOfFreedom += 1;

            firstStreet = ConnectBridgeAndAirport(airportSlipRoads, bridge);
        }
        else if (habors.Count > 0 && currentLocation.hasAirport)
        {
            MapPoint[] haborSliRoads = ConnectSingleHabour(habors, 1, waterMatrix);
            degreeOfFreedom += 1;

            MapPoint[] airportSlipRoads = ConnectSingleAirport(airports, 0, waterMatrix);
            degreeOfFreedom += 1;
            firstStreet = ConnectHarborAndAirport(haborSliRoads, airportSlipRoads);
        }
        else if (bridges.Count > 0)
        {
            firstStreet = ConnectSingleBridge(bridgeSpawnPoints, 0);
            degreeOfFreedom += 2;
        }
        else if (habors.Count > 0)
        {
            firstStreet = ConnectSingleHabour(habors, 1, waterMatrix);
            degreeOfFreedom += 1;
        }
        else if (currentLocation.hasAirport)
        {
            firstStreet = ConnectSingleAirport(airports, 0, waterMatrix);
            degreeOfFreedom += 1;
        }
        else
        {
            ConnectSingle();
        }
        return firstStreet;
    }


    private MapPoint ChooseBridgeSpawnPoint()
    {
        List<Vector2Int> validBridgePoints = new List<Vector2Int>();
        foreach (Vector2Int bridgePoint in bridgeSpawnPoints)
        {
            if (bridgePoint.x > 0 && bridgePoint.x < Columns - 1 && IsInBounds(bridgePoint.x, bridgePoint.y, Rows, Columns))
            {
                validBridgePoints.Add(bridgePoint);
            }
        }

        List<Vector2Int> candidates = validBridgePoints.Count > 0 ? validBridgePoints : bridgeSpawnPoints;
        Vector2Int selectedBridgePoint = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        Matrix[selectedBridgePoint.y, selectedBridgePoint.x] = new BridgeTile();
        bridgeLocations.Add(selectedBridgePoint);

        return new MapPoint
        {
            x = selectedBridgePoint.x,
            y = selectedBridgePoint.y,
            lastDirection = Direction.None
        };
    }
    private List<Vector2Int> FindHabourPlaces(char[,] waterMatrix)
    {
        List<Vector2Int> habourPlaces = new List<Vector2Int>();

        // Keep one in-bounds row north of the harbour for its street connection.
        for (int r = 1; r <= Rows - 4; r++)
        {
            for (int c = 0; c <= Columns - 5; c++)
            {
                if (waterMatrix[r, c] == 'X' ||
                     waterMatrix[r, c] == 'W' ||
                     waterMatrix[r, c] == 'E')
                {
                    if (waterMatrix[r - 1, c + 0] == 'O' &&
                         waterMatrix[r - 1, c + 1] == 'O' &&
                         waterMatrix[r - 1, c + 2] == 'O' &&
                         waterMatrix[r - 1, c + 3] == 'O'
                       )
                    {
                        habourPlaces.Add(new Vector2Int(c, r));
                    }
                }
            }
        }
        if (habourPlaces.Count < 1)
        {
            waterMatrix = PlaceOcean(waterMatrix);
            DrawBeach();
            for (int r = 1; r <= Rows - 4; r++)
            {
                for (int c = 0; c <= Columns - 5; c++)
                {
                    if (waterMatrix[r, c] == 'X' ||
                         waterMatrix[r, c] == 'W' ||
                         waterMatrix[r, c] == 'E')
                    {
                        if (waterMatrix[r - 1, c + 0] == 'O' &&
                             waterMatrix[r - 1, c + 1] == 'O' &&
                             waterMatrix[r - 1, c + 2] == 'O' &&
                             waterMatrix[r - 1, c + 3] == 'O'
                           )
                        {
                            habourPlaces.Add(new Vector2Int(c, r));
                        }
                    }
                }
            }
        }
        return habourPlaces;
    }

    private List<Vector2Int> FindAirportPlaces(char riverSide, char[,] waterMatrix)
    {
        List<Vector2Int> airportPlaces = new List<Vector2Int>();

        for (int r = 0; r <= Rows - 3; r++)
        {
            for (int c = 0; c <= Columns - 5; c++)
            {
                bool isValidArea = true;

                for (int rOffset = 0; rOffset < 3; rOffset++)
                {
                    for (int cOffset = 0; cOffset < 5; cOffset++)
                    {
                        if (waterMatrix[r + rOffset, c + cOffset] != riverSide)
                        {
                            isValidArea = false;
                            break;
                        }
                    }
                    if (!isValidArea)
                    {
                        break;
                    }
                }
                if (isValidArea)
                {
                    airportPlaces.Add(new Vector2Int(c, r));
                }
            }
        }
        return airportPlaces;
    }
    private MapPoint[] ConnectSingle()
    {
        int counter = 0;
        bool foundValidCell = false;
        int startX = 0;
        int startY = 0;

        while (counter < 1000 && !foundValidCell)
        {
            startX = UnityEngine.Random.Range(Columns / 4, Columns / 4 + Columns / 2);
            startY = UnityEngine.Random.Range(Rows / 4, Rows / 4 + Rows / 2);

            foundValidCell = Matrix[startY, startX] is EmptyTile;
            counter++;
        }
        return new MapPoint[] { new MapPoint { x = startX, y = startY, lastDirection = Direction.None } };
    }
    /// <summary>
    /// Paints a rectangular ocean basin from the south edge of a harbour footprint
    /// down to the bottom of the map. Deliberately blocky — a dredged, human-made
    /// harbour channel. Does not touch the harbour tiles themselves.
    ///
    /// Convention reminder: Matrix is [row, col] = [y, x]. Find the placed harbour
    /// tiles directly, then carve from their bottom edge through row zero.
    /// </summary>
    private void CarveHarbourBasin()
    {
        int leftColumn = Columns;
        int rightColumn = -1;
        int bottomHarbourRow = Rows;

        // Anchor the basin to the actual footprint so it cannot drift if the
        // harbour placement coordinates or footprint dimensions change.
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                if (!(Matrix[r, c] is HabourTile))
                    continue;

                leftColumn = Mathf.Min(leftColumn, c);
                rightColumn = Mathf.Max(rightColumn, c);
                bottomHarbourRow = Mathf.Min(bottomHarbourRow, r);
            }
        }

        if (rightColumn < leftColumn)
            return;

        for (int r = bottomHarbourRow - 1; r >= 0; r--)
            for (int c = leftColumn; c <= rightColumn; c++)
                if (IsInBounds(c, r, Rows, Columns) && !(Matrix[r, c] is BridgeTile))
                    Matrix[r, c] = new OceanTile();


    }
    private MapPoint[] ConnectSingleHabour(List<Vector2Int> possibleCells, int streeteIndex, char[,] waterMatrix)
    {
        int randy = UnityEngine.Random.Range(0, possibleCells.Count);
        Vector2Int location = possibleCells[randy];

        // location is stored as (x, y), while Matrix is indexed [y, x].
        for (int cOffset = 0; cOffset < 4; cOffset++)
        {
            for (int rOffset = 0; rOffset < 3; rOffset++)
            {
                int c = location.x + cOffset;
                int r = location.y + rOffset;
                if (!IsInBounds(c, r, Rows, Columns)) continue;
                Matrix[r, c] = new HabourTile();
            }
        }

        // The basin is directly below the harbour and reaches the bottom row.
        CarveHarbourBasin();
        haborIsWestOfRiver = waterMatrix[location.y, location.x] == 'W';

        MapPoint[] mapPoints = new MapPoint[]
        {
            new MapPoint { x = location.x + 0, y = location.y + 3, lastDirection = Direction.North },
            new MapPoint { x = location.x + 1, y = location.y + 3, lastDirection = Direction.North },
            new MapPoint { x = location.x + 2, y = location.y + 3, lastDirection = Direction.North },
            new MapPoint { x = location.x + 3, y = location.y + 3, lastDirection = Direction.North },
        };

        return mapPoints;
    }
    private MapPoint[] ConnectSingleAirport(List<Vector2Int> possibleCells, int streeteIndex, char[,] waterMatrix)
    {
        if (possibleCells.Count < 1)
        {
            char side = haborIsWestOfRiver ? 'E' : 'W';
            possibleCells = FindAirportPlaces(side, waterMatrix);

            if (possibleCells.Count < 1)
            {
                side = haborIsWestOfRiver ? 'W' : 'E';
                possibleCells = FindAirportPlaces(side, waterMatrix);
            }
        }

        int randy = UnityEngine.Random.Range(0, possibleCells.Count);
        Vector2Int location = possibleCells[randy];
        for (int c = 0; c < 6; c++)
        {
            for (int r = 0; r < 4; r++)
            {
                if (location.y + r > Rows - 1 || location.x + c > Columns - 1) continue;
                Matrix[location.y + r, location.x + c] = new AirportTile();
            }
        }

        MapPoint[] mapPoints = new MapPoint[]
        {
            new MapPoint { y = location.y - 1, x = location.x + 0, lastDirection = Direction.North },
            new MapPoint { y = location.y - 1, x = location.x + 1, lastDirection = Direction.South },
            new MapPoint { y = location.y - 1, x = location.x + 2, lastDirection = Direction.South },
            new MapPoint { y = location.y - 1, x = location.x + 3, lastDirection = Direction.South },
            new MapPoint { y = location.y - 1, x = location.x + 4, lastDirection = Direction.South },
            new MapPoint { y = location.y - 1, x = location.x + 5, lastDirection = Direction.South },

            new MapPoint { y = location.y + 0, x = location.x + 6, lastDirection = Direction.West },
            new MapPoint { y = location.y + 1, x = location.x + 6, lastDirection = Direction.West },
            new MapPoint { y = location.y + 2, x = location.x + 6, lastDirection = Direction.West },
            new MapPoint { y = location.y + 3, x = location.x + 6, lastDirection = Direction.West },

            new MapPoint { y = location.y + 0, x = location.x -1, lastDirection = Direction.East },
            new MapPoint { y = location.y + 1, x = location.x -1, lastDirection = Direction.East },
            new MapPoint { y = location.y + 2, x = location.x -1, lastDirection = Direction.East },
            new MapPoint { y = location.y + 3, x = location.x -1, lastDirection = Direction.East },
        };
        return mapPoints;
    }

    private MapPoint[] GetEmptyBorderCells()
    {
        List<MapPoint> borderCells = new List<MapPoint>();
        for (int r = 0; r < Rows; r++)
        {
            if (Matrix[r, 0] is EmptyTile) borderCells.Add(new MapPoint(0, r, Direction.None));
            if (Matrix[r, Columns - 1] is EmptyTile) borderCells.Add(new MapPoint(Columns - 1, r, Direction.None));
        }
        for (int c = 1; c < Columns - 1; c++)
        {
            if (Matrix[0, c] is EmptyTile) borderCells.Add(new MapPoint(c, 0, Direction.None));
            if (Matrix[Rows - 1, c] is EmptyTile) borderCells.Add(new MapPoint(c, Rows - 1, Direction.None));
        }
        return borderCells.ToArray();
    }

    public MapPoint[] GetBorderExitPositions()
    {
        return GetEmptyBorderCells();
    }

    public MapPoint[] GetStreetExitPositions()
    {
        List<MapPoint> exits = new List<MapPoint>();

        for (int r = 0; r < Rows; r++)
        {
            if (Matrix[r, 0].IsWalkable) exits.Add(new MapPoint(0, r, Direction.West));
            if (Matrix[r, Columns - 1].IsWalkable) exits.Add(new MapPoint(Columns - 1, r, Direction.East));
        }

        for (int c = 1; c < Columns - 1; c++)
        {
            if (Matrix[0, c].IsWalkable) exits.Add(new MapPoint(c, 0, Direction.South));
            if (Matrix[Rows - 1, c].IsWalkable) exits.Add(new MapPoint(c, Rows - 1, Direction.North));
        }

        return exits.ToArray();
    }

    public MapPoint[] GetBorderCrossingPositions()
    {
        if (borderCrossingCells == null || borderCrossingCells.Count == 0)
            return new MapPoint[0];

        MapPoint[] exits = new MapPoint[borderCrossingCells.Count];
        for (int crossingIndex = 0; crossingIndex < borderCrossingCells.Count; crossingIndex++)
        {
            Vector2Int crossing = borderCrossingCells[crossingIndex];
            exits[crossingIndex] = new MapPoint(
                crossing.x,
                crossing.y,
                GetBorderDirection(crossing.x, crossing.y));
        }

        return exits;
    }

    private Direction GetBorderDirection(int x, int y)
    {
        if (y == Rows - 1) return Direction.North;
        if (y == 0) return Direction.South;
        if (x == Columns - 1) return Direction.East;
        return Direction.West;
    }
    private Vector2Int GetRandomCenterStreetTile()
    {
        List<Vector2Int> results = new List<Vector2Int>();

        for (int r = minDistanceBorder; r < Rows - minDistanceBorder; r++)
        {
            for (int c = minDistanceBorder; c < Columns - minDistanceBorder; c++)
            {
                if (Matrix[r, c] is StreetTile) results.Add(new Vector2Int(c, r));
            }
        }

        // If no street tiles exist, return a random center position as fallback
        if (results.Count == 0)
        {
            return new Vector2Int(
                UnityEngine.Random.Range(minDistanceBorder, Columns - minDistanceBorder),
                UnityEngine.Random.Range(minDistanceBorder, Rows - minDistanceBorder)
            );
        }

        int randy = UnityEngine.Random.Range(0, results.Count);
        return results[randy];
    }

    private List<MapPoint> GetPathAvoidingBuildings(MapPoint start, MapPoint end)
    {
        bool[,] visited = new bool[Rows, Columns];
        MapPoint[,] parent = new MapPoint[Rows, Columns];
        int[,] cost = new int[Rows, Columns]; // Array to hold the cost of reaching each point

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                cost[r, c] = int.MaxValue;
            }
        }
        cost[start.y, start.x] = 0;

        PriorityQueue<MapPoint> queue = new PriorityQueue<MapPoint>();
        queue.Enqueue(start, 0);
        visited[start.y, start.x] = true;

        while (queue.Count > 0)
        {
            MapPoint current = queue.Dequeue();

            if (current.x == end.x && current.y == end.y)
            {
                return ReconstructPath(parent, start, end);
            }

            foreach (var (dx, dy, direction) in orthogonalDirections)
            {
                int newX = current.x + dx;
                int newY = current.y + dy;

                if (IsInBounds(newX, newY, Rows, Columns) &&
                    !visited[newY, newX] &&
                    (Matrix[newY, newX] is EmptyTile || Matrix[newY, newX] is StreetTile || Matrix[newY, newX] is BuildingTile))
                {
                    int newCost = cost[current.y, current.x] + GetTileCost(new MapPoint(newX, newY));

                    if (newCost < cost[newY, newX])
                    {
                        cost[newY, newX] = newCost;
                        queue.Enqueue(new MapPoint(newX, newY, direction), newCost);
                        parent[newY, newX] = current;
                        visited[newY, newX] = true;
                    }
                }
            }
        }

        return null;
    }

    private List<MapPoint> GetPath(MapPoint start, MapPoint end)
    {
        bool[,] visited = new bool[Rows, Columns];
        MapPoint[,] parent = new MapPoint[Rows, Columns];

        Queue<MapPoint> queue = new Queue<MapPoint>();
        queue.Enqueue(start);
        visited[start.y, start.x] = true;

        while (queue.Count > 0)
        {
            MapPoint current = queue.Dequeue();

            if (current.x == end.x && current.y == end.y)
            {
                return ReconstructPath(parent, start, end);
            }

            foreach (var (dx, dy, direction) in orthogonalDirections)
            {
                int newX = current.x + dx;
                int newY = current.y + dy;

                if (IsInBounds(newX, newY, Rows, Columns) &&
                    !visited[newY, newX] &&
                    (Matrix[newY, newX] is EmptyTile || Matrix[newY, newX] is StreetTile || Matrix[newY, newX] is BuildingTile))
                {
                    queue.Enqueue(new MapPoint(newX, newY, direction));
                    visited[newY, newX] = true;
                    parent[newY, newX] = current;
                }
            }
        }

        return null;
    }
    private static bool IsInBounds(int x, int y, int rows, int cols)
    {
        bool check = x >= 0 && x < cols && y >= 0 && y < rows;
        return check;
    }

    private static List<MapPoint> ReconstructPath(MapPoint[,] parent, MapPoint start, MapPoint end)
    {
        List<MapPoint> path = new List<MapPoint>();
        for (MapPoint at = end; at.x != start.x || at.y != start.y; at = parent[at.y, at.x])
        {
            path.Add(at);
        }
        path.Add(start);
        path.Reverse();
        return path;
    }

    private bool IsNearBorder(MapPoint point)
    {
        int x = point.x;
        int y = point.y;
        int rows = Matrix.GetLength(0);
        int cols = Matrix.GetLength(1);

        return x < minDistanceBorder || x >= cols - minDistanceBorder ||
               y < minDistanceBorder || y >= rows - minDistanceBorder;
    }
    public MapPoint[] GetShortestDistance(MapPoint[] startPoints, MapPoint[] endPoints)
    {
        MapPoint[] bestFitCouple = new MapPoint[2];
        int shortestDistance = int.MaxValue;

        foreach (MapPoint start in startPoints)
        {
            foreach (MapPoint end in endPoints)
            {
                int distance = Math.Abs(start.x - end.x) + Math.Abs(start.y - end.y);

                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    bestFitCouple[0] = start;
                    bestFitCouple[1] = end;
                }
            }
        }

        return bestFitCouple;
    }
    private bool CheckPath(List<MapPoint> path)
    {
        if (path != null) return true;
        else
        {
            Debug.LogWarning("No path found");
            return false;
        }
    }
    private MapPoint[] ConnectSingleBridge(List<Vector2Int> possibleCells, int streeteIndex)
    {
        MapPoint bridge = ChooseBridgeSpawnPoint();

        Matrix[bridge.y, bridge.x] = new BridgeTile();

        if (IsInBounds(bridge.x - 1, bridge.y, Rows, Columns))
            Matrix[bridge.y, bridge.x - 1] = new StreetTile();

        if (IsInBounds(bridge.x + 1, bridge.y, Rows, Columns))
            Matrix[bridge.y, bridge.x + 1] = new StreetTile();

        return new MapPoint[]
       {
            new MapPoint(bridge.x - 1, bridge.y, Direction.East),
            new MapPoint(bridge.x + 1, bridge.y, Direction.West)
       };
    }


    private MapPoint[] ConnectAllThree(MapPoint[] bridges, MapPoint[] habors, MapPoint[] airports)
    {
        MapPoint[] couple = GetShortestDistance(bridges, airports);
        List<MapPoint> path_1 = GetPath(couple[0], couple[1]);

        if (!CheckPath(path_1))
        {
            Debug.LogWarning(" no path between bridge and airport was found");
        }

        couple = GetShortestDistance(bridges, habors);
        List<MapPoint> path_2 = GetPath(couple[0], couple[1]);

        if (CheckPath(path_2))
        {
            path_1.AddRange(path_2);
        }

        degreeOfFreedom = 0;

        return path_1.ToArray();
    }

    private MapPoint[] ConnectBridgeAndHarbor(MapPoint[] habors, MapPoint[] bridges)
    {
        MapPoint[] couple = GetShortestDistance(bridges, habors);
        List<MapPoint> path = GetPath(couple[0], couple[1]);
        bool testResult = CheckPath(path);
        return path.ToArray();
    }

    private MapPoint[] ConnectBridgeAndAirport(MapPoint[] airports, MapPoint[] bridges)
    {
        MapPoint[] couple = GetShortestDistance(bridges, airports);
        List<MapPoint> path = GetPath(couple[0], couple[1]);
        CheckPath(path);
        return path.ToArray();
    }

    private MapPoint[] ConnectHarborAndAirport(MapPoint[] habors, MapPoint[] airports)
    {
        MapPoint[] couple = GetShortestDistance(habors, airports);
        List<MapPoint> path = GetPath(couple[0], couple[1]);
        CheckPath(path);
        degreeOfFreedom = 0;
        return path.ToArray();
    }


    private void PlaceStreetOnMap(MapPoint[] streetSegments)
    {

        for (int segmentIndex = 0; segmentIndex < streetSegments.Length; segmentIndex++)
        {
            MapPoint streetSegment = streetSegments[segmentIndex];
            if (segmentIndex > 0)
            {
                if (streetSegments[segmentIndex - 1].y > streetSegment.y) streetSegment.lastDirection = Direction.East;
                if (streetSegments[segmentIndex - 1].y < streetSegment.y) streetSegment.lastDirection = Direction.West;
                if (streetSegments[segmentIndex - 1].x > streetSegment.x) streetSegment.lastDirection = Direction.North;
                if (streetSegments[segmentIndex - 1].x < streetSegment.x) streetSegment.lastDirection = Direction.South;
            }
            if (IsInBounds(streetSegment.x, streetSegment.y, Rows, Columns))
            {
                MapElement existing = Matrix[streetSegment.y, streetSegment.x];

                if (!(existing is BridgeTile) &&
                    !(existing is BorderCrossingTile) &&
                    !(existing is AirportTile) &&
                    !(existing is HabourTile))
                {
                    Matrix[streetSegment.y, streetSegment.x] = new StreetTile();
                }
            }

            if (segmentIndex == streetSegments.Length - 1 || segmentIndex == 0)
            {
                continue;
            }

            switch (streetSegment.lastDirection)
            {
                case Direction.North:
                    PlaceBuildingsAroundVerticalStreet(streetSegment);
                    break;
                case Direction.South:
                    PlaceBuildingsAroundVerticalStreet(streetSegment);
                    break;
                case Direction.East:
                    PlaceBuildingsAroundHorizontalStreet(streetSegment);
                    break;
                case Direction.West:
                    PlaceBuildingsAroundHorizontalStreet(streetSegment);
                    break;
            }
        }
    }

    private void PlaceBuildingsAroundVerticalStreet(MapPoint streetSegment)
    {
        int[] horizontalOffsets = { -1, 1 };

        foreach (var offset in horizontalOffsets)
        {
            for (int cOffset = 1; cOffset <= 3; cOffset++)
            {
                int newColumn = streetSegment.x + (offset * cOffset);
                if (IsInBounds(newColumn, streetSegment.y, Rows, Columns) && Matrix[streetSegment.y, newColumn] is EmptyTile)
                {
                    if (cOffset > 1)
                    {
                        Matrix[streetSegment.y, newColumn] = new BuildingTile(false, false, false, false);
                    }
                    else if (offset > 0)
                    {
                        // East of the street: the building faces west.
                        Matrix[streetSegment.y, newColumn] = new BuildingTile(true, false, false, false);
                    }
                    else
                    {
                        // West of the street: the building faces east.
                        Matrix[streetSegment.y, newColumn] = new BuildingTile(false, false, true, false);
                    }
                }
            }
        }
    }

    private void PlaceBuildingsAroundHorizontalStreet(MapPoint streetSegment)
    {
        // Rows increase northward; only place buildings on the north side.
        for (int rOffset = 1; rOffset <= 3; rOffset++)
        {
            int newRow = streetSegment.y + rOffset;
            if (IsInBounds(streetSegment.x, newRow, Rows, Columns) && Matrix[newRow, streetSegment.x] is EmptyTile)
            {
                if (rOffset == 1)
                {
                    Matrix[newRow, streetSegment.x] = new BuildingTile(false, false, false, true);
                }
                else
                {
                    Matrix[newRow, streetSegment.x] = new BuildingTile(false, false, false, false);
                }
            }
        }
    }
    #endregion

    //      WWW      WWW      AAAAA     TTTTTTTTT   EEEEEEEE   RRRRRRR 
    //      WWW      WWW     AA   AA       TT       EE         RR   RRR
    //      WWW  WW  WWW     AAAAAAA       TT       EEEEEEE    RRRRRR
    //      WWWWW WWWWWW     AA   AA       TT       EE         RRR  RR 
    //      WWWW    WWWW     AA   AA       TT       EEEEEEEE   RR    RR   



    #region

    private char[,] CreateEmptyWaterMatrix()
    {
        char[,] waterMatrix = new char[Rows, Columns];

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                waterMatrix[r, c] = 'X';
            }
        }
        return waterMatrix;
    }
    private char[,] PlacePond(char[,] waterMatrix)
    {
        int[,] pondMatrix = PondShapes.GetRandomPond();
        int startX = UnityEngine.Random.Range(0, Columns - pondMatrix.GetLength(1) + 1);
        int startY = UnityEngine.Random.Range(0, Rows - pondMatrix.GetLength(0) + 1);
        bool isFrozenLocation =
            currentLocation != null &&
            (currentLocation.terrainCountry == Terrain.Snow ||
             currentLocation.terrainCity == Terrain.Snow);

        int width = pondMatrix.GetLength(1);
        int height = pondMatrix.GetLength(0);

        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                bool isPond = pondMatrix[r, c] > 0;
                if (isPond && pondMatrix[r, c] > 1)
                    isPond = UnityEngine.Random.Range(0, 2) > 0;

                int cellC = startX + c;
                int cellR = startY + r;

                if (cellC >= Columns || cellR >= Rows)
                    continue;

                if (isPond && Matrix[cellR, cellC] is EmptyTile)
                {
                    Matrix[cellR, cellC] = isFrozenLocation
                        ? new FrozenPondTile()
                        : new PondTile();
                    waterMatrix[cellR, cellC] = 'P';
                }
            }
        }
        return waterMatrix;
    }

    private char[,] PlaceRiverAndPond(char[,] waterMatrix)
    {
        waterMatrix = PlaceRiver(waterMatrix);
        waterMatrix = PlacePond(waterMatrix);

        return waterMatrix;
    }

    private char[,] PlaceRiverToOcean(char[,] waterMatrix)
    {

        waterMatrix = PlaceOcean(waterMatrix);
        waterMatrix = PlaceRiver(waterMatrix);
        return waterMatrix;
    }

    private char[,] PlaceOceanAndPond(char[,] waterMatrix)
    {
        waterMatrix = PlaceOcean(waterMatrix);
        waterMatrix = PlacePond(waterMatrix);

        return waterMatrix;
    }

    private char[,] PlaceOceanbPondAndRiver(char[,] waterMatrix)
    {
        waterMatrix = PlacePond(waterMatrix);
        waterMatrix = PlaceOcean(waterMatrix);
        waterMatrix = PlaceRiver(waterMatrix);
        return waterMatrix;
    }
    private char[,] PlaceOcean(char[,] waterMatrix)
    {
        if (currentLocation.BorderingSeas.Length < 1) return waterMatrix;
        int col = Columns - 1;
        int row = Rows - 1;

        int beach = 0;

        if (UnityEngine.Random.Range(0, 3) > 0)
        {
            for (int c = 0; c < col + 1; c++)
            {
                Matrix[1, c] = new OceanTile();
                Matrix[0, c] = new OceanTile();
                waterMatrix[1, c] = 'O';
                waterMatrix[0, c] = 'O';
            }
            beach = 2;
        }

        int variation = UnityEngine.Random.Range(0, 7);

        switch (variation)
        {
            case 0: // Left bottom corner
                waterMatrix = DrawOceanCorner(beach, true, waterMatrix);
                break;
            case 1: // Right bottom corner
                waterMatrix = DrawOceanCorner(beach, false, waterMatrix);
                break;
            case 2: // Right and Left bottom Corner
                waterMatrix = DrawOceanCorner(beach, false, waterMatrix);
                waterMatrix = DrawOceanCorner(beach, true, waterMatrix);
                break;
            case 3: // Fjord
                waterMatrix = DrawOceanFjord(beach, waterMatrix);
                break;
            case 4: // Atoll
                waterMatrix = DrawOceanAtoll(beach, waterMatrix);
                break;
            case 5: // Promontory
                waterMatrix = DrawOceanPromontory(beach, waterMatrix);
                break;
            case 6: // Bay
                waterMatrix = DrawOceanBay(beach, waterMatrix);
                break;
        }
        return waterMatrix;
    }

    private void PlanBorderCrossings()
    {
        borderCrossingCells = new List<Vector2Int>();

        int landNeighbours = currentLocation?.Neigbohrs?.Length ?? 0;
        bool hasBeachBorder = currentLocation?.BorderingSeas != null &&
                              currentLocation.BorderingSeas.Length > 0;
        if (landNeighbours == 0 && !hasBeachBorder) return;

        // Keep two street connections for coastal cities and add a second
        // crossing for landlocked countries, reusing the first neighbour when
        // the exits are assigned by ExitPlanner.
        int crossingCount = landNeighbours;
        if (hasBeachBorder && landNeighbours == 0)
            crossingCount = 2;
        else if (!hasBeachBorder && landNeighbours > 0)
            crossingCount = Mathf.Max(2, landNeighbours + 1);
        else if (hasBeachBorder)
            crossingCount = Mathf.Max(2, crossingCount);
        crossingCount = Mathf.Max(0, crossingCount);

        var candidates = new List<Vector2Int>();
        for (int r = 0; r < Rows; r++)
        {
            if (IsLandBorder(0, r)) candidates.Add(new Vector2Int(0, r));
            if (IsLandBorder(Columns - 1, r)) candidates.Add(new Vector2Int(Columns - 1, r));
        }
        for (int c = 1; c < Columns - 1; c++)
        {
            if (IsLandBorder(c, 0)) candidates.Add(new Vector2Int(c, 0));
            if (IsLandBorder(c, Rows - 1)) candidates.Add(new Vector2Int(c, Rows - 1));
        }
        if (candidates.Count == 0) return;

        const int minSpacing = 6;
        while (borderCrossingCells.Count < crossingCount && borderCrossingCells.Count < candidates.Count)
        {
            int bestCandidateIndex = -1;
            int bestDistance = int.MinValue;

            for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
            {
                Vector2Int candidate = candidates[candidateIndex];
                if (borderCrossingCells.Contains(candidate)) continue;

                int minimumDistance = int.MaxValue;
                foreach (Vector2Int chosen in borderCrossingCells)
                {
                    minimumDistance = Mathf.Min(
                        minimumDistance,
                        Mathf.Abs(chosen.x - candidate.x) + Mathf.Abs(chosen.y - candidate.y));
                }

                // Start near the middle of an edge, then spread crossings apart.
                int distanceScore = borderCrossingCells.Count == 0
                    ? -(Mathf.Abs(candidate.x - Columns / 2) + Mathf.Abs(candidate.y - Rows / 2))
                    : minimumDistance;
                if (borderCrossingCells.Count > 0 && minimumDistance < minSpacing)
                    continue;

                if (distanceScore > bestDistance)
                {
                    bestDistance = distanceScore;
                    bestCandidateIndex = candidateIndex;
                }
            }

            // If spacing prevents the requested count, use the remaining
            // farthest candidate so every available crossing can be planned.
            if (bestCandidateIndex < 0)
            {
                for (int candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
                {
                    Vector2Int candidate = candidates[candidateIndex];
                    if (borderCrossingCells.Contains(candidate)) continue;

                    int minimumDistance = int.MaxValue;
                    foreach (Vector2Int chosen in borderCrossingCells)
                    {
                        minimumDistance = Mathf.Min(
                            minimumDistance,
                            Mathf.Abs(chosen.x - candidate.x) + Mathf.Abs(chosen.y - candidate.y));
                    }

                    if (minimumDistance > bestDistance)
                    {
                        bestDistance = minimumDistance;
                        bestCandidateIndex = candidateIndex;
                    }
                }
            }

            if (bestCandidateIndex < 0) break;
            borderCrossingCells.Add(candidates[bestCandidateIndex]);
        }

        foreach (var c in borderCrossingCells)
            Matrix[c.y, c.x] = new BorderCrossingTile();
    }

    private bool IsLandBorder(int x, int y)
    {
        if (!(Matrix[y, x] is EmptyTile) || Matrix[y, x] is SandTile)
            return false;

        return (x > 0 && Matrix[y, x - 1] is EmptyTile) ||
               (x < Columns - 1 && Matrix[y, x + 1] is EmptyTile) ||
               (y > 0 && Matrix[y - 1, x] is EmptyTile) ||
               (y < Rows - 1 && Matrix[y + 1, x] is EmptyTile);
    }

    private char[,] DrawOceanCorner(int beach, bool isLeft, char[,] waterMatrix)
    {
        int col = Matrix.GetLength(1) - 1;

        int height = UnityEngine.Random.Range(3, 10);
        int width = 1;

        for (int r = beach + height; r > beach - 1; r--)
        {
            int startC = isLeft ? 0 : 1 + col - width;
            int endC = isLeft ? width : 1 + col;

            for (int c = startC; c < endC; c++)
            {
                Matrix[r, c] = new OceanTile();
                waterMatrix[r, c] = 'O';
            }
            width += UnityEngine.Random.Range(0, width);
            if (r < beach + height - 2 && width < 2) width = 2;
        }
        return waterMatrix;
    }

    private char[,] DrawOceanFjord(int beach, char[,] waterMatrix)
    {
        int col = Matrix.GetLength(1) - 1;

        int height = UnityEngine.Random.Range(8, 12);
        int width = UnityEngine.Random.Range(5, 10);
        int startC = UnityEngine.Random.Range(col / 3, (col / 3) + (col / 3));

        for (int r = beach + height; r > beach - 1; r--)
        {
            if (r > Rows - 1) continue;
            for (int c = startC; c < startC + width; c++)
            {
                if (c > Columns - 1) continue;
                Matrix[r, c] = new OceanTile();
                waterMatrix[r, c] = 'O';
            }
            width += UnityEngine.Random.Range(-1, 1);
            startC += UnityEngine.Random.Range(-1, 1);
            if (width < 6) width = 6;
            if (width > 15) width = 15;
        }
        return waterMatrix;
    }

    private char[,] DrawOceanAtoll(int beach, char[,] waterMatrix)
    {
        int col = Matrix.GetLength(1) - 1;

        int center = (col / 2) + UnityEngine.Random.Range(-5, 5);
        int height = UnityEngine.Random.Range(6, 15);
        int width = UnityEngine.Random.Range(col / 4, (col / 4) + (col / 4));
        int left = UnityEngine.Random.Range(2, 5);
        int right = UnityEngine.Random.Range(2, 5);

        for (int c = center - (width / 2) + left; c < center + (width / 2) - right; c++)
        {
            Matrix[beach, c] = new OceanTile();
            waterMatrix[beach, c] = 'O';
        }

        for (int r = beach; r < height; r++)
        {
            for (int c = center - width / 2; c < center + width / 2; c++)
            {
                if (c < 0) c = 0;
                if (c > col) c = col - 1;
                Matrix[r, c] = new OceanTile();
                waterMatrix[r, c] = 'O';
            }
            if (r < height / 2) width += UnityEngine.Random.Range(3, 6);
            if (r > height / 2) width -= UnityEngine.Random.Range(3, 6);
            center += UnityEngine.Random.Range(-1, 1);
        }
        return waterMatrix;
    }

    private char[,] DrawOceanPromontory(int beach, char[,] waterMatrix)
    {
        int col = Matrix.GetLength(1) - 1;

        int center = (col / 2) + UnityEngine.Random.Range(-5, 5);
        int height = UnityEngine.Random.Range(6, 15);
        int width = UnityEngine.Random.Range(col / 3, (col / 3) + (col / 3));

        for (int c = 0; c < col + 1; c++)
        {
            Matrix[beach, c] = new OceanTile();
            waterMatrix[beach, c] = 'O';
        }

        for (int r = beach; r < height; r++)
        {
            for (int c = 0; c < col + 1; c++)
            {
                if (c < center - width / 2 || c > center + width / 2)
                {
                    Matrix[r, c] = new OceanTile();
                    waterMatrix[r, c] = 'O';
                }
            }
            width += UnityEngine.Random.Range(-2, 2);
            center += UnityEngine.Random.Range(-1, 1);
        }
        return waterMatrix;
    }
    private void DrawBeach()
    {
        if (beachRule == BeachRule.Forbidden)
            return;

        for (int c = 0; c < Columns; c++)
        {
            for (int r = Rows - 1; r > 0; r--)
            {
                if (Matrix[r - 1, c] is OceanTile)
                {
                    if (Matrix[r, c] is RiverTile) continue;

                    // Skip beach if there's a river directly below (at the river mouth)
                    if (r + 1 < Rows && Matrix[r + 1, c] is RiverTile)
                        continue;

                    Matrix[r, c] = new SandTile();
                    int beachRows = beachRule == BeachRule.TwoRows
                        ? 2
                        : beachRule == BeachRule.Mixed
                            ? UnityEngine.Random.Range(1, 3)
                            : 1;

                    if (beachRows == 2 &&
                        r + 1 < Rows &&
                        Matrix[r + 1, c] is EmptyTile)
                    {
                        Matrix[r + 1, c] = new SandTile();
                    }

                    break;
                }
            }
        }
    }

    private void DrawWetBeach()
    {
        // Only rewrite tiles that are already sand; never create new sand.
        // Snapshot first so that a cell we've just converted doesn't
        // influence its neighbours' classification.
        var toWet = new List<Vector2Int>();

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                if (!(Matrix[r, c] is SandTile))
                    continue;

                if (HasAdjacentOcean(c, r))
                    toWet.Add(new Vector2Int(c, r));
            }
        }

        foreach (var cell in toWet)
            Matrix[cell.y, cell.x] = new WetBeachTile();   // or SandTile subtype
    }

    private bool HasAdjacentOcean(int x, int y)
    {
        foreach (var (dx, dy, _) in orthogonalDirections)
        {
            int nx = x + dx;
            int ny = y + dy;
            if (!IsInBounds(nx, ny, Rows, Columns)) continue;
            if (Matrix[ny, nx] is OceanTile) return true;
        }
        return false;
    }

    private char[,] DrawOceanBay(int beach, char[,] waterMatrix)
    {
        int col = Matrix.GetLength(1);

        int height = UnityEngine.Random.Range(3, 6);
        int left = UnityEngine.Random.Range(4, col / 4);
        int right = col - UnityEngine.Random.Range(4, col / 4);

        for (int c = 0; c < col; c++)
        {
            Matrix[beach, c] = new OceanTile();
            waterMatrix[beach, c] = 'O';
        }

        for (int r = beach; r < height; r++)
        {
            for (int c = 0; c < col; c++)
            {
                if (c > left && c < right)
                {
                    Matrix[r, c] = new OceanTile();
                    waterMatrix[r, c] = 'O';
                }
            }
            left += UnityEngine.Random.Range(2, 5);
            right -= UnityEngine.Random.Range(2, 5);
        }
        return waterMatrix;
    }



    private char[,] PlaceRiver(char[,] waterMatrix)
    {
        mapHasRiver = true;
        int startX = UnityEngine.Random.Range(Columns / 4, Columns / 4 + 2 * Columns / 4);

        if (waterMatrix == null) waterMatrix = CreateEmptyWaterMatrix();
        if (bridgeSpawnPoints == null) bridgeSpawnPoints = new List<Vector2Int>();

        for (int r = Rows - 1; r >= 0; r--)
        {
            int oldStartX = startX;
            for (int c = 0; c < Columns - 1; c++)
            {
                if (c < startX)
                {
                    waterMatrix[r, c] = 'W';
                }
                if (c > startX)
                {
                    waterMatrix[r, c] = 'E';
                }
                if (c == oldStartX)
                {
                    if (waterMatrix[r, startX] == 'O') return waterMatrix; ;
                    Matrix[r, startX] = new RiverTile();
                    waterMatrix[r, startX] = 'R';
                    int turn = UnityEngine.Random.Range(-1, 2);

                    if (turn != 0)
                    {
                        startX += turn;
                        if (startX > Columns - 1) continue;
                        Matrix[r, startX] = new RiverTile();
                        waterMatrix[r, startX] = 'R';
                    }
                    else
                    {
                        Vector2Int bridgePoint = new Vector2Int(startX, r);
                        bridgeSpawnPoints.Add(bridgePoint);
                        Matrix[r, startX] = new RiverTile();
                        waterMatrix[r, startX] = 'R';
                    }
                }
            }
        }
        return waterMatrix;
    }

    private void PlaceDisconnectedBridge()
    {
        if (bridgeSpawnPoints == null || bridgeSpawnPoints.Count < 2)
            return;

        List<Vector2Int> isolatedCandidates = new List<Vector2Int>();
        List<Vector2Int> riverCandidates = new List<Vector2Int>();

        foreach (Vector2Int bridgePoint in bridgeSpawnPoints)
        {
            if (!IsInBounds(bridgePoint.x, bridgePoint.y, Rows, Columns))
                continue;

            if (!(Matrix[bridgePoint.y, bridgePoint.x] is RiverTile))
                continue;

            riverCandidates.Add(bridgePoint);

            if (!HasAdjacentWalkableTile(bridgePoint.x, bridgePoint.y))
                isolatedCandidates.Add(bridgePoint);
        }

        List<Vector2Int> candidates = isolatedCandidates.Count > 0 ? isolatedCandidates : riverCandidates;
        if (candidates.Count == 0)
            return;

        Vector2Int scenicBridge = candidates[UnityEngine.Random.Range(0, candidates.Count)];
        Matrix[scenicBridge.y, scenicBridge.x] = new BridgeTile();
        bridgeLocations.Add(scenicBridge);
    }

    private void PlaceCulDeSacs()
    {
        // Average density over non-water land cells
        float densitySum = 0f;
        int densityCount = 0;
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
            {
                var el = Matrix[r, c];
                if (el is EmptyTile || el is BuildingTile || el is StreetTile)
                {
                    densitySum += densityMap[r, c];
                    densityCount++;
                }
            }
        float avgDensity = densityCount > 0 ? densitySum / densityCount : 0.5f;

        // 1 to 4 cul-de-sacs, more when density is low
        int targetCount = Mathf.Clamp(
            Mathf.RoundToInt((1f - avgDensity) * 4f),
            1, 4);

        int placed = 0;
        int maxAttempts = targetCount * 20;
        int attempt = 0;

        while (placed < targetCount && attempt < maxAttempts)
        {
            attempt++;
            if (TryPlaceOneCulDeSac(out int length, out Direction direction, out Vector2Int origin))
            {
                placed++;
                CulDeSacs.Add(new MapPoint(origin.x, origin.y, direction));
                Debug.Log($"[city-culdesac] origin=({origin.x},{origin.y}) " +
                          $"length={length} direction={direction}");
            }
        }
    }

    private bool TryPlaceOneCulDeSac(
        out int length,
        out Direction direction,
        out Vector2Int origin)
    {
        length = 0;
        direction = Direction.None;
        origin = Vector2Int.zero;

        int[,] distance = new int[Rows, Columns];
        MapPoint[,] parent = new MapPoint[Rows, Columns];
        Queue<MapPoint> queue = new Queue<MapPoint>();

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                distance[r, c] = -1;
                if (Matrix[r, c] is StreetTile && !culDeSacStreetCells[r, c])
                {
                    distance[r, c] = 0;
                    queue.Enqueue(new MapPoint(c, r));
                }
            }
        }

        if (queue.Count == 0)
            return false;

        int maxLength = Mathf.Clamp(Mathf.Min(Rows, Columns) / 3, 4, 8);
        while (queue.Count > 0)
        {
            MapPoint current = queue.Dequeue();
            if (distance[current.y, current.x] >= maxLength)
                continue;

            foreach (var (dx, dy, _) in orthogonalDirections)
            {
                int nextX = current.x + dx;
                int nextY = current.y + dy;
                if (!IsInBounds(nextX, nextY, Rows, Columns) ||
                    distance[nextY, nextX] >= 0 ||
                    !(Matrix[nextY, nextX] is EmptyTile) ||
                    HasAdjacentCulDeSacStreet(nextX, nextY))
                {
                    continue;
                }

                distance[nextY, nextX] = distance[current.y, current.x] + 1;
                parent[nextY, nextX] = current;
                queue.Enqueue(new MapPoint(nextX, nextY));
            }
        }

        Vector2Int bestEndpoint = Vector2Int.zero;
        int bestDistance = 2;
        float bestDensity = float.MaxValue;
        bool foundEndpoint = false;

        for (int r = 1; r < Rows - 1; r++)
        {
            for (int c = 1; c < Columns - 1; c++)
            {
                int candidateDistance = distance[r, c];
                if (candidateDistance < 3 || !(Matrix[r, c] is EmptyTile))
                    continue;

                float candidateDensity = densityMap[r, c];
                if (!foundEndpoint ||
                    candidateDistance > bestDistance ||
                    (candidateDistance == bestDistance && candidateDensity < bestDensity))
                {
                    bestEndpoint = new Vector2Int(c, r);
                    bestDistance = candidateDistance;
                    bestDensity = candidateDensity;
                    foundEndpoint = true;
                }
            }
        }

        if (!foundEndpoint)
            return false;

        List<Vector2Int> branchCells = new List<Vector2Int>();
        Vector2Int pathCell = bestEndpoint;
        while (distance[pathCell.y, pathCell.x] > 0)
        {
            branchCells.Add(pathCell);
            MapPoint previous = parent[pathCell.y, pathCell.x];
            pathCell = new Vector2Int(previous.x, previous.y);
        }

        if (branchCells.Count < 3)
            return false;

        Vector2Int firstBranchCell = branchCells[branchCells.Count - 1];
        direction = GetDirectionBetween(pathCell, firstBranchCell);
        origin = bestEndpoint;
        length = branchCells.Count;

        foreach (Vector2Int branchCell in branchCells)
        {
            Matrix[branchCell.y, branchCell.x] = new StreetTile();
            culDeSacStreetCells[branchCell.y, branchCell.x] = true;
        }

        return true;
    }

    private bool HasAdjacentCulDeSacStreet(int x, int y)
    {
        foreach (var (dx, dy, _) in orthogonalDirections)
        {
            int neighbourX = x + dx;
            int neighbourY = y + dy;
            if (IsInBounds(neighbourX, neighbourY, Rows, Columns) &&
                culDeSacStreetCells[neighbourY, neighbourX])
            {
                return true;
            }
        }

        return false;
    }

    private Direction GetDirectionBetween(Vector2Int from, Vector2Int to)
    {
        if (to.x > from.x) return Direction.East;
        if (to.x < from.x) return Direction.West;
        if (to.y > from.y) return Direction.North;
        if (to.y < from.y) return Direction.South;
        return Direction.None;
    }

    private bool HasAdjacentWalkableTile(int x, int y)
    {
        foreach (var (dx, dy, _) in orthogonalDirections)
        {
            int neighbourX = x + dx;
            int neighbourY = y + dy;

            if (!IsInBounds(neighbourX, neighbourY, Rows, Columns))
                continue;

            if (Matrix[neighbourY, neighbourX].IsWalkable)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Finds 2x2 blocks where every cell is street-like and records their
    /// shared corner as a safety-island spawn point.
    /// </summary>
    private void CollectSafetyIslands()
    {
        safetyIslands = new List<Vector2Int>();

        for (int r = 1; r < Rows - 1; r++)
        {
            for (int c = 1; c < Columns - 1; c++)
            {
                if (IsAllStreet2x2(c, r))
                    safetyIslands.Add(new Vector2Int(c, r));
            }
        }
    }

    private bool IsAllStreet2x2(int x, int y)
    {
        return IsStreetLike(x, y)
            && IsStreetLike(x - 1, y)
            && IsStreetLike(x, y - 1)
            && IsStreetLike(x - 1, y - 1);
    }

    private bool IsStreetLike(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Columns || y >= Rows)
            return false;

        return Matrix[y, x] is StreetTile;
    }

    #endregion

    public void FillCellStats()
    {
        if (Stats == null)
        {
            UnityEngine.Debug.LogWarning("[city-stats] FillCellStats called with null Stats.");
            return;
        }

        int emptyLand = 0, building = 0, street = 0, water = 0, sand = 0;
        int special = 0, border = 0, other = 0;

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                MapElement el = Matrix[r, c];

                if (el is BorderCrossingTile) border++;
                else if (el is AirportTile || el is HabourTile || el is BorderControlTile) special++;
                else if (el is BridgeTile) street++;                              // BridgeTile : StreetTile
                else if (el is StreetTile) street++;
                else if (el is OccupiedBuildingTile) building++;                  // covers exit building cells
                else if (el is StreetBuildingTile) building++;
                else if (el is BuildingTile) building++;
                else if (el is OceanTile || el is RiverTile || el is PondTile) water++;  // FrozenPondTile : PondTile
                else if (el is SandTile) sand++;                                   // WetBeachTile : SandTile
                else if (el is EmptyTile) emptyLand++;
                else other++;
            }
        }

        Stats.CellEmptyLand = emptyLand;
        Stats.CellBuilding = building;
        Stats.CellStreet = street;
        Stats.CellWater = water;
        Stats.CellSand = sand;
        Stats.CellSpecialExit = special;
        Stats.CellBorderCross = border;
        Stats.CellOther = other;
    }
}

public class PriorityQueue<T>
{
    private List<(T item, int priority)> elements = new List<(T, int)>();

    public int Count => elements.Count;

    public void Enqueue(T item, int priority)
    {
        elements.Add((item, priority));
        BubbleUp(elements.Count - 1);
    }

    public T Dequeue()
    {
        if (elements.Count == 0)
            throw new InvalidOperationException("The priority queue is empty");

        var bestItem = elements[0].item;
        elements[0] = elements[elements.Count - 1];
        elements.RemoveAt(elements.Count - 1);

        BubbleDown(0);

        return bestItem;
    }

    private void BubbleUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (elements[index].priority >= elements[parentIndex].priority)
                break;

            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void BubbleDown(int index)
    {
        int lastIndex = elements.Count - 1;

        while (true)
        {
            int leftChildIndex = 2 * index + 1;
            int rightChildIndex = 2 * index + 2;
            int smallestIndex = index;

            if (leftChildIndex <= lastIndex && elements[leftChildIndex].priority < elements[smallestIndex].priority)
            {
                smallestIndex = leftChildIndex;
            }

            if (rightChildIndex <= lastIndex && elements[rightChildIndex].priority < elements[smallestIndex].priority)
            {
                smallestIndex = rightChildIndex;
            }

            if (smallestIndex == index)
                break;

            Swap(index, smallestIndex);
            index = smallestIndex;
        }
    }

    private void Swap(int index1, int index2)
    {
        var temp = elements[index1];
        elements[index1] = elements[index2];
        elements[index2] = temp;
    }

}

public class BorderCrossingTile : MapElement
{
    public bool Walkable = true;

    public BorderCrossingTile()
    {
        IsWalkable = true;
        IsEmpty = false;
        IsBuilding = false;
        IsOccupied = true;
    }
}
