// Assets\Scripts\City\CityBuilder.cs

using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Unity.VisualScripting;
using System;


public class CityBuilder : MonoBehaviour
{
    private static readonly Vector2Int[] OrthogonalOffsets =
    {
        Vector2Int.right,
        Vector2Int.left,
        Vector2Int.up,
        Vector2Int.down
    };

    private float cellWidth;
    private float cellHeight;
    public Camera myCamera;
    public GameObject Sky;
    public GameObject player;
    private CityMap myCity;
    public Tilemap tilemap;

    private List<GameObject> clonedBuildings = new List<GameObject>();

    public float smallBuildingProbability = 0.6f;
    public float largeBuildingProbability = 0.3f;
    public float veryLargeBuildingProbability = 0.1f;
    public GameObject pauseMenu;

    [Header("Ground Tile Selection")]
    public BiomeTileProvider biomeTileProvider;


    public TileBase BackgroundTile_Gras;
    public TileBase BackgroundTile_Leafes;

    public TileBase sandTile;
    public TileBase wetBeachTile;
    public TileBase airportTile;
    public TileBase harbourTile;

    public TileBase BrickTile;
    public TileBase oceanTile;
    public TileBase riverTile;
    public TileBase pondTile;

    public TileBase SandTile;

    public TileBase lavaTile;
    public TileBase snowTile1;
    public TileBase snowTile2;
    public TileBase iceTil;

    public TileBase buildingTile;
    public TileBase streetTile;
    public TileBase streetTile_straight_ew;
    public TileBase streetTile_straight_ns;
    public TileBase streetTile_bend_wn;
    public TileBase streetTile_bend_ne;
    public TileBase streetTile_bend_es;
    public TileBase streetTile_bend_sw;
    public TileBase streetTile_crossing_1;
    public TileBase streetTile_crossing_2;
    public TileBase streetTile_tSection_swn;
    public TileBase streetTile_tSection_wne;
    public TileBase streetTile_tSection_nes;
    public TileBase streetTile_tSection_esw;

    public TileBase tileBuild;
    public TileBase tileOccupied;

    public TileBase testTile;

    public float scaleFactor = 10f;

    [Header("Biome Tile Selection")]
    public BiomeTileSelector tileSelector;
    public UrbanContext urbanContext;

    [Header("Exit Building Prefabs")]
    public GameObject BorderControlNorthPrefab;
    public GameObject BorderControlSouthPrefab;
    public GameObject BorderControlEastPrefab;
    public GameObject BorderControlWestPrefab;
    public GameObject HarbourPrefab;
    public GameObject[] HarbourPrefabs;
    public GameObject AirportPrefab;
    public GameObject AirportBigPrefab;

    [Header("Bridges")]
    public Sprite BridgeAsia;
    public Sprite BridgeEurope;
    public Sprite BridgeNorthAmerica;
    public Sprite BridgeSouthAmerica;
    public Sprite BridgeAfrica;
    public Sprite BridgeOceania;

    public Material buildingMaterial;

    [Header("Building Rendering")]
    [Tooltip("Material used by spawned midground buildings. Falls back to Building Material for existing scenes.")]
    public Material middleGroundMaterial;

    [Header("Exit Configuration")]
    [SerializeField] public ExitLocationsSO exitLocationsData;
    public bool placeBorderControls = true;
    public bool placeHarbour = true;
    public bool placeAirport = true;

    private List<BuildingData> resourceBuildingCandidates;

    private List<BuildingData> GetBuildingCandidates()
    {
        var result = new List<BuildingData>();
        var seen = new HashSet<BuildingData>();

        void Add(BuildingData building)
        {
            if (building != null &&
                building.buildingType != BuildingType.Filler &&
                building.buildingType != BuildingType.EyeCandy &&
                building.buildingType != BuildingType.Exit &&
                seen.Add(building))
            {
                result.Add(building);
            }
        }

        void AddRange(BuildingData[] buildings)
        {
            if (buildings == null)
                return;

            foreach (BuildingData building in buildings)
                Add(building);
        }

        if (resourceBuildingCandidates == null)
        {
            resourceBuildingCandidates = new List<BuildingData>(
                Resources.LoadAll<BuildingData>("Buildings"));
        }

        foreach (BuildingData building in resourceBuildingCandidates)
            Add(building);

        if (buildingCollection?.data != null)
        {
            BuildingCollection data = buildingCollection.data;
            Add(data.Landmark);
            AddRange(data.Rare);
            AddRange(data.AccommodationFree);
            AddRange(data.AccommodationCheap);
            AddRange(data.AccommodationExpensive);
            AddRange(data.AccommodationLuxury);
            AddRange(data.Restaurant1Star);
            AddRange(data.Restaurant2Star);
            AddRange(data.Restaurant3Star);
            AddRange(data.Shops);
            AddRange(data.Services);
            AddRange(data.Entertainment);
            AddRange(data.Homes);
            AddRange(data.Apartments);
            AddRange(data.Industrial);
            AddRange(data.Government);
            AddRange(data.Educational);
            AddRange(data.Medical);
            AddRange(data.Parks);
            AddRange(data.Transport);
        }

        return result;
    }

    private List<GameObject> spawnedExits = new List<GameObject>();
    private readonly Dictionary<Vector2Int, BuildingInteractionInfo> buildingTileLookup = new Dictionary<Vector2Int, BuildingInteractionInfo>();
    private readonly List<BuildingInteractionInfo> spawnedBuildings = new List<BuildingInteractionInfo>();

    private BuildingSpawner buildingSpawner;
    private CityMapRenderer cityMapRenderer;
    [Header("City Decoration")]
    public DecorPlanner decorPlanner;
    public DecorSpawner decorSpawner;
    private readonly BuildingPlacer buildingPlacer = new BuildingPlacer();
    private readonly ExitPlanner exitPlanner = new ExitPlanner();
    private readonly ThemeProvider themeProvider = new ThemeProvider();
    private readonly LocationResolver locationResolver = new LocationResolver();
    private RosterBuilder rosterBuilder;
    private readonly Dictionary<string, BuildingData> specialStructureTemplates = new Dictionary<string, BuildingData>();

    private Location CurrentLocation => myCity != null ? myCity.CurrentLocation : null;

    private void Awake()
    {
        rosterBuilder = new RosterBuilder(
            themeProvider,
            locationResolver
        );

        EnsureWorkerComponents();
    }

    private void RegisterBridgeInteraction(Vector2Int center)
    {
        RegisterSpecialStructureInteraction(
            "Bridge", "Bridge", "Bridge (Emergency Shelter)", center.x, center.y);

        if (!buildingTileLookup.TryGetValue(center, out BuildingInteractionInfo info) || info == null)
            return;

        AddBridgeFlank(center + Vector2Int.left, info);
        AddBridgeFlank(center + Vector2Int.right, info);
    }

    private void AddBridgeFlank(Vector2Int cell, BuildingInteractionInfo info)
    {
        if (myCity == null) return;
        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows) return;
        if (!(myCity.GetMapElement(cell.y, cell.x) is StreetTile)) return; // only walkable flanks
        if (buildingTileLookup.ContainsKey(cell)) return;                  // never clobber
        buildingTileLookup[cell] = info;
    }

    public MapElement GetMapElementAtWorldPosition(Vector3 worldPosition)
    {
        if (tilemap == null || myCity == null)
            return null;

        Vector3Int cell = tilemap.WorldToCell(worldPosition);
        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return null;

        return myCity.GetMapElement(cell.y, cell.x);
    }

    public bool IsOceanAdjacentToLand(int x, int y)
    {
        if (myCity == null || x < 0 || y < 0 || x >= myCity.Columns || y >= myCity.Rows)
            return false;

        if (!(myCity.GetMapElement(y, x) is OceanTile))
            return false;

        foreach (Vector2Int offset in OrthogonalOffsets)
        {
            int adjacentX = x + offset.x;
            int adjacentY = y + offset.y;
            if (adjacentX < 0 || adjacentY < 0 ||
                adjacentX >= myCity.Columns || adjacentY >= myCity.Rows)
                continue;

            if (!(myCity.GetMapElement(adjacentY, adjacentX) is OceanTile))
                return true;
        }

        return false;
    }

    private void EnsureWorkerComponents()
    {
        if (buildingSpawner == null)
        {
            buildingSpawner = GetComponent<BuildingSpawner>();
            if (buildingSpawner == null)
                buildingSpawner = BuildingSpawner.Instance;
            if (buildingSpawner == null)
                buildingSpawner = gameObject.AddComponent<BuildingSpawner>();
        }

        if (buildingParent == null)
            buildingParent = buildingSpawner.BuildingParent;

        if (cityMapRenderer == null)
        {
            cityMapRenderer = CityMapRenderer.Instance;
            if (cityMapRenderer == null)
                cityMapRenderer = GetComponent<CityMapRenderer>();
            if (cityMapRenderer == null)
                cityMapRenderer = FindObjectOfType<CityMapRenderer>();
            if (cityMapRenderer == null)
                cityMapRenderer = gameObject.AddComponent<CityMapRenderer>();
        }

        cityMapRenderer.CopyAssignedSettingsFrom(this);
        if (tilemap == null) tilemap = cityMapRenderer.tilemap;
        if (player == null) player = cityMapRenderer.player;
        if (pauseMenu == null) pauseMenu = cityMapRenderer.pauseMenu;

        if (decorPlanner == null)
        {
            decorPlanner = GetComponent<DecorPlanner>();
            if (decorPlanner == null)
                decorPlanner = gameObject.AddComponent<DecorPlanner>();
        }

        if (decorSpawner == null)
        {
            decorSpawner = GetComponent<DecorSpawner>();
            if (decorSpawner == null)
                decorSpawner = gameObject.AddComponent<DecorSpawner>();
        }
    }

    public GameObject DefaultBuilding_1x1_80x80;
    public GameObject DefaultBuilding_1x1_128x128;
    public GameObject DefaultBuilding_1x2_128x192;
    public GameObject DefaultBuilding_1x3_128x256;
    public GameObject DefaultBuilding_2x2_192x128;
    public GameObject DefaultBuilding_2x2_128x128;
    public GameObject DefaultBuilding_2x4_246x320;
    public GameObject DefaultBuilding_3x2_256x128;
    public GameObject DefaultBuilding_3x3_256x256;
    public GameObject DefaultBuilding_3x4_256x256;
    public GameObject DefaultBuilding_4x3_320x256;
    public GameObject DefaultBuilding_4x4_320x320;
    public GameObject DefaultBuilding_4x5_320x428;
    public GameObject DefaultBuilding_8x3_256x128;



    public GameObject buildingParent;
    private GameObject[] DefaultBuildings;

    [SerializeField] public BuildingCollectionSO buildingCollection;

    [Header("Building Placement Debug")]
    public bool showBuildingPlacementTestSprite = true;
    public bool spawnGeneratedBuildings = true;
    [Min(0)] public int placementTestRow = 0;
    [Min(0)] public int placementTestColumn = 0;
    [Min(1)] public int placementTestWidthInTiles = 1;
    [Min(1)] public int placementTestHeightInTiles = 1;
    public Color placementTestColor = new Color(1f, 0f, 0f, 0.45f);
    public float placementTestZ = -8.5f;

    private GameObject placementTestSpriteObject;
    private Sprite placementTestSprite;

    public void DrawCity(CityMap city, bool forceRegenerate = true)
    {
        if (city == null)
        {
            Debug.LogError("CityBuilder.DrawCity: CityMap is null");
            return;
        }

        myCity = city;
        EnsureWorkerComponents();

        if (tilemap == null)
        {
            Debug.LogError("CityBuilder.DrawCity: Tilemap is not assigned");
            return;
        }

        Material spawnMaterial = middleGroundMaterial != null
            ? middleGroundMaterial
            : buildingMaterial;
        buildingSpawner.Init(tilemap, spawnMaterial, buildingParent);

        Transform tilemapParent = tilemap.transform.parent;
        Vector3 parentScale = tilemapParent != null
            ? tilemapParent.localScale
            : Vector3.one;
        cellWidth = parentScale.x;
        cellHeight = parentScale.y;
        buildingTileLookup.Clear();
        spawnedBuildings.Clear();
        InitializeDefaultBuildings();
        CreateTilemap();
        InitializeCamera();
        PlaceBuildings();
        RegisterSpecialStructureTilesForInteraction();
        EmitObjectStats();
    }

    // New method for explicit city regeneration
    public void RegenerateCity(CityMap city)
    {
        Debug.Log($"CityBuilder: Regenerating city at {city?.CurrentLocation?.name ?? "unknown location"}");
        DrawCity(city);
    }

    // New method for updating just the city data without full redraw
    public void UpdateCityMap(CityMap city)
    {
        if (city == null)
        {
            Debug.LogError("CityBuilder.UpdateCityMap: CityMap is null");
            return;
        }

        DrawCity(city);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("refresh Building test");
            ReloadTestBuilding();
            TestBuildingSizes();
        }

        UpdateBuildingPlacementTestSprite();
    }
    private void SpawnBuilding(PlacementRequest request)
    {
        if (request.template == null)
            return;

        EnsureWorkerComponents();
        (GameObject go, BuildingInteractionInfo info) result = buildingSpawner.Spawn(
            request,
            CurrentLocation,
            myCity,
            scaleFactor,
            spawnedBuildings.Count);

        if (result.go == null || result.info == null)
            return;

        spawnedBuildings.Add(result.info);
        RegisterBuildingFootprint(
            result.info.OriginTile.x,
            result.info.OriginTile.y,
            result.info.FootprintSize.x,
            result.info.FootprintSize.y,
            result.info);
    }

    private int CalculateBuildingSortingOrder(int row)
    {
        if (myCity == null)
            return 0;

        // Smaller y rows are closer to the camera and must render in front.
        return -Mathf.Max(0, row) * 100;
    }

    private void PlaceTransformOnTileArea(Transform target, int column, int row, int widthInTiles, int heightInTiles, float z)
    {
        Bounds bounds = GetTileAreaWorldBounds(column, row, widthInTiles, heightInTiles);
        Vector3 center = bounds.center;
        center.z = z;
        target.position = center;
    }

    private Bounds GetTileAreaWorldBounds(int column, int row, int widthInTiles, int heightInTiles)
    {
        widthInTiles = Mathf.Max(1, widthInTiles);
        heightInTiles = Mathf.Max(1, heightInTiles);

        if (tilemap == null)
        {
            Vector3 fallbackMin = new Vector3(column * scaleFactor, row * scaleFactor, 0f);
            Vector3 fallbackMax = new Vector3((column + widthInTiles) * scaleFactor, (row + heightInTiles) * scaleFactor, 0f);
            return CreateBoundsFromCorners(fallbackMin, fallbackMax);
        }

        Vector3 min = tilemap.CellToWorld(new Vector3Int(column, row, 0));
        Vector3 max = tilemap.CellToWorld(new Vector3Int(column + widthInTiles, row + heightInTiles, 0));
        return CreateBoundsFromCorners(min, max);
    }

    private Bounds CreateBoundsFromCorners(Vector3 a, Vector3 b)
    {
        Vector3 min = Vector3.Min(a, b);
        Vector3 max = Vector3.Max(a, b);
        Vector3 size = max - min;

        return new Bounds(min + (size * 0.5f), size);
    }

    private void RegisterBuildingFootprint(int column, int row, int widthInTiles, int heightInTiles, BuildingInteractionInfo buildingInfo)
    {
        if (myCity == null || buildingInfo == null)
            return;

        for (int x = column; x < column + widthInTiles; x++)
        {
            for (int y = row; y < row + heightInTiles; y++)
            {
                if (x < 0 || y < 0 || x >= myCity.Columns || y >= myCity.Rows)
                    continue;

                buildingTileLookup[new Vector2Int(x, y)] = buildingInfo;
            }
        }
    }

    private void RegisterSpecialStructureInteraction(
    string templateKey, string id, string spawnedObjectName,
    int x, int y,
    BuildingInteractionData exitInteraction = null)
    {
        BuildingData template = GetSpecialStructureTemplate(templateKey);
        BuildingInteractionInfo info = BuildingInteractionFactory.From(
            template, id, spawnedObjectName, -1,
            new Vector3Int(x, y, 0), Vector2Int.one, CurrentLocation);

        info.exitInteraction = exitInteraction;      // null for Bridge etc.
        buildingTileLookup[new Vector2Int(x, y)] = info;
    }

    private BuildingData GetSpecialStructureTemplate(string templateKey)
    {
        if (specialStructureTemplates.TryGetValue(templateKey, out BuildingData template))
            return template;

        template = Resources.Load<BuildingData>($"Buildings_traffic/{templateKey}");
        if (template == null)
        {
            throw new InvalidOperationException(
                $"Missing required BuildingData template at Resources/Buildings_traffic/{templateKey}.asset");
        }

        specialStructureTemplates.Add(templateKey, template);
        return template;
    }

    public bool CanPlayerOccupyWorldPosition(Vector3 worldPosition)
    {
        if (tilemap == null || myCity == null)
            return true;

        Vector3Int cell = tilemap.WorldToCell(worldPosition);
        return CanPlayerOccupyCell(cell);
    }

    public bool IsStreetWorldPosition(Vector3 worldPosition)
    {
        if (tilemap == null || myCity == null)
            return false;

        Vector3Int cell = tilemap.WorldToCell(worldPosition);
        return IsStreetCell(cell);
    }

    public bool CanPlayerOccupyCell(Vector3Int cell)
    {
        if (myCity == null)
            return true;

        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return false;

        MapElement element = myCity.GetMapElement(cell.y, cell.x);

        if (element is OceanTile || element is RiverTile || element is PondTile)
            return false;

        if (element is OccupiedBuildingTile || element is StreetBuildingTile)
            return false;

        if (element is AirportTile || element is HabourTile || element is BorderControlTile)
            return false;

        if (IsGroundLava(cell)) return false;

        return true;
    }

    private bool IsGroundLava(Vector3Int cell)
    {
        if (urbanContext == null || urbanContext.Biome != Terrain.Vulcano)
            return false;

        TileBase renderedTile = tilemap.GetTile(
            new Vector3Int(cell.x, cell.y, 0));

        return renderedTile == lavaTile;
    }

    public bool IsStreetCell(Vector3Int cell)
    {
        if (myCity == null)
            return false;

        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return false;

        return myCity.GetMapElement(cell.y, cell.x).IsWalkable;
    }

    public BuildingInteractionInfo GetBuildingAtCell(Vector3Int cell)
    {
        if (myCity == null)
            return null;

        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return null;

        Vector2Int tileKey = new Vector2Int(cell.x, cell.y);
        return buildingTileLookup.TryGetValue(tileKey, out BuildingInteractionInfo info) ? info : null;
    }

    private void RegisterSpecialStructureTilesForInteraction()
    {
        if (myCity == null)
            return;

        for (int y = 0; y < myCity.Rows; y++)
        {
            for (int x = 0; x < myCity.Columns; x++)
            {
                MapElement element = myCity.GetMapElement(y, x);
                RegisterTileForInteraction(x, y, element);
            }
        }
        foreach (Vector2Int bridgeCell in myCity.BridgeLocations) RegisterBridgeInteraction(bridgeCell);

    }

    private void RegisterTileForInteraction(int x, int y, MapElement element)
    {
        if (element == null) return;

        Vector2Int tileKey = new Vector2Int(x, y);
        if (buildingTileLookup.ContainsKey(tileKey)) return;

        if (element is BridgeTile)
            RegisterSpecialStructureInteraction("Bridge", "Bridge", "Bridge (Emergency Shelter)", x, y);
    }

    public BuildingInteractionInfo GetBuildingNearCell(Vector3Int cell, int radius = 1)
    {
        if (myCity == null)
            return null;

        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return null;

        BuildingInteractionInfo currentCellBuilding = GetBuildingAtCell(cell);
        if (currentCellBuilding != null)
            return currentCellBuilding;

        for (int dy = -radius; dy <= radius; dy++)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                if (dx == 0 && dy == 0)
                    continue;

                int sampleX = cell.x + dx;
                int sampleY = cell.y + dy;
                if (sampleX < 0 || sampleY < 0 || sampleX >= myCity.Columns || sampleY >= myCity.Rows)
                    continue;

                BuildingInteractionInfo nearbyBuilding = GetBuildingAtCell(new Vector3Int(sampleX, sampleY, 0));
                if (nearbyBuilding != null)
                    return nearbyBuilding;
            }
        }

        return null;
    }

    private void UpdateBuildingPlacementTestSprite()
    {
        if (!showBuildingPlacementTestSprite || tilemap == null || myCity == null)
        {
            DestroyPlacementTestSprite();
            return;
        }

        if (myCity.Columns <= 0 || myCity.Rows <= 0)
            return;

        int column = Mathf.Clamp(placementTestColumn, 0, myCity.Columns - 1);
        int row = Mathf.Clamp(placementTestRow, 0, myCity.Rows - 1);
        int width = Mathf.Clamp(placementTestWidthInTiles, 1, myCity.Columns - column);
        int height = Mathf.Clamp(placementTestHeightInTiles, 1, myCity.Rows - row);

        if (placementTestSpriteObject == null)
        {
            placementTestSpriteObject = new GameObject("Building Placement Test Sprite");
            Transform parent = buildingParent != null ? buildingParent.transform : transform;
            placementTestSpriteObject.transform.SetParent(parent, false);

            SpriteRenderer renderer = placementTestSpriteObject.AddComponent<SpriteRenderer>();
            renderer.sprite = GetPlacementTestSprite();
        }

        Bounds bounds = GetTileAreaWorldBounds(column, row, width, height);
        Vector3 center = bounds.center;
        center.z = placementTestZ;
        placementTestSpriteObject.transform.position = center;
        SetSpriteWorldSize(placementTestSpriteObject.transform, new Vector2(bounds.size.x, bounds.size.y));

        SpriteRenderer spriteRenderer = placementTestSpriteObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = placementTestColor;
            spriteRenderer.sortingOrder = CalculateBuildingSortingOrder(row) + 1;
        }
    }

    private void DestroyPlacementTestSprite()
    {
        if (placementTestSpriteObject == null)
            return;

        Destroy(placementTestSpriteObject);
        placementTestSpriteObject = null;
    }

    private Sprite GetPlacementTestSprite()
    {
        if (placementTestSprite != null)
            return placementTestSprite;

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.name = "BuildingPlacementTestSpriteTexture";
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();

        placementTestSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        placementTestSprite.name = "BuildingPlacementTestSprite";
        return placementTestSprite;
    }

    private void SetSpriteWorldSize(Transform target, Vector2 worldSize)
    {
        Transform parent = target.parent;
        float parentScaleX = parent != null ? Mathf.Abs(parent.lossyScale.x) : 1f;
        float parentScaleY = parent != null ? Mathf.Abs(parent.lossyScale.y) : 1f;

        if (Mathf.Approximately(parentScaleX, 0f)) parentScaleX = 1f;
        if (Mathf.Approximately(parentScaleY, 0f)) parentScaleY = 1f;

        target.localScale = new Vector3(worldSize.x / parentScaleX, worldSize.y / parentScaleY, 1f);
    }

    private BuildingData GetBuildingForLocation(int x, int y)
    {
        float density = myCity.DensityMap[y, x];
        float rand = UnityEngine.Random.value;

        // 🏙️ City center
        if (density > 0.75f)
        {
            if (rand < 0.1f && buildingCollection.data.Landmark != null)
                return buildingCollection.data.Landmark;

            if (rand < 0.4f)
                return GetRandom(buildingCollection.data.Restaurant3Star);

            if (rand < 0.7f)
                return GetRandom(buildingCollection.data.Shops);

            return GetRandom(buildingCollection.data.AccommodationLuxury);
        }

        // 🏘️ Mid density
        if (density > 0.4f)
        {
            if (rand < 0.3f)
                return GetRandom(buildingCollection.data.Restaurant1Star);

            if (rand < 0.6f)
                return GetRandom(buildingCollection.data.Shops);

            return GetRandom(buildingCollection.data.AccommodationCheap);
        }

        // 🌳 Low density (suburbs / outskirts)
        if (density > 0.15f)
        {
            if (rand < 0.6f)
                return GetRandom(buildingCollection.data.Homes);

            return GetRandom(buildingCollection.data.Fillers);
        }

        // 🌲 Very low density (nature)
        return GetRandom(buildingCollection.data.Fillers);
    }

    private BuildingData GetRandom(BuildingData[] array)
    {
        if (array == null || array.Length == 0)
            return null;

        return array[UnityEngine.Random.Range(0, array.Length)];
    }

    private void AddAllOnce(List<BuildingData> list, BuildingData[] array)
    {
        if (array != null)
        {
            list.AddRange(array);
        }
    }

    private void AddUpTo(List<BuildingData> list, BuildingData[] array, int max)
    {
        if (array != null)
        {
            foreach (var item in array)
            {
                for (int i = 0; i < max; i++)
                {
                    list.Add(item);
                }
            }
        }
    }

    private List<BuildingData> GenerateBuildingsToPlace()
    {
        List<BuildingData> toPlace = new List<BuildingData>();

        // Landmark: max 1
        if (buildingCollection.data.Landmark != null)
        {
            toPlace.Add(buildingCollection.data.Landmark);
        }

        // Specialists: exactly one of each
        AddAllOnce(toPlace, buildingCollection.data.Shops);
        AddAllOnce(toPlace, buildingCollection.data.AccommodationFree);
        AddAllOnce(toPlace, buildingCollection.data.AccommodationCheap);
        AddAllOnce(toPlace, buildingCollection.data.AccommodationExpensive);
        AddAllOnce(toPlace, buildingCollection.data.AccommodationLuxury);
        AddAllOnce(toPlace, buildingCollection.data.Restaurant1Star);
        AddAllOnce(toPlace, buildingCollection.data.Restaurant2Star);
        AddAllOnce(toPlace, buildingCollection.data.Restaurant3Star);

        // Homes: up to 3 of each
        AddUpTo(toPlace, buildingCollection.data.Homes, 3);

        // Fillers: up to 3 of each
        AddUpTo(toPlace, buildingCollection.data.Fillers, 3);

        // Rare: since not specified, add each once to reduce overpopulation
        AddAllOnce(toPlace, buildingCollection.data.Rare);

        return toPlace;
    }


    private void ReloadTestBuilding()
    {
        if (buildingCollection != null && buildingCollection.data != null)
        {
            Debug.Log($"Reloaded building collection with {buildingCollection.data.Rare?.Length ?? 0} rare buildings");
        }
    }
    private void InitializeDefaultBuildings()
    {
        DefaultBuildings = new GameObject[]
        {
        DefaultBuilding_1x1_80x80,
        DefaultBuilding_1x1_128x128,
        DefaultBuilding_1x2_128x192,
        DefaultBuilding_1x3_128x256,
        DefaultBuilding_2x2_128x128,
        DefaultBuilding_2x2_192x128,
        DefaultBuilding_2x4_246x320,
        DefaultBuilding_3x2_256x128,
        DefaultBuilding_3x3_256x256,
        DefaultBuilding_3x4_256x256,
        DefaultBuilding_4x3_320x256,
        DefaultBuilding_4x4_320x320,
        DefaultBuilding_4x5_320x428,
        DefaultBuilding_8x3_256x128
        };
    }

    private void TestBuildingSizes()
    {
        // Test method - update if needed for your new BuildingCollectionSO workflow
        Debug.Log("TestBuildingSizes called - use BuildingCollectionSO instead");
    }
    private void InitializeCamera()
    {
        if (myCamera == null)
        {
            Debug.LogError("CityBuilder.InitializeCamera: Camera is not assigned");
            return;
        }

        if (Sky != null)
            Sky.SetActive(false);

        Vector3 tileGridMinWorld = tilemap.CellToWorld(Vector3Int.zero);
        Vector3 tileGridMaxWorld = tilemap.CellToWorld(new Vector3Int(myCity.Columns, myCity.Rows, 0));
        Vector2 cityGridMin = Vector2.Min(tileGridMinWorld, tileGridMaxWorld);
        Vector2 cityGridMax = Vector2.Max(tileGridMinWorld, tileGridMaxWorld);

        CameraHandler cameraHandler = myCamera.GetComponent<CameraHandler>();
        if (cameraHandler != null)
        {
            if (player != null)
            {
                cameraHandler.PlayerPosition = player.transform;
            }

            cameraHandler.SetCameraMode(CameraHandler.CameraModeType.City);
            cameraHandler.SetPlayerFollowing(player != null);
        }
        else
        {
            Debug.LogError("CityBuilder.InitializeCamera: Camera does not have CameraHandler component");
            return;
        }

        Camera cameraComponent = myCamera.GetComponent<Camera>();
        if (cameraComponent != null)
        {
            float mapWidth = cityGridMax.x - cityGridMin.x;
            float mapHeight = cityGridMax.y - cityGridMin.y;
            float maxZoomInsideMap = Mathf.Min(mapHeight * 0.5f, mapWidth / (2f * cameraComponent.aspect));

            if (maxZoomInsideMap > 0f)
            {
                float desiredZoom = Mathf.Min(cameraHandler.defaultZoom, CityConstants.CameraMaxZoom);
                cameraComponent.orthographicSize = Mathf.Min(desiredZoom, maxZoomInsideMap);
            }
        }

        cameraHandler.UpdateBoundariesForMap(cityGridMin, cityGridMax);
    }

    private void SpawnExit(ExitLocationData exitLocation)
    {
        if (exitLocation == null || !exitLocation.isActive) return;

        GameObject prefab = GetExitPrefab(exitLocation.exitType, exitLocation.direction, exitLocation.airportReach);
        if (prefab == null)
        {
            Debug.LogWarning($"No prefab for {exitLocation.exitType} at {exitLocation.direction}");
            return;
        }

        Vector2Int footprint = new Vector2Int(
            Mathf.Max(1, exitLocation.footprint.x),
            Mathf.Max(1, exitLocation.footprint.y));

        if (exitLocation.gridPosition.x < 0 || exitLocation.gridPosition.y < 0 ||
            exitLocation.gridPosition.x + footprint.x > myCity.Columns ||
            exitLocation.gridPosition.y + footprint.y > myCity.Rows)
        {
            Debug.LogWarning($"Exit {exitLocation.gridPosition} outside city bounds");
            return;
        }

        // Guard against water under the footprint
        for (int x = exitLocation.gridPosition.x; x < exitLocation.gridPosition.x + footprint.x; x++)
            for (int y = exitLocation.gridPosition.y; y < exitLocation.gridPosition.y + footprint.y; y++)
            {
                MapElement el = myCity.GetMapElement(y, x);
                if (el is OceanTile || el is RiverTile || el is PondTile)
                {
                    Debug.LogWarning($"Cannot place {exitLocation.exitType} on water at {exitLocation.gridPosition}");
                    return;
                }
            }

        GameObject exitGo = Instantiate(prefab, buildingParent.transform);
        exitGo.name = $"{exitLocation.exitType}_{exitLocation.direction}";
        exitGo.SetActive(true);
        PlaceTransformOnTileArea(exitGo.transform, exitLocation.gridPosition.x, exitLocation.gridPosition.y, footprint.x, footprint.y, -8f);

        Material exitMat = middleGroundMaterial != null ? middleGroundMaterial : buildingMaterial;
        int sortingOrder = CalculateBuildingSortingOrder(exitLocation.gridPosition.y);

        foreach (SpriteRenderer sr in exitGo.GetComponentsInChildren<SpriteRenderer>())
        {
            if (exitMat != null) sr.sharedMaterial = exitMat;
            sr.sortingOrder = sortingOrder;
        }

        ExitComponent exitComp = exitGo.GetComponent<ExitComponent>();
        if (exitComp == null) exitComp = exitGo.AddComponent<ExitComponent>();
        exitComp.Initialize(exitLocation, CurrentLocation);

        if (TryGetExitStreetSeedCell(exitLocation, footprint, out Vector2Int streetSeedCell))
        {
            exitLocation.streetSeedCell = streetSeedCell;
            BuildingInteractionData data = GetInteractionDataForExit(exitLocation);
            RegisterSpecialStructureInteraction(
                exitLocation.exitType.ToString(),
                exitLocation.exitType.ToString(),
                exitLocation.targetCityName,
                streetSeedCell.x,
                streetSeedCell.y,
                exitInteraction: data);
        }
        else
        {
            Debug.LogWarning(
                $"No adjacent street cell found for {exitLocation.exitType} at {exitLocation.gridPosition}; " +
                "its interaction trigger was not registered.");
        }

        // Mutate map elements
        for (int x = exitLocation.gridPosition.x; x < exitLocation.gridPosition.x + footprint.x; x++)
            for (int y = exitLocation.gridPosition.y; y < exitLocation.gridPosition.y + footprint.y; y++)
            {
                if (exitLocation.exitType == ExitType.BorderControl)
                {
                    myCity.SetMapElement(y, x, new BorderControlTile());
                    continue;
                }
                if (!(myCity.GetMapElement(y, x) is EmptyTile)) continue;
                if (exitLocation.exitType == ExitType.Airport) myCity.SetMapElement(y, x, new AirportTile());
                else if (exitLocation.exitType == ExitType.Harbour) myCity.SetMapElement(y, x, new HabourTile());
                else myCity.SetMapElement(y, x, new BuildingTile(false, false, false, false));
            }

        var harbourView = exitGo.GetComponentInChildren<HarbourView>();
        if (harbourView != null && HarbourScheduler.Instance != null)
            HarbourScheduler.Instance.Register(harbourView);

        var airportView = exitGo.GetComponentInChildren<AirportView>();
        if (airportView != null && AirportScheduler.Instance != null)
            AirportScheduler.Instance.Register(airportView);

        spawnedExits.Add(exitGo);
    }

    private bool TryGetExitStreetSeedCell(
        ExitLocationData exitLocation,
        Vector2Int footprint,
        out Vector2Int streetSeedCell)
    {
        streetSeedCell = new Vector2Int(-1, -1);
        ExitDirection preferredSide = GetOppositeDirection(exitLocation.direction);
        ExitDirection[] sides =
        {
            preferredSide,
            ExitDirection.North,
            ExitDirection.East,
            ExitDirection.South,
            ExitDirection.West
        };

        for (int i = 0; i < sides.Length; i++)
        {
            ExitDirection side = sides[i];
            bool alreadyChecked = false;
            for (int previous = 0; previous < i; previous++)
            {
                if (sides[previous] == side)
                {
                    alreadyChecked = true;
                    break;
                }
            }

            if (!alreadyChecked &&
                TryFindStreetCellAlongSide(exitLocation.gridPosition, footprint, side, out streetSeedCell))
                return true;
        }

        return false;
    }

    private ExitDirection GetOppositeDirection(ExitDirection direction)
    {
        switch (direction)
        {
            case ExitDirection.North: return ExitDirection.South;
            case ExitDirection.East: return ExitDirection.West;
            case ExitDirection.South: return ExitDirection.North;
            default: return ExitDirection.East;
        }
    }

    private bool TryFindStreetCellAlongSide(
        Vector2Int origin,
        Vector2Int footprint,
        ExitDirection side,
        out Vector2Int streetCell)
    {
        int startX = origin.x;
        int startY = origin.y;
        int endX = origin.x + footprint.x;
        int endY = origin.y + footprint.y;

        switch (side)
        {
            case ExitDirection.North:
                for (int x = startX; x < endX; x++)
                    if (IsWalkableStreetCell(x, endY, out streetCell)) return true;
                break;
            case ExitDirection.East:
                for (int y = startY; y < endY; y++)
                    if (IsWalkableStreetCell(endX, y, out streetCell)) return true;
                break;
            case ExitDirection.South:
                for (int x = startX; x < endX; x++)
                    if (IsWalkableStreetCell(x, startY - 1, out streetCell)) return true;
                break;
            case ExitDirection.West:
                for (int y = startY; y < endY; y++)
                    if (IsWalkableStreetCell(startX - 1, y, out streetCell)) return true;
                break;
        }

        streetCell = new Vector2Int(-1, -1);
        return false;
    }

    private bool IsWalkableStreetCell(int x, int y, out Vector2Int streetCell)
    {
        streetCell = new Vector2Int(-1, -1);
        if (x < 0 || y < 0 || x >= myCity.Columns || y >= myCity.Rows)
            return false;

        MapElement element = myCity.GetMapElement(y, x);
        if (element == null || !element.IsWalkable)
            return false;

        streetCell = new Vector2Int(x, y);
        return true;
    }

    private BuildingInteractionData GetInteractionDataForExit(ExitLocationData exit)
    {
        switch (exit.exitType)
        {
            case ExitType.BorderControl:
                return BorderInteractionLookup.Get(exit.neighbour);
            case ExitType.Harbour:
                return HarbourInteractionLookup.Get(CurrentLocation);
            case ExitType.Airport:
                return AirportInteractionLookup.Get(CurrentLocation);
        }
        return null;
    }

    private GameObject GetExitPrefab(ExitType type, ExitDirection dir, AirportReach reach)
    {
        switch (type)
        {
            case ExitType.BorderControl:
                switch (dir)
                {
                    case ExitDirection.North: return GetFirstAssignedPrefab(BorderControlNorthPrefab, buildingCollection?.data?.BorderControlNorthPrefab);
                    case ExitDirection.South: return GetFirstAssignedPrefab(BorderControlSouthPrefab, buildingCollection?.data?.BorderControlSouthPrefab);
                    case ExitDirection.East: return GetFirstAssignedPrefab(BorderControlEastPrefab, buildingCollection?.data?.BorderControlEastPrefab);
                    case ExitDirection.West: return GetFirstAssignedPrefab(BorderControlWestPrefab, buildingCollection?.data?.BorderControlWestPrefab);
                }
                break;
            case ExitType.Harbour:
                return GetRandomAssignedPrefab(HarbourPrefabs)
                    ?? HarbourPrefab
                    ?? GetRandomAssignedPrefab(buildingCollection?.data?.HarbourPrefabs);
            case ExitType.Airport:
                if (reach == AirportReach.Intercontinental && AirportBigPrefab != null)
                    return AirportBigPrefab;
                return GetFirstAssignedPrefab(AirportPrefab, buildingCollection?.data?.AirportPrefab);
        }
        return null;
    }

    private GameObject GetFirstAssignedPrefab(GameObject primary, GameObject fallback)
    {
        return primary != null ? primary : fallback;
    }

    private GameObject GetRandomAssignedPrefab(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0)
            return null;

        List<GameObject> assignedPrefabs = new List<GameObject>();
        foreach (GameObject prefab in prefabs)
        {
            if (prefab != null)
                assignedPrefabs.Add(prefab);
        }

        if (assignedPrefabs.Count == 0)
            return null;

        return assignedPrefabs[UnityEngine.Random.Range(0, assignedPrefabs.Count)];
    }

    private void PlaceBuildings()
    {
        if (buildingParent == null)
        {
            Debug.LogError("CityBuilder.PlaceBuildings: Building parent is not assigned");
            return;
        }

        buildingSpawner.ResetIdTracking();

        foreach (Transform child in buildingParent.transform)
        {
            GameObject.Destroy(child.gameObject);
        }

        spawnedExits.Clear();
        SpawnAllExits();
        UpdateBuildingPlacementTestSprite();

        if (spawnGeneratedBuildings &&
            myCity != null &&
            CurrentLocation != null)
        {
            List<BuildingData> candidates = GetBuildingCandidates();
            if (candidates.Count == 0)
            {
                Debug.LogError("CityBuilder.PlaceBuildings: No BuildingData assets found in Resources/Buildings or the assigned collection");
            }
            else
            {
                BuildingRoster roster = rosterBuilder.BuildRoster(
                    new Vector2Int(myCity.Columns, myCity.Rows),
                    CurrentLocation,
                    CurrentLocation.terrainCountry,
                    0.5f,
                    0,
                    candidates
                );

                List<BuildingData> buildingsToPlace =
                    new List<BuildingData>();

                foreach (BuildingRosterEntry entry in roster.buildings)
                {
                    if (entry != null && entry.building != null)
                        buildingsToPlace.Add(entry.building);
                }

                Debug.Log(
                    $"Generated roster: {buildingsToPlace.Count} buildings " +
                    $"({roster.buildings.FindAll(x => x.buildingType == BuildingType.Landmark).Count} landmarks)."
                );

                foreach (PlacementRequest request in buildingPlacer.Plan(myCity, buildingsToPlace))
                {
                    SpawnBuilding(request);
                }
            }
        }

        PlaceDecor();
    }

    private void EmitObjectStats()
    {
        if (myCity == null || myCity.Stats == null)
            return;

        var stats = myCity.Stats;
        stats.Rows = myCity.Rows;
        stats.Cols = myCity.Columns;

        int buildingObjects = 0;
        int fillerObjects = 0;
        int builtCells = 0;

        // footprint histogram, area-keyed: { (w,h) : count }
        var footprintHistogram = new Dictionary<Vector2Int, int>();

        foreach (var info in spawnedBuildings)
        {
            if (info == null || info.Data == null)
                continue;

            Vector2Int fp = info.FootprintSize;
            int w = Mathf.Max(1, fp.x);
            int h = Mathf.Max(1, fp.y);

            if (info.Data.buildingType == BuildingType.Filler)
                fillerObjects++;
            else
                buildingObjects++;

            builtCells += w * h;

            Vector2Int key = new Vector2Int(w, h);
            footprintHistogram.TryGetValue(key, out int existing);
            footprintHistogram[key] = existing + 1;
        }

        int exitObjects = 0;
        HashSet<GameObject> exitObjectSet = new HashSet<GameObject>();
        foreach (GameObject spawnedExit in spawnedExits)
        {
            if (spawnedExit == null)
                continue;

            exitObjects++;
            exitObjectSet.Add(spawnedExit);
        }

        HashSet<string> spawnedBuildingNames = new HashSet<string>(StringComparer.Ordinal);
        foreach (BuildingInteractionInfo info in spawnedBuildings)
        {
            if (info != null && !string.IsNullOrEmpty(info.SpawnedObjectName))
                spawnedBuildingNames.Add(info.SpawnedObjectName);
        }

        int decorObjects = 0;
        if (buildingParent != null)
        {
            foreach (Transform child in buildingParent.transform)
            {
                if (child == null || child.gameObject == placementTestSpriteObject)
                    continue;

                if (exitObjectSet.Contains(child.gameObject) ||
                    spawnedBuildingNames.Contains(child.name))
                    continue;

                decorObjects++;
            }
        }

        myCity.FillCellStats();
        stats.BuildingObjects = buildingObjects;
        stats.BuiltCells = builtCells;
        stats.FillerObjects = fillerObjects;
        stats.DecorObjects = decorObjects;
        stats.ExitObjects = exitObjects;

        Debug.Log($"{stats.ToLogLine()} phase=post-build " +
                  $"footprints={FormatFootprintHistogram(footprintHistogram)}");
    }
    private static string FormatFootprintHistogram(Dictionary<Vector2Int, int> histogram)
    {
        if (histogram == null || histogram.Count == 0)
            return "none";

        var keys = new List<Vector2Int>(histogram.Keys);
        keys.Sort((a, b) =>
        {
            int areaA = a.x * a.y, areaB = b.x * b.y;
            if (areaA != areaB) return areaA.CompareTo(areaB);
            if (a.x != b.x) return a.x.CompareTo(b.x);
            return a.y.CompareTo(b.y);
        });

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < keys.Count; i++)
        {
            var k = keys[i];
            if (i > 0) sb.Append(',');
            sb.Append(k.x).Append('x').Append(k.y).Append(':').Append(histogram[k]);
        }
        return sb.ToString();
    }

    private void PlaceDecor()
    {
        if (myCity == null || CurrentLocation == null || decorPlanner == null || decorSpawner == null)
            return;

        List<DecorRequest> requests = decorPlanner.Plan(
            myCity,
            CurrentLocation,
            CurrentLocation.terrainCountry);
        requests.AddRange(decorPlanner.PlanSafetyIslandDecor(
            myCity,
            CurrentLocation,
            CurrentLocation.terrainCountry));

        Material decorMaterial = middleGroundMaterial != null
            ? middleGroundMaterial
            : buildingMaterial;

        decorSpawner.SpawnAll(
            requests,
            tilemap,
            buildingParent,
            decorMaterial,
            myCity.Rows);
    }

    public float GetTileSpeedMultiplier(Vector3 worldPosition)
    {
        if (tilemap == null || myCity == null)
            return 1f;

        Vector3Int cell = tilemap.WorldToCell(worldPosition);

        // Check if position is within bounds
        if (cell.x < 0 || cell.y < 0 || cell.x >= myCity.Columns || cell.y >= myCity.Rows)
            return 1f;

        MapElement element = myCity.GetMapElement(cell.y, cell.x);

        // Check if it's a walkable tile (streets, bridges, etc.)
        if (element.IsWalkable)
        {
            // Bridges should also be fast like streets
            if (element is StreetTile || element is BridgeTile)
            {
                return 3.0f; // 3x faster on streets and bridges
            }
            // Other walkable tiles (like building entrances, etc.)
            return 1.5f;
        }

        // Default speed for grass, dirt, etc.
        return 1.0f;
    }

    // Optional: Method to validate exit locations before city generation
    public bool ValidateExitLocations()
    {
        if (exitLocationsData == null || myCity == null) return true;

        bool allValid = true;
        foreach (var exit in exitLocationsData.exitLocations)
        {
            if (exit.gridPosition.x < 0 || exit.gridPosition.x >= myCity.Columns ||
                exit.gridPosition.y < 0 || exit.gridPosition.y >= myCity.Rows)
            {
                Debug.LogError($"Exit {exit.exitType} at {exit.gridPosition} is outside city bounds");
                allValid = false;
            }
        }
        return allValid;
    }


    private void CreateTilemap()
    {
        EnsureWorkerComponents();
        cityMapRenderer.CreateTilemap(myCity);
    }
    private void SpawnAllExits()
    {
        exitPlanner.placeBorderControls = placeBorderControls;
        exitPlanner.placeHarbour = placeHarbour;
        exitPlanner.placeAirport = placeAirport;
        List<ExitLocationData> allExits = exitPlanner.Plan(myCity, CurrentLocation);

        foreach (var exitLocation in allExits)
        {
            SpawnExit(exitLocation);
        }

        Debug.Log($"Spawned {spawnedExits.Count} exits: " +
                  $"{GetExitCount(ExitType.BorderControl)} border controls, " +
                  $"{GetExitCount(ExitType.Harbour)} harbour, " +
                  $"{GetExitCount(ExitType.Airport)} airport");
    }

    private int GetExitCount(ExitType type)
    {
        int count = 0;
        foreach (var exit in spawnedExits)
        {
            var ec = exit.GetComponent<ExitComponent>();
            if (ec != null && ec.Data != null && ec.Data.exitType == type) count++;
        }
        return count;
    }

}
