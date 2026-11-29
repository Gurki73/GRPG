using UnityEngine;
using UnityEngine.Tilemaps;
using System.Text;

/// <summary>
/// Creates building GameObjects and marks their map footprints as occupied.
/// No prefabs — a bare GameObject + SpriteRenderer + (optional) BoxCollider2D
/// is enough. Exits (airport/harbour/border) still use their own prefabs.
/// </summary>
public class BuildingSpawner : MonoBehaviour
{
    public static BuildingSpawner Instance { get; private set; }

    [Header("References")]
    [SerializeField]
    private Tilemap tilemap;   // ← Inspector-only. Never assigned at runtime.

    public Tilemap Tilemap => tilemap; // read-only accessor if anything else needs it

    [SerializeField]
    private GameObject buildingParent;
    public GameObject BuildingParent => buildingParent;

    [Header("Runtime Test Preview")]
    [Tooltip("Optional location for the inspector's non-occupying building preview. If unset, the preview is centered on tile (0,0).")]
    [SerializeField]
    private Transform testPreviewAnchor;

    [Header("Material")]
    public Material buildingMaterial;

    [Header("Rendering")]
    private string sortingLayerName = "Player";
    public int sortingOrderOffset = 0;

    [Header("Tuning")]
    [Tooltip("Global multiplier on every building's sprite size. Use to calibrate " +
             "'player is 1.5 story tall' against authored building art. 1 = native.")]
    private Vector3 buildingVisualScale = new Vector3(4.5f, 4.15f, 1f);
    [SerializeField]
    private Vector2 visualScaleMultiplier = Vector2.one;

    [Tooltip("Sprites narrower or shorter than this (in pixels) are treated as small " +
             "decor (benches, bins) and skip the 'does it fit the footprint' warning.")]
    [Min(0)] public int smallSpriteThresholdPx = 99;

    [Tooltip("How far (fraction) the sprite's native WIDTH can deviate from its footprint " +
             "before warning. Height is intentionally allowed to overhang above the footprint.")]
    [Range(0f, 1f)] public float widthTolerance = 0.05f;


    [Tooltip("Warnings logged once per asset name, not per instance.")]
    public bool warnOnlyOncePerAsset = true;

    private readonly System.Collections.Generic.HashSet<string> _warnedAssets = new();
    private readonly System.Collections.Generic.HashSet<string> _spawnedIds = new();
    private GameObject testPreview;

    public bool HasTestPreview => testPreview != null;

    // ────────────────────────────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[BuildingSpawner] Duplicate instance on '{name}'. " +
                             $"Destroying duplicate component.", this);
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (testPreview != null)
            Destroy(testPreview);

        if (Instance == this) Instance = null;
    }

    /// <summary>
    /// Single setup entry point. Called by CityBuilder before spawning.
    /// </summary>
    public void Init(Tilemap configuredTilemap, Material middleGround, GameObject parent)
    {
        if (configuredTilemap != null) tilemap = configuredTilemap;
        buildingMaterial = middleGround;
        if (parent != null) buildingParent = parent;

        if (tilemap == null)
        {
            Debug.LogError("[BuildingSpawner] Init() called without a tilemap. " +
                           "Buildings cannot be positioned.", this);
        }

        if (buildingMaterial == null)
        {
            Debug.LogWarning("[BuildingSpawner] Init() called without a material. " +
                             "Buildings will render with Unity's default sprite material " +
                             "(no day/night tinting). Assign on CityBuilder.");
        }
        if (buildingParent == null)
        {
            Debug.LogError("[BuildingSpawner] Init() called without a buildingParent. " +
                           "No buildings will spawn.");
        }
    }

    private Vector3 CalculateVisualScale(BuildingData template)
    {
        Sprite sprite = template.sprite;

        Vector3 cellA = tilemap.CellToWorld(Vector3Int.zero);
        Vector3 cellB = tilemap.CellToWorld(Vector3Int.right);
        Vector3 cellC = tilemap.CellToWorld(Vector3Int.up);

        float cellWidth = Vector3.Distance(cellA, cellB);
        float cellHeight = Vector3.Distance(cellA, cellC);

        Vector2 spriteSize = sprite.bounds.size;

        float scaleX =
            (template.tileSize.x * cellWidth) / spriteSize.x;

        float scaleY =
            (template.tileSize.y * cellHeight) / spriteSize.y;

        scaleX *= visualScaleMultiplier.x;
        scaleY *= visualScaleMultiplier.y;

        return new Vector3(scaleX, scaleY, 1f);
    }

    /// <summary>
    /// Shows a visual-only preview for editor testing. It never writes to the
    /// city map or participates in normal building ID tracking.
    /// </summary>
    public void ShowTestPreview(BuildingData template, Vector2 previewScaleMultiplier)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[BuildingSpawner] Test previews are only available in Play mode.", this);
            return;
        }

        if (template == null)
            throw new System.ArgumentNullException(nameof(template));
        if (tilemap == null)
            throw new System.InvalidOperationException("BuildingSpawner test preview requires a tilemap.");
        if (template.sprite == null)
        {
            ClearTestPreview();
            Debug.LogWarning($"[BuildingSpawner] '{template.name}' has no sprite. Preview was not shown.", this);
            return;
        }

        if (testPreview == null)
        {
            testPreview = new GameObject("[TEST PREVIEW] " + template.name);
            if (buildingParent != null)
                testPreview.transform.SetParent(buildingParent.transform, true);
            testPreview.AddComponent<SpriteRenderer>();
        }

        testPreview.name = "[TEST PREVIEW] " + template.name;
        SpriteRenderer renderer = testPreview.GetComponent<SpriteRenderer>();
        renderer.sprite = template.sprite;
        renderer.sharedMaterial = buildingMaterial;
        renderer.sortingLayerName = sortingLayerName;
        renderer.sortingOrder = sortingOrderOffset;

        if (testPreviewAnchor != null)
        {
            testPreview.transform.position = testPreviewAnchor.position;
        }
        else
        {
            Vector2Int size = new Vector2Int(
                Mathf.Max(1, template.tileSize.x),
                Mathf.Max(1, template.tileSize.y));
            testPreview.transform.position = FootprintCenter(1f, 0, 0, size.x, size.y);
        }

        Vector3 previewScale = CalculateVisualScale(template);
        previewScale.x *= Mathf.Max(0.01f, previewScaleMultiplier.x);
        previewScale.y *= Mathf.Max(0.01f, previewScaleMultiplier.y);
        testPreview.transform.localScale = previewScale;
    }

    public void ClearTestPreview()
    {
        if (testPreview == null)
            return;

        Destroy(testPreview);
        testPreview = null;
    }


    /// <summary>Clear per-city ID tracking between generations.</summary>
    public void ResetIdTracking() => _spawnedIds.Clear();

    // ────────────────────────────────────────────────────────────────────
    public (GameObject go, BuildingInteractionInfo info) Spawn(
        PlacementRequest request,
        Location city,
        CityMap cityMap,
        float scaleFactor,
        int instanceNumber)
    {
        if (request.template == null)
            throw new System.ArgumentNullException(nameof(request.template));
        if (cityMap == null)
            throw new System.ArgumentNullException(nameof(cityMap));
        if (tilemap == null)
            throw new System.InvalidOperationException("BuildingSpawner.Init() requires a tilemap.");
        if (buildingParent == null)
            throw new System.InvalidOperationException("BuildingSpawner.Init() must be called first.");

        if (request.template.sprite == null)
        {
            Debug.LogWarning($"[BuildingSpawner] '{request.template.name}' has no sprite. Skipping.");
            return (null, null);
        }

        // ── Stable per-instance ID ─────────────────────────────────────
        // Format: {city}__{soName}__x{columnX}_y{rowY}
        // x = horizontal = column = origin.x
        // y = vertical   = row    = origin.y
        string cityName = city != null ? city.name : "unknown";
        string instanceId = $"{Sanitize(cityName)}__{Sanitize(request.template.name)}" +
                            $"__x{request.origin.x}_y{request.origin.y}";

        if (_spawnedIds.Contains(instanceId))
        {
            Debug.LogError($"[BuildingSpawner] Duplicate ID '{instanceId}'! " +
                           $"Two '{request.template.name}' buildings claim ({request.origin.x},{request.origin.y}). " +
                           $"Check BuildingPlacer.IsSpaceAvailable — footprints are overlapping.");
            return (null, null);
        }
        _spawnedIds.Add(instanceId);

        // ── GameObject + renderer ──────────────────────────────────────
        GameObject go = new GameObject(instanceId);
        go.transform.SetParent(buildingParent.transform, false);
        go.SetActive(true);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = request.template.sprite;
        sr.sharedMaterial = buildingMaterial;
        sr.sortingLayerName = sortingLayerName;
        int baseRow = request.origin.y;
        sr.sortingOrder = CalculateBuildingSortingOrder(cityMap, baseRow) + sortingOrderOffset;

        // ── Position + scale ───────────────────────────────────────────
        Vector3 center = FootprintCenter(scaleFactor,
            request.origin.x, request.origin.y, request.size.x, request.size.y);
        go.transform.position = center;
        go.transform.localScale = CalculateVisualScale(request.template);

        // ── Observation-first: audit sprite vs footprint ───────────────
        AuditSpriteSize(request.template, sr);

        // ── Interaction info ───────────────────────────────────────────
        BuildingInteractionInfo info = BuildingInteractionFactory.From(
            request.template,
            instanceId,
            instanceId,
            instanceNumber,
            request.origin,
            request.size,
            city);

        MarkFootprint(cityMap, info);

        // ── Spawn log (audit trail for save system) ────────────────────
        Debug.Log($"[BuildingSpawner] Spawned {instanceId} → " +
                  $"{request.size.x}×{request.size.y} @ x={request.origin.x} y={request.origin.y}");

        return (go, info);
    }

    // ────────────────────────────────────────────────────────────────────
    private void AuditSpriteSize(BuildingData template, SpriteRenderer sr)
    {
        Sprite sprite = template.sprite;
        Vector2 spriteWorld = sprite.bounds.size;

        Vector3 tileA = tilemap.GetCellCenterWorld(Vector3Int.zero);
        Vector3 tileB = tilemap.GetCellCenterWorld(Vector3Int.one);
        Vector2 tileWorld = new Vector2(
            Mathf.Abs(tileB.x - tileA.x),
            Mathf.Abs(tileB.y - tileA.y));

        Vector2 expected = new Vector2(
            template.tileSize.x * tileWorld.x,
            template.tileSize.y * tileWorld.y);

        bool isSmallSprite =
            sprite.texture.width < smallSpriteThresholdPx ||
            sprite.texture.height < smallSpriteThresholdPx;

        // ── Width must match footprint width ───────────────────────────
        float wErr = Mathf.Abs(spriteWorld.x - expected.x) / Mathf.Max(0.0001f, expected.x);
        if (!isSmallSprite && wErr > widthTolerance)
        {
            if (!warnOnlyOncePerAsset || _warnedAssets.Add(template.name + "__width"))
            {
                Debug.LogWarning(
                    $"[BuildingSpawner] WIDTH mismatch: '{template.name}' " +
                    $"tileSize.x={template.tileSize.x} " +
                    $"(expected {expected.x:0.00} tiles wide) " +
                    $"but sprite is {spriteWorld.x:0.00} tiles wide ({(wErr * 100):0}% off). " +
                    $"Fix: set tileSize.x or re-export sprite.");
            }
        }

        // ── Height overhang is intentional ─────────────────────────────
        // A sprite may be taller than its footprint (player walks behind the
        // top rows). Log it once per asset so you can audit the relationship.
        if (!isSmallSprite && spriteWorld.y > expected.y * 1.05f)
        {
            if (!warnOnlyOncePerAsset || _warnedAssets.Add(template.name + "__overhang"))
            {
                int overhangRows = Mathf.RoundToInt(
                    (spriteWorld.y - expected.y) / Mathf.Max(0.0001f, tileWorld.y));
                Debug.Log(
                    $"[BuildingSpawner] Overhang: '{template.name}' " +
                    $"footprint {template.tileSize.y} row(s), sprite ~{template.tileSize.y + overhangRows} " +
                    $"row(s) tall. Top {overhangRows} row(s) walkable (correct).");
            }
        }

        // ── Small-sprite guard ─────────────────────────────────────────
        if (isSmallSprite)
        {
            if (!warnOnlyOncePerAsset || _warnedAssets.Add(template.name + "__small"))
            {
                Debug.Log(
                    $"[BuildingSpawner] Small-sprite guard: '{template.name}' " +
                    $"({sprite.texture.width}×{sprite.texture.height}px) rendered native " +
                    $"on {template.tileSize.x}×{template.tileSize.y} footprint.");
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    private void MarkFootprint(CityMap city, BuildingInteractionInfo info)
    {
        Vector3Int origin = info.OriginTile;
        Vector2Int size = info.FootprintSize;

        for (int x = origin.x; x < origin.x + size.x; x++)
        {
            for (int y = origin.y; y < origin.y + size.y; y++)
            {
                if (x < 0 || y < 0 || x >= city.Columns || y >= city.Rows) continue;

                MapElement current = city.GetMapElement(y, x);
                if (current is EmptyTile)
                    city.SetMapElement(y, x, new OccupiedBuildingTile(false, false, false, false));
            }
        }
    }

    // ────────────────────────────────────────────────────────────────────
    private Vector3 FootprintCenter(
        float scaleFactor,
        int column, int row, int width, int height)
    {
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);

        Vector3 min, max;
        if (tilemap == null)
        {
            Debug.Log(
                "[BuildingSpawner] FootprintCenter() called without a tilemap. " +
                "Cannot calculate world position. Returning (0,0,0).");
            return Vector3.zero;
        }
        else
        {
            min = tilemap.CellToWorld(new Vector3Int(column, row, 0));
            max = tilemap.CellToWorld(new Vector3Int(column + width, row + height, 0));
        }

        Vector3 center = (Vector3.Min(min, max) + Vector3.Max(min, max)) * 0.5f;
        center.z = -9f;
        return center;
    }

    private static int CalculateBuildingSortingOrder(CityMap city, int baseRow)
        // Lower map rows are closer to the camera, so they need higher orders.
        // Negating the row keeps the front row at 0 and moves background rows down.
        => city == null ? 0 : -Mathf.Max(0, baseRow) * 100;

    private static string Sanitize(string s)
    {
        if (string.IsNullOrEmpty(s)) return "_";
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
            sb.Append(char.IsLetterOrDigit(c) || c == '-' || c == '_' ? c : '_');
        return sb.ToString();
    }
}
