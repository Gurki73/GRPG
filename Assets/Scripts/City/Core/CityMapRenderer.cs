// Assets\Scripts\City\Core\CityMapRenderer.cs

using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Draws a CityMap into the configured tilemap. CityBuilder's serialized
/// references are copied in for compatibility with existing scenes.
/// </summary>
public class CityMapRenderer : MonoBehaviour
{
    public static CityMapRenderer Instance { get; private set; }

    private CityMap myCity;
    private readonly System.Collections.Generic.List<GameObject> bridgeObjects =
        new System.Collections.Generic.List<GameObject>();

    public Tilemap tilemap;
    public GameObject player;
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
    public TileBase borderCrossingTile;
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

    public BiomeTileSelector tileSelector;
    public UrbanContext urbanContext;
    private bool missingTestTileWarningLogged;

    public Sprite BridgeAsia;
    public Sprite BridgeEurope;
    public Sprite BridgeNorthAmerica;
    public Sprite BridgeSouthAmerica;
    public Sprite BridgeAfrica;
    public Sprite BridgeOceania;

    [System.Serializable]
    public struct BridgeSkin
    {
        public Continent continent;
        public Sprite sprite;

        [Tooltip("Visual-only Y nudge for this continent's bridge, in CELLS. " +
                 "Positive = north, negative = south. Use to align the bridge's " +
                 "road band with the street tile's road band. 0 = pivot-centered.")]
        public float roadSurfaceOffsetCells;
        [Tooltip("Horizontal scale multiplier for this continent's bridge. " +
             "1 = native sprite width. >1 widens, <1 narrows. " +
             "Adjust so the bridge's road band matches the street tile's " +
             "road band width across the river.")]
        public float widthScaleX;
    }

    [Header("Bridges (per-continent skin + alignment)")]
    [Tooltip("One entry per continent. Falls back to the legacy BridgeAsia..Oceania " +
             "fields above if a continent is missing here. Offset is in cells so it " +
             "stays correct if the tilemap cell size changes.")]
    public BridgeSkin[] bridgeSkins;

    public Material buildingMaterial;

    private Location CurrentLocation => myCity != null ? myCity.CurrentLocation : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[CityMapRenderer] Duplicate instance '{name}' destroyed.");
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void CopyAssignedSettingsFrom(CityBuilder source)
    {
        if (source == null)
            return;
        if (source.biomeTileProvider != null) biomeTileProvider = source.biomeTileProvider;

        if (source.tilemap != null) tilemap = source.tilemap;
        else if (tilemap != null) source.tilemap = tilemap;
        if (source.player != null) player = source.player;
        if (source.pauseMenu != null) pauseMenu = source.pauseMenu;
        if (source.BackgroundTile_Gras != null) BackgroundTile_Gras = source.BackgroundTile_Gras;
        if (source.BackgroundTile_Leafes != null) BackgroundTile_Leafes = source.BackgroundTile_Leafes;
        if (source.sandTile != null) sandTile = source.sandTile;
        if (source.wetBeachTile != null) wetBeachTile = source.wetBeachTile;
        if (source.airportTile != null) airportTile = source.airportTile;
        if (source.harbourTile != null) harbourTile = source.harbourTile;
        if (source.BrickTile != null) BrickTile = source.BrickTile;
        if (source.oceanTile != null) oceanTile = source.oceanTile;
        if (source.riverTile != null) riverTile = source.riverTile;
        if (source.pondTile != null) pondTile = source.pondTile;
        if (source.SandTile != null) SandTile = source.SandTile;
        if (source.lavaTile != null) lavaTile = source.lavaTile;
        if (source.snowTile1 != null) snowTile1 = source.snowTile1;
        if (source.snowTile2 != null) snowTile2 = source.snowTile2;
        if (source.iceTil != null) iceTil = source.iceTil;
        if (source.buildingTile != null) buildingTile = source.buildingTile;
        if (source.streetTile != null) streetTile = source.streetTile;
        if (source.streetTile_straight_ew != null) streetTile_straight_ew = source.streetTile_straight_ew;
        if (source.streetTile_straight_ns != null) streetTile_straight_ns = source.streetTile_straight_ns;
        if (source.streetTile_bend_wn != null) streetTile_bend_wn = source.streetTile_bend_wn;
        if (source.streetTile_bend_ne != null) streetTile_bend_ne = source.streetTile_bend_ne;
        if (source.streetTile_bend_es != null) streetTile_bend_es = source.streetTile_bend_es;
        if (source.streetTile_bend_sw != null) streetTile_bend_sw = source.streetTile_bend_sw;
        if (source.streetTile_crossing_1 != null) streetTile_crossing_1 = source.streetTile_crossing_1;
        if (source.streetTile_crossing_2 != null) streetTile_crossing_2 = source.streetTile_crossing_2;
        if (source.streetTile_tSection_swn != null) streetTile_tSection_swn = source.streetTile_tSection_swn;
        if (source.streetTile_tSection_wne != null) streetTile_tSection_wne = source.streetTile_tSection_wne;
        if (source.streetTile_tSection_nes != null) streetTile_tSection_nes = source.streetTile_tSection_nes;
        if (source.streetTile_tSection_esw != null) streetTile_tSection_esw = source.streetTile_tSection_esw;
        if (source.tileBuild != null) tileBuild = source.tileBuild;
        if (source.tileOccupied != null) tileOccupied = source.tileOccupied;
        if (source.testTile != null) testTile = source.testTile;
        if (source.tileSelector != null) tileSelector = source.tileSelector;
        if (source.urbanContext != null) urbanContext = source.urbanContext;
        if (source.BridgeAsia != null) BridgeAsia = source.BridgeAsia;
        if (source.BridgeEurope != null) BridgeEurope = source.BridgeEurope;
        if (source.BridgeNorthAmerica != null) BridgeNorthAmerica = source.BridgeNorthAmerica;
        if (source.BridgeSouthAmerica != null) BridgeSouthAmerica = source.BridgeSouthAmerica;
        if (source.BridgeAfrica != null) BridgeAfrica = source.BridgeAfrica;
        if (source.BridgeOceania != null) BridgeOceania = source.BridgeOceania;
        if (source.buildingMaterial != null) buildingMaterial = source.buildingMaterial;
    }

    public void CreateTilemap(CityMap city)
    {
        if (city == null)
        {
            Debug.LogError("CityMapRenderer.CreateTilemap: CityMap is null");
            return;
        }

        if (tilemap == null)
        {
            Debug.LogError("CityMapRenderer.CreateTilemap: Tilemap is not assigned");
            return;
        }

        myCity = city;
        foreach (GameObject bridgeObject in bridgeObjects)
        {
            if (bridgeObject != null)
                Destroy(bridgeObject);
        }
        bridgeObjects.Clear();
        tilemap.ClearAllTiles();
        tilemap.size = new Vector3Int(myCity.Columns, myCity.Rows, 1);

        Vector3 tileGridMin = tilemap.CellToWorld(Vector3Int.zero);
        Vector3 tileGridMax = tilemap.CellToWorld(new Vector3Int(myCity.Columns, myCity.Rows, 0));

        if (player != null)
        {
            Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
            if (playerBody != null)
                playerBody.isKinematic = true;
            else
                Debug.LogWarning("CityMapRenderer.CreateTilemap: Player has no Rigidbody2D");

            player.transform.position = new Vector3(
                (tileGridMax.x + tileGridMin.x) / 2.0f,
                (tileGridMax.y + tileGridMin.y) / 2.0f,
                -9.00f);
        }
        DrawMap();
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }

    public void Render(CityMap city, UrbanContext context)
    {
        if (city == null)
        {
            Debug.LogError("CityMapRenderer.Render: CityMap is null");
            return;
        }

        if (tilemap == null)
        {
            Debug.LogError("CityMapRenderer.Render: Tilemap is not assigned");
            return;
        }

        myCity = city;
        if (context != null)
            urbanContext = context;
        DrawMap();
    }

    /// <summary>
    /// Returns the bridge sprite AND its visual Y offset (in cells) for a continent.
    /// Prefers the bridgeSkins array; falls back to the legacy per-continent
    /// Sprite fields with offset 0 so existing scenes keep working unchanged.
    /// </summary>
    private bool TryGetBridgeSkin(Continent continent,
                              out Sprite sprite,
                              out float offsetCells,
                              out float widthScaleX)
    {
        if (bridgeSkins != null)
        {
            for (int i = 0; i < bridgeSkins.Length; i++)
            {
                if (bridgeSkins[i].continent == continent)
                {
                    sprite = bridgeSkins[i].sprite;
                    offsetCells = bridgeSkins[i].roadSurfaceOffsetCells;
                    widthScaleX = bridgeSkins[i].widthScaleX;

                    if (sprite != null) return true;

                    break;
                }
            }
        }

        sprite = GetLegacyBridgeSprite(continent);
        offsetCells = 0f;
        widthScaleX = 1f;   // legacy path: never stretch/squish
        return sprite != null;
    }

    private Sprite GetLegacyBridgeSprite(Continent continent)
    {
        switch (continent)
        {
            case Continent.Asia: return BridgeAsia;
            case Continent.Europe: return BridgeEurope;
            case Continent.NorthAmerica: return BridgeNorthAmerica;
            case Continent.SouthAmerica: return BridgeSouthAmerica;
            case Continent.Africa: return BridgeAfrica;
            case Continent.Oceania: return BridgeOceania;
            default: return BridgeEurope;
        }
    }

    /// <summary>
    /// Converts a cell-space Y offset into world units using the tilemap's own
    /// vertical cell size, so the nudge survives grid resizes.
    /// </summary>
    private float CellHeightWorld()
    {
        Vector3 a = tilemap.CellToWorld(Vector3Int.zero);
        Vector3 b = tilemap.CellToWorld(Vector3Int.up);
        return Vector3.Distance(a, b);
    }

    private void DrawBridge(int x, int y)
    {
        Continent continent = ResolveContinentForBridge();

        if (!TryGetBridgeSkin(continent,
                              out Sprite bridgeSprite,
                              out float offsetCells,
                              out float widthScaleX))
            return;

        if (bridgeSprite == null)
        {
            Debug.LogWarning(
                $"[CityMapRenderer] No bridge sprite for continent '{continent}' " +
                $"at {CurrentLocation?.name ?? "?"}. " +
                $"Check the Location asset's Conti field and its partOf chain, " +
                $"or assign a sprite in bridgeSkins.");
            return;
        }

        // --- Cosmetic width guard (does NOT affect walkability or occupancy) ---
        const float MinWidthScale = 0.05f;
        const float MaxWidthScale = 20f;
        float safeWidthScaleX = (widthScaleX >= MinWidthScale && widthScaleX <= MaxWidthScale)
            ? widthScaleX
            : 1f;

        if (!Mathf.Approximately(safeWidthScaleX, widthScaleX))
        {
            Debug.LogWarning(
                $"[CityMapRenderer] Bridge '{continent}' widthScaleX={widthScaleX} " +
                $"is outside [{MinWidthScale}, {MaxWidthScale}]; using 1.0. " +
                $"Fix the bridgeSkins entry.");
        }

        // --- Pivot sanity check: localScale expands around the sprite's pivot ---
        // A centered pivot (0.5, 0.5) makes width scaling symmetric across the cell.
        // A non-centered pivot will slide the bridge instead of widening it.
        Vector2 pivotNorm = new Vector2(
            bridgeSprite.pivot.x / bridgeSprite.rect.width,
            bridgeSprite.pivot.y / bridgeSprite.rect.height);
        if (!Mathf.Approximately(pivotNorm.x, 0.5f))
        {
            Debug.LogWarning(
                $"[CityMapRenderer] Bridge sprite '{bridgeSprite.name}' ({continent}) " +
                $"has pivot x={pivotNorm.x:F2} (expected 0.5). Width scaling will " +
                $"shift the bridge instead of centering it. Fix the sprite's pivot " +
                $"in the Sprite Editor / importer.");
        }

        // --- Create and place the bridge object ---
        GameObject bridgeObject = new GameObject($"Bridge_{x}_{y}");
        bridgeObject.transform.SetParent(tilemap.transform);
        bridgeObjects.Add(bridgeObject);

        // Divide by parent X scale so localScale means "world width multiplier"
        // even if the tilemap is later non-uniformly scaled or rotated.
        float parentScaleX = Mathf.Max(Mathf.Abs(tilemap.transform.lossyScale.x), 0.0001f);
        bridgeObject.transform.localScale =
            new Vector3(safeWidthScaleX / parentScaleX, 1f, 1f);

        Vector3 worldPos = tilemap.GetCellCenterWorld(new Vector3Int(x, y, 0));
        float offsetWorldY = offsetCells * CellHeightWorld();

        // The sprite pivot sits on the cell center; the offset slides the whole
        // bridge north/south so its road band lines up with adjacent street tiles.
        bridgeObject.transform.position = new Vector3(
            worldPos.x,
            worldPos.y + offsetWorldY,
            -8.5f);

        SpriteRenderer spriteRenderer = bridgeObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = bridgeSprite;
        spriteRenderer.material = buildingMaterial;
        spriteRenderer.sortingLayerName = "Path_Main";
        spriteRenderer.sortingOrder = 6;
    }

    private void SelectStreetTile(int x, int y)
    {
        bool west = false;
        bool north = false;
        bool east = false;
        bool south = false;

        if (x - 1 >= 0) west = myCity.GetMapElement(y, x - 1).IsWalkable;
        if (x + 1 < myCity.Columns) east = myCity.GetMapElement(y, x + 1).IsWalkable;
        if (y - 1 >= 0) south = myCity.GetMapElement(y - 1, x).IsWalkable;
        if (y + 1 < myCity.Rows) north = myCity.GetMapElement(y + 1, x).IsWalkable;

        if (!west && !east && north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_straight_ns);
        if (west && east && !north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_straight_ew);

        if (!west && east && !north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_es);
        if (!west && east && north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_ne);
        if (west && !east && !north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_sw);
        if (west && !east && north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_wn);

        if (!west && east && north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_nes);
        if (west && !east && north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_swn);
        if (west && east && !north && south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_esw);
        if (west && east && north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_wne);

        if (west && east && north && south)
        {
            tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_crossing_1);
            if (UnityEngine.Random.value > 0.7f) tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_crossing_2);
        }

        if (!west && east && !north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);
        if (!west && !east && north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);
        if (!west && !east && !north && south) tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);
        if (west && !east && !north && !south) tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);

    }


    private void DrawMap()
    {
        if (urbanContext != null && CurrentLocation != null)
        {
            urbanContext.Refresh(CurrentLocation);
        }

        for (int x = 0; x < myCity.Columns; x++)
        {
            for (int y = 0; y < myCity.Rows; y++)
            {
                MapElement element = myCity.GetMapElement(y, x);

                if (element is BorderCrossingTile) { tilemap.SetTile(new Vector3Int(x, y, 0), borderCrossingTile); continue; }
                // Bridges use the river tile underneath and a bridge sprite on top.
                if (element is BridgeTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), riverTile);
                    DrawBridge(x, y);
                    continue;
                }

                // Streets
                if (element is StreetTile)
                {
                    SelectStreetTile(x, y);
                    continue;
                }

                if (element is Street_NS)
                {
                    if (HasAdjacentParallelNS(x, y))
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);
                    }
                    else
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_straight_ns);
                    }

                    continue;
                }

                if (element is Street_WE)
                {
                    if (HasAdjacentParallelEW(x, y))
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), BrickTile);
                    }
                    else
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_straight_ew);
                    }

                    continue;
                }

                if (element is Street_WN)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_wn);
                    continue;
                }

                if (element is Street_NE)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_ne);
                    continue;
                }

                if (element is Street_ES)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_es);
                    continue;
                }

                if (element is Street_SW)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_bend_sw);
                    continue;
                }

                // Street intersections
                if (element is Street_WNE)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_wne);
                    continue;
                }

                if (element is Street_NES)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_nes);
                    continue;
                }

                if (element is Street_ESW)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_esw);
                    continue;
                }

                if (element is Street_SWN)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_tSection_swn);
                    continue;
                }

                if (element is Street_WNES)
                {
                    if (UnityEngine.Random.Range(0.0f, 1.0f) > 0.5f)
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_crossing_1);
                    }
                    else
                    {
                        tilemap.SetTile(new Vector3Int(x, y, 0), streetTile_crossing_2);
                    }

                    continue;
                }

                // Special map features retain their dedicated tiles.
                if (element is OceanTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), oceanTile);
                    continue;
                }

                if (element is RiverTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), riverTile);
                    continue;
                }

                if (element is PondTile)
                {
                    TileBase pondAssignment = element is FrozenPondTile
                        ? iceTil
                        : pondTile;

                    tilemap.SetTile(
                        new Vector3Int(x, y, 0),
                        pondAssignment != null ? pondAssignment : pondTile);
                    continue;
                }

                if (element is AirportTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), airportTile);
                    continue;
                }

                if (element is HabourTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), harbourTile);
                    continue;
                }

                if (element is TestTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), testTile);
                    continue;
                }

                if (element is BuildingTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), buildingTile);
                    continue;
                }

                if (element is WetBeachTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), wetBeachTile != null ? wetBeachTile : sandTile);
                    continue;
                }

                if (element is SandTile)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), sandTile);
                    continue;
                }

                // Ordinary ground is selected independently of decoration selection.
                TileBase groundTile = null;

                if (biomeTileProvider != null && urbanContext != null)
                {
                    groundTile = biomeTileProvider.GetGroundTile(x, y, urbanContext);
                }

                if (groundTile != null)
                {
                    tilemap.SetTile(new Vector3Int(x, y, 0), groundTile);
                }
                else
                {
                    DrawBiomeTileFallback(x, y);
                }

                // Keep the existing decoration behavior.
                if (tileSelector != null && urbanContext != null)
                {
                    var decoration = tileSelector.TryPlaceDecoration(x, y, urbanContext);

                    if (decoration != null)
                    {
                        PlaceDecorationOnTile(x, y, decoration);
                    }
                }
            }
        }
    }


    private void PlaceDecorationOnTile(int x, int y, BiomeTileSelector.DecorationData decoration)
    {
        // Could place as a tile overlay or as a GameObject
        if (decoration.tile != null)
        {
            tilemap.SetTile(new Vector3Int(x, y, 1), decoration.tile); // Layer above ground
        }

        // Mark tile as occupied if it blocks buildings
        if (decoration.blocksBuilding && myCity != null)
        {
            myCity.SetMapElement(y, x, new OccupiedBuildingTile(false, false, false, false));
        }
    }

    private void DrawBiomeTileFallback(int x, int y)
    {
        if (testTile == null)
        {
            if (!missingTestTileWarningLogged)
            {
                Debug.LogError(
                    "[CityMapRenderer] Ground tile selection failed and no testTile is assigned; " +
                    "the affected cells will remain empty.");
                missingTestTileWarningLogged = true;
            }

            return;
        }

        tilemap.SetTile(new Vector3Int(x, y, 0), testTile);
    }

    private bool HasAdjacentParallelNS(int x, int y)
    {
        return (x > 0 && myCity.GetMapElement(y, x - 1) is Street_NS) ||
               (x < myCity.Columns - 1 && myCity.GetMapElement(y, x + 1) is Street_NS);
    }

    private bool HasAdjacentParallelEW(int x, int y)
    {
        return (y > 0 && myCity.GetMapElement(y - 1, x) is Street_WE) ||
               (y < myCity.Rows - 1 && myCity.GetMapElement(y + 1, x) is Street_WE);
    }

    private Continent ResolveContinentForBridge()
    {
        Location loc = CurrentLocation;

        // Walk up the partOf chain explicitly looking for a real continent enum.
        // This does NOT depend on GetContinentLocation()'s early-return behavior.
        var visited = new HashSet<Location>();
        Location current = loc;
        while (current != null && visited.Add(current))
        {
            if (current.Conti != Continent.World && current.Conti != Continent.Sea)
                return current.Conti;

            current = current.partOf;
        }

        // Fall back to GetContinentLocation() for any custom chain the loop above
        // didn't cover, then to Europe as last resort (matches old default).
        Location fallback = loc != null ? loc.GetContinentLocation() : null;
        if (fallback != null &&
            fallback.Conti != Continent.World &&
            fallback.Conti != Continent.Sea)
            return fallback.Conti;

        return Continent.Europe;
    }
}

