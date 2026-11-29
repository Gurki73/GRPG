using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Biom { none, city, farm, forrest, swamp, djungle, mountain, hill, desert, street, cold, cave }

public class Caves : MonoBehaviour
{
    // ==================== PUBLIC FIELDS ====================
    public Material caveMaterial;
    public GameObject gO_Caves;
    public Biom currentBiom;
    public bool isExit;
    public Location location;
    public CavePattern cavePattern;
    public SeamFeature seamFeature;
    public PlattformPattern plattformPattern;
    public bool hasCave;
    public int index;
    public int segmentLength;
    public bool hasBridge;
    public bool hasCaveBarrier;
    public bool hasCeilSpikes;
    public bool hasElevator;
    public bool HasHurdle;

    // ==================== SERIALIZABLE CLASSES/ENUMS ====================
    public enum SeamFeature { None, CaveEntrance, CaveEdgeCover, CaveExit }
    public enum CavePattern { None, Mire, Pits, Traffic, Platforms, BorderControl }
    public enum SpawnerType { Stepstone, Ride, Marcher, Flyer, Dropper }
    public enum PlattformPattern { None, Staircase, Scattered, Destructable, Moving, OneSided, Crawling, Pipe, EffectAerea, Ladders, ZigZag, Single }
    public enum ZoneType { Dropper, FlyerTop, FlyerBottom, ChaserTop, Ceiling, PathTop, PathBottom }


    [System.Serializable]
    public struct SpawnRange
    {
        public Vector2 xRange;
        public Vector2 yRange;
        public Color gizmoColor;

        public SpawnRange(Vector2 xRange, Vector2 yRange, Color? color = null)
        {
            this.xRange = xRange;
            this.yRange = yRange;
            this.gizmoColor = color ?? Color.red;
        }
    }

    private bool isFirstCave;
    private bool isLastCave;
    private int totalCaves;

    private GameObject[] dropperPrefabs;
    private GameObject[] flyerPrefabs;
    private GameObject[] chaserPrefabs;
    private GameObject[] ceilingPrefabs;
    private GameObject[] pathTopPrefabs;
    private GameObject[] pathBottomPrefabs;
    private Transform player;
    private bool runtimeSpawnersStarted;
    private readonly Dictionary<string, Queue<GameObject>> pool = new Dictionary<string, Queue<GameObject>>();

    [Header("Pooled Enemy Spawning")]
    [SerializeField] private Vector2 pooledSpawnDelayRange = new Vector2(1f, 5f);
    [SerializeField] private int flyerTopPoolSize = 2;
    [SerializeField] private int flyerBottomPoolSize = 2;
    [SerializeField] private int pathTopPoolSize = 1;
    [SerializeField] private int pathBottomPoolSize = 1;

    [SerializeField]
    private SpawnRange testZone;

    // ==================== PRIVATE FIELDS ====================
    private HilltopPattern selectedHilltop;
    private CavePatternInternal selectedCave;
    private ValleyPattern selectedValley;
    private (SpawnerType, Vector2)[] spawner;

    private static float PATH_HEIGHT = 0.075f;
    private static float TASKMENU_PADDING = 3.00f;
    private const float INDEX_CORRECTION = 1.00f;

    // Spawn Zones
    private SpawnRange dropperZone = new SpawnRange { xRange = new Vector2(-18.0f, 18.0f), yRange = new Vector2(16.5f, 20.0f), gizmoColor = Color.cyan };
    private SpawnRange flyerZone_topLeft = new SpawnRange { xRange = new Vector2(-22.0f, -21.0f), yRange = new Vector2(8.0f, 20.0f), gizmoColor = Color.blue };
    private SpawnRange flyerZone_topRight = new SpawnRange { xRange = new Vector2(21.0f, 22.0f), yRange = new Vector2(8.0f, 20.0f), gizmoColor = Color.blue };
    private SpawnRange flyerZone_bottomLeft = new SpawnRange { xRange = new Vector2(-22.0f, -21.0f), yRange = new Vector2(-6.0f, 8.0f), gizmoColor = Color.blue };
    private SpawnRange flyerZone_bottomRight = new SpawnRange { xRange = new Vector2(21.0f, 22.0f), yRange = new Vector2(-6.0f, 8.0f), gizmoColor = Color.blue };
    private SpawnRange chaserZone_bottomRight = new SpawnRange { xRange = new Vector2(-10.0f, 10.0f), yRange = new Vector2(8.0f, 20.0f), gizmoColor = Color.blue };
    private SpawnRange ceilingZone_bottomRight = new SpawnRange { xRange = new Vector2(-18.0f, 18.0f), yRange = new Vector2(-3, -2.5f), gizmoColor = Color.gray };
    private SpawnRange pathZone_bottom = new SpawnRange { xRange = new Vector2(-16.0f, 16.0f), yRange = new Vector2(-14f, -13.5f), gizmoColor = Color.yellow };
    private SpawnRange pathZone_bottomLeft = new SpawnRange { xRange = new Vector2(-22.0f, -21.0f), yRange = new Vector2(-14f, -13.5f), gizmoColor = Color.yellow };
    private SpawnRange pathZone_bottomRight = new SpawnRange { xRange = new Vector2(21.0f, 22.0f), yRange = new Vector2(-14f, -13.5f), gizmoColor = Color.yellow };
    private SpawnRange pathZone_top = new SpawnRange { xRange = new Vector2(-16.0f, 16.0f), yRange = new Vector2(0f, 1f), gizmoColor = Color.green };
    private SpawnRange pathZone_topLeft = new SpawnRange { xRange = new Vector2(-22.0f, -21.0f), yRange = new Vector2(0f, 1f), gizmoColor = Color.green };
    private SpawnRange pathZone_topRight = new SpawnRange { xRange = new Vector2(21.0f, 22.0f), yRange = new Vector2(0f, 1f), gizmoColor = Color.green };

    private Dictionary<Biom, string> biomePaths = new Dictionary<Biom, string>
    {
        { Biom.city, "Prefabs/Pathes/Path_Blue" },
        { Biom.farm, "Prefabs/Pathes/Path_Dirt" },
        { Biom.forrest, "Prefabs/Pathes/Path_Dirt" },
        { Biom.swamp, "Prefabs/Pathes/Path_Grass" },
        { Biom.djungle, "Prefabs/Pathes/Path_Grass" },
        { Biom.mountain, "Prefabs/Pathes/Path_dirt" },
        { Biom.hill, "Prefabs/Pathes/Path_Red" },
        { Biom.desert, "Prefabs/Pathes/Path_Dirt" },
        { Biom.street, "Prefabs/Pathes/Path_blue"},
        { Biom.cold, "Prefabs/Pathes/Path_Snow"},
        { Biom.cave, "Prefabs/Pathes/Path_Dark"},
    };

    // ==================== PRIVATE ENUMS ====================
    private enum HilltopPattern { PathSides, Dropper, Chaser, FlyerTop, SidesDropper, SidesFlyerTop }
    private enum CavePatternInternal { Path, PathSides, Ceiling, CeilingPathSides }
    private enum ValleyPattern { Path, Flyers, Chaser, Sides, SidesFlyerTop, SidesFlyerBottom, SidesChaser, AllAir, AirSides, OnlySides }

    private struct ZoneDefinition
    {
        public ZoneType type;
        public SpawnRange range;
        public ZoneDefinition(ZoneType type, SpawnRange range) { this.type = type; this.range = range; }
    }

    // ==================== PUBLIC METHODS ====================
    public (SpawnerType, Vector2)[] GetSpawner() => spawner;

    private void Awake()
    {
        var dropper = Resources.Load<GameObject>("Hazards/Hazzard_Hover_ItemDropper");
        if (dropper == null)
            Debug.LogError("Failed to load Hazzard_Hover_ItemDropper");
        dropperPrefabs = new GameObject[] { dropper };

        var flyer = Resources.Load<GameObject>("Hazards/Hazzard_Flying");
        if (flyer == null)
            Debug.LogError("Failed to load Hazzard_Hover_Flying");
        flyerPrefabs = new GameObject[] { flyer };

        var ceiling = Resources.Load<GameObject>("Hazards/Hazzard_Hanging");
        if (ceiling == null)
            Debug.LogError("Failed to load Hazzard_Hanging");
        ceilingPrefabs = new GameObject[] { ceiling };

        var phaser = Resources.Load<GameObject>("Hazards/Hazzard_PhaseChaser");
        if (phaser == null)
            Debug.LogError("Failed to load Hazzard_PhaseChaser");
        chaserPrefabs = new GameObject[] { phaser };

        var follower = Resources.Load<GameObject>("Hazards/Hazzard_Follower");
        if (follower == null)
            Debug.LogError("Failed to load Hazards/Hazzard_Follower");
        pathTopPrefabs = new GameObject[] { follower };

        var fleeer = Resources.Load<GameObject>("Hazards/Hazzard_Fleeer");
        if (fleeer == null)
            Debug.LogError("Failed to load Hazards/Hazzard_Fleeer");
        pathBottomPrefabs = new GameObject[] { fleeer };
        
        PrewarmPool("FlyerTop", flyerPrefabs, flyerTopPoolSize);
        PrewarmPool("FlyerBottom", flyerPrefabs, flyerBottomPoolSize);
        PrewarmPool("PathTop", pathTopPrefabs, pathTopPoolSize);
        PrewarmPool("PathBottom", pathBottomPrefabs, pathBottomPoolSize);
    }

    public void SetTotalCaves(int total)
    {
        totalCaves = total;
        UpdateFirstLastStatus();
    }

    public void SetIndex(int newIndex)
    {
        index = newIndex;
        UpdateFirstLastStatus();
    }

    public void InitializeIndex(int newIndex, int total)
    {
        totalCaves = total;
        index = newIndex;
        UpdateFirstLastStatus();
    }

    private void UpdateFirstLastStatus()
    {
        if (totalCaves <= 0)
        {
            isFirstCave = false;
            isLastCave = false;
            return;
        }

        isFirstCave = index == 0;
        isLastCave = index == totalCaves - 1;
    }

    private void SpawnWithSpacing(
    SpawnRange zone,
    GameObject[] prefabPool,
    int count,
    float minDistance)
    {
        List<Vector2> usedPositions = new List<Vector2>();

        for (int i = 0; i < count; i++)
        {
            bool placed = false;
            int attempts = 0;

            while (!placed && attempts < 20)
            {
                attempts++;

                float x = Random.Range(zone.xRange.x, zone.xRange.y);
                float y = Random.Range(zone.yRange.x, zone.yRange.y);
                Vector2 pos = new Vector2(x, y);

                bool tooClose = usedPositions.Any(p =>
                    Vector2.Distance(p, pos) < minDistance);

                if (tooClose)
                    continue;

                usedPositions.Add(pos);

                GameObject prefab = prefabPool[
                    Random.Range(0, prefabPool.Length)];

                GameObject obj = Instantiate(prefab);
                obj.transform.SetParent(transform);
                obj.transform.localPosition = pos;

                placed = true;
            }
        }
    }

    private void SpawnZoneHazards(ZoneDefinition zone)
    {
        if (IsManagedPoolZone(zone.type))
            return;

        GameObject[] prefabPool = null;
        int minCount = 0;
        int maxCount = 0;
        float minDistance = 2f;

        switch (zone.type)
        {
            case ZoneType.Dropper:
                prefabPool = dropperPrefabs;
                minCount = 1;
                maxCount = 2;
                minDistance = 3f;
                break;

            case ZoneType.FlyerTop:
            case ZoneType.FlyerBottom:
                prefabPool = flyerPrefabs;
                minCount = 1;
                maxCount = 2;
                minDistance = 4f;
                break;

            case ZoneType.ChaserTop:
                prefabPool = chaserPrefabs;
                minCount = 1;
                maxCount = 1;
                minDistance = 5f;
                break;

            case ZoneType.Ceiling:
                prefabPool = ceilingPrefabs;
                minCount = 2;
                maxCount = 4;
                minDistance = 2f;
                break;

            case ZoneType.PathTop:
                prefabPool = pathTopPrefabs;
                minCount = 1;
                maxCount = 1;
                minDistance = 3f;
                break;

            case ZoneType.PathBottom:
                prefabPool = pathBottomPrefabs;
                minCount = 1;
                maxCount = 1;
                minDistance = 3f;
                break;
        }

        if (prefabPool == null || prefabPool.Length == 0)
            return;

        int count = Random.Range(minCount, maxCount + 1);

        SpawnWithSpacing(zone.range, prefabPool, count, minDistance);
    }

    private void SpawnHazards()
    {

        if (isFirstCave || isLastCave) return;

        foreach (var zone in GetAllZones())
        {
            if (!IsZoneAllowed(zone.type))
                continue;

            if (Random.value > GetZoneSpawnChance(zone.type))
                continue;

            SpawnZoneHazards(zone);
        }

        StartManagedEnemySpawners();
    }


    public void AddSpawner(SpawnerType type, Vector2 vector)
    {
        List<(SpawnerType, Vector2)> newList = spawner?.ToList() ?? new List<(SpawnerType, Vector2)>();
        newList.Add((type, vector));
        spawner = newList.ToArray();
    }

    public void DrawCave()
    {
        bool test = GameManager.Instance.GetTest();
        if (test) currentBiom = Biom.forrest;
        if (cavePattern == CavePattern.Traffic) currentBiom = Biom.street;

        // Select pattern based on cave state
        SelectPattern();

        if (hasCave)
        {
            DrawCaveBackground();
            DrawPath(Biom.cave, false);
            DrawPath(currentBiom, true);
        }
        else
        {
            DrawPath(currentBiom, false);
        }
        DrawSeamFeature();
        SpawnHazards();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        runtimeSpawnersStarted = false;
    }

    // ==================== PRIVATE METHODS ====================
    private void SelectPattern()
    {
        if (hasCave)
        {
            selectedHilltop = PickHilltopPattern();
            selectedCave = PickCavePatternInternal();
        }
        else
        {
            selectedValley = PickValleyPattern();
        }
    }


    private HilltopPattern PickHilltopPattern()
    {
        var patterns = GetHilltopPatterns();
        float totalWeight = patterns.Sum(p => p.weight);
        float randomValue = Random.value * totalWeight;
        float cumulative = 0f;

        foreach (var pattern in patterns)
        {
            cumulative += pattern.weight;
            if (randomValue <= cumulative)
                return pattern.pattern;
        }
        return HilltopPattern.PathSides; // default
    }

    private CavePatternInternal PickCavePatternInternal()
    {
        var patterns = GetCavePatternsInternal();
        float totalWeight = patterns.Sum(p => p.weight);
        float randomValue = Random.value * totalWeight;
        float cumulative = 0f;

        foreach (var pattern in patterns)
        {
            cumulative += pattern.weight;
            if (randomValue <= cumulative)
                return pattern.pattern;
        }
        return CavePatternInternal.Path; // default
    }

    private ValleyPattern PickValleyPattern()
    {
        var patterns = GetValleyPatternsInternal();
        float totalWeight = patterns.Sum(p => p.weight);
        float randomValue = Random.value * totalWeight;
        float cumulative = 0f;

        foreach (var pattern in patterns)
        {
            cumulative += pattern.weight;
            if (randomValue <= cumulative)
                return pattern.pattern;
        }
        return ValleyPattern.Path; // default
    }

    private List<(HilltopPattern pattern, float weight)> GetHilltopPatterns()
    {
        return new List<(HilltopPattern, float)>
        {
            (HilltopPattern.PathSides, 0.13f),
            (HilltopPattern.Dropper, 0.15f),
            (HilltopPattern.Chaser, 0.15f),
            (HilltopPattern.FlyerTop, 0.15f),
            (HilltopPattern.SidesDropper, 0.12f),
            (HilltopPattern.SidesFlyerTop, 0.12f),
        };
    }

    private List<(CavePatternInternal pattern, float weight)> GetCavePatternsInternal()
    {
        return new List<(CavePatternInternal, float)>
        {
            (CavePatternInternal.Path, 0.25f),
            (CavePatternInternal.PathSides, 0.2f),
            (CavePatternInternal.Ceiling, 0.2f),
            (CavePatternInternal.CeilingPathSides, 0.15f),
        };
    }

    private List<(ValleyPattern pattern, float weight)> GetValleyPatternsInternal()
    {
        return new List<(ValleyPattern, float)>
        {
            (ValleyPattern.Path, 0.13f),
            (ValleyPattern.Flyers, 0.1f),
            (ValleyPattern.Chaser, 0.12f),
            (ValleyPattern.Sides, 0.13f),
            (ValleyPattern.SidesFlyerTop, 0.12f),
            (ValleyPattern.SidesFlyerBottom, 0.12f),
            (ValleyPattern.SidesChaser, 0.12f),
            (ValleyPattern.AllAir, 0.08f),
            (ValleyPattern.AirSides, 0.08f),
            (ValleyPattern.OnlySides, 0.05f),
        };
    }

    private bool IsZoneAllowed(ZoneType type)
    {
        if (!hasCave)
            return IsValleyZoneAllowed(type);

        // Combine both systems
        return IsCaveZoneAllowed(type) || IsHilltopZoneAllowed(type);
    }


    private bool IsValleyZoneAllowed(ZoneType type)
    {
        switch (selectedValley)
        {
            case ValleyPattern.Path:
                return type == ZoneType.PathBottom;
            case ValleyPattern.Flyers:
                return type == ZoneType.PathBottom || type == ZoneType.FlyerBottom || type == ZoneType.FlyerTop;
            case ValleyPattern.Chaser:
                return type == ZoneType.PathBottom || type == ZoneType.ChaserTop;
            case ValleyPattern.Sides:
                return type == ZoneType.PathBottom;
            case ValleyPattern.SidesFlyerTop:
                return type == ZoneType.PathBottom || type == ZoneType.FlyerTop;
            case ValleyPattern.SidesFlyerBottom:
                return type == ZoneType.PathBottom || type == ZoneType.FlyerBottom;
            case ValleyPattern.SidesChaser:
                return type == ZoneType.PathBottom || type == ZoneType.ChaserTop;
            case ValleyPattern.AllAir:
                return type == ZoneType.ChaserTop || type == ZoneType.FlyerTop || type == ZoneType.FlyerBottom;
            case ValleyPattern.AirSides:
                return type == ZoneType.ChaserTop || type == ZoneType.FlyerTop;
            case ValleyPattern.OnlySides:
                return type == ZoneType.PathBottom;
            default:
                return false;
        }
    }

    private bool IsCaveZoneAllowed(ZoneType type)
    {
        switch (selectedCave)
        {
            case CavePatternInternal.Path:
                return type == ZoneType.PathBottom;
            case CavePatternInternal.PathSides:
                return type == ZoneType.PathBottom;
            case CavePatternInternal.Ceiling:
                return type == ZoneType.Ceiling;
            case CavePatternInternal.CeilingPathSides:
                return type == ZoneType.Ceiling || type == ZoneType.PathBottom;
            default:
                return false;
        }
    }

    private bool IsHilltopZoneAllowed(ZoneType type)
    {
        switch (selectedHilltop)
        {
            case HilltopPattern.PathSides:
                return type == ZoneType.PathTop;
            case HilltopPattern.Dropper:
                return type == ZoneType.PathTop || type == ZoneType.Dropper;
            case HilltopPattern.Chaser:
                return type == ZoneType.PathTop || type == ZoneType.ChaserTop;
            case HilltopPattern.FlyerTop:
                return type == ZoneType.PathTop || type == ZoneType.FlyerTop;
            case HilltopPattern.SidesDropper:
                return type == ZoneType.PathTop || type == ZoneType.Dropper;
            case HilltopPattern.SidesFlyerTop:
                return type == ZoneType.PathTop || type == ZoneType.FlyerTop;
            default:
                return false;
        }
    }

    private float GetZoneSpawnChance(ZoneType type)
    {
        if (hasCave)
        {
            switch (type)
            {
                case ZoneType.Ceiling: return 0.6f;
                case ZoneType.PathBottom: return 1.0f;
                case ZoneType.PathTop: return 0.8f;
                case ZoneType.Dropper: return 0.5f;
                case ZoneType.FlyerTop: return 0.7f;
                case ZoneType.ChaserTop: return 0.4f;
                case ZoneType.FlyerBottom: return 0f;
            }
        }
        else
        {
            switch (type)
            {
                case ZoneType.PathBottom: return 1.0f;
                case ZoneType.Dropper: return 0.6f;
                case ZoneType.ChaserTop: return 0.6f;
                case ZoneType.FlyerTop: return 0.7f;
                case ZoneType.FlyerBottom: return 0.5f;
                case ZoneType.PathTop: return 0f;
                case ZoneType.Ceiling: return 0f;
            }
        }
        return 0f;
    }

    private List<ZoneDefinition> GetAllZones()
    {
        return new List<ZoneDefinition>
        {
            new ZoneDefinition(ZoneType.Dropper, dropperZone),
            new ZoneDefinition(ZoneType.FlyerTop, flyerZone_topLeft),
            new ZoneDefinition(ZoneType.FlyerTop, flyerZone_topRight),
            new ZoneDefinition(ZoneType.FlyerBottom, flyerZone_bottomLeft),
            new ZoneDefinition(ZoneType.FlyerBottom, flyerZone_bottomRight),
            new ZoneDefinition(ZoneType.ChaserTop, chaserZone_bottomRight),
            new ZoneDefinition(ZoneType.Ceiling, ceilingZone_bottomRight),
            new ZoneDefinition(ZoneType.PathBottom, pathZone_bottomLeft),
            new ZoneDefinition(ZoneType.PathBottom, pathZone_bottomRight),
            new ZoneDefinition(ZoneType.PathTop, pathZone_topLeft),
            new ZoneDefinition(ZoneType.PathTop, pathZone_topRight),
        };
    }

    private void DrawSeamFeature()
    {
        switch (seamFeature)
        {
            case SeamFeature.CaveEntrance:
                DrawCaveEntrance();
                break;
            case SeamFeature.CaveEdgeCover:
                DrawCaveEdgeCover();
                break;
            case SeamFeature.CaveExit:
                DrawCaveExits();
                break;
        }
    }

    private void DrawCaveEntrance()
    {
        float screenWidth = SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_Entrance = SeededRandom.GetRandomEntrance("Prefabs/CaveEntrance", 0.325f, "EdgeCoverCave");
        gO_Entrance.name = "Entrance";
        gO_Entrance.AddComponent<CaveCheckpoint>().checkpointIndex = index;
        gO_Entrance.transform.SetParent(transform);
        gO_Entrance.transform.localPosition = new Vector3(-screenWidth, -0.4f * screenHeight, 0.00f);
        gO_Entrance.transform.localScale = new Vector3(0.7f * gO_Entrance.transform.localScale.x, gO_Entrance.transform.localScale.y, 1.00f);
    }

    private void DrawCaveEdgeCover()
    {
        float screenWidth = SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_EdgeCover = BackgroundGenerator.Instance.GetRandomEdgeCover("Prefabs/Pillars", 0.325f, "EdgeCoverCave");
        gO_EdgeCover.name = "Edge";
        gO_EdgeCover.AddComponent<CaveCheckpoint>().checkpointIndex = index;
        gO_EdgeCover.transform.SetParent(transform);

        SpriteRenderer spriteRenderer = gO_EdgeCover.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            float spriteHeight = 1.35f * spriteRenderer.bounds.size.y;
            float newYPosition = -screenHeight + (spriteHeight / 2.0f);
            gO_EdgeCover.transform.localPosition = new Vector3(-screenWidth, newYPosition, 0.00f);
            gO_EdgeCover.transform.localScale = new Vector3(4.0f * gO_EdgeCover.transform.localScale.x, 1.35f * gO_EdgeCover.transform.localScale.y, 1.00f);
        }
    }

    private void DrawCaveExits()
    {
        float screenWidth = SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_Entrance = SeededRandom.GetRandomEntrance("Prefabs/CaveEntrance", 0.325f, "EdgeCoverCave");
        gO_Entrance.name = "Exit";
        gO_Entrance.AddComponent<CaveCheckpoint>().checkpointIndex = index;
        gO_Entrance.transform.SetParent(transform);
        gO_Entrance.transform.localPosition = new Vector3(-screenWidth, -0.4f * screenHeight, 0.00f);
        gO_Entrance.transform.localScale = new Vector3(-0.7f * gO_Entrance.transform.localScale.x, gO_Entrance.transform.localScale.y, 1.00f);
    }

    private void DrawPath(Biom biom, bool onCaveTop)
    {
        if (!biomePaths.TryGetValue(biom, out string pathPath))
        {
            Debug.LogError($"No path defined for biom: {biom}");
            return;
        }

        float positionY = onCaveTop ? LevelGenerator.TOP_PATH_HEIGHT : LevelGenerator.BOTTOM_PATH_HEIGHT;
        GameObject pathPrefab = Resources.Load<GameObject>(pathPath);

        if (pathPrefab == null)
        {
            Debug.LogError($"Prefab not found: {pathPath}");
            return;
        }

        GameObject newPath = Instantiate(pathPrefab);
        Renderer renderer = newPath.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogError("Renderer not found on path prefab");
            return;
        }

        float screenWidth = 2f * SpriteManager.GetScreenSize().x;
        float screenHeight = 0.25f * SpriteManager.GetScreenSize().y;
        float scaleX = screenWidth / renderer.bounds.size.x;
        float scaleY = screenHeight / renderer.bounds.size.y;

        newPath.transform.SetParent(transform);
        newPath.transform.localPosition = new Vector3(0.0f, positionY, -9.0f);
        newPath.transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    private void DrawCaveBackground()
    {
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_CaveBackground = SeededRandom.GetRandomCaveSprite();
        gO_CaveBackground.name = "Background";
        gO_CaveBackground.transform.SetParent(transform);
        SpriteManager.AddMaterialToSprite(gO_CaveBackground, LevelGenerator.Instance.CaveMaterial);
        SpriteManager.ResizeSpriteToHeightFractionOfScreen(gO_CaveBackground, 0.35f - PATH_HEIGHT, false, 2 * TASKMENU_PADDING);
        gO_CaveBackground.transform.localPosition = new Vector3(0.0f, -0.40f * screenHeight, -0.0f);
        gO_CaveBackground.GetComponent<SpriteRenderer>().sortingLayerName = "Cave_Midground";

        Material caveMat = Resources.Load<Material>("2D_Material/InsideCave");
        if (caveMat == null)
        {
            Debug.LogError("InsideCave.mat not found");
            return;
        }
        SpriteManager.AddMaterialToSprite(gO_CaveBackground, caveMat);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        foreach (var zone in GetAllZones())
        {
            if (IsZoneAllowed(zone.type))
                DrawSpawnZone(zone.range);
        }
    }

    private void DrawSpawnZone(SpawnRange zone)
    {
        Gizmos.color = zone.gizmoColor;
        float minX = Mathf.Min(zone.xRange.x, zone.xRange.y);
        float maxX = Mathf.Max(zone.xRange.x, zone.xRange.y);
        float minY = Mathf.Min(zone.yRange.x, zone.yRange.y);
        float maxY = Mathf.Max(zone.yRange.x, zone.yRange.y);

        Vector3 bl = transform.TransformPoint(new Vector2(minX, minY));
        Vector3 br = transform.TransformPoint(new Vector2(maxX, minY));
        Vector3 tl = transform.TransformPoint(new Vector2(minX, maxY));
        Vector3 tr = transform.TransformPoint(new Vector2(maxX, maxY));

        Gizmos.DrawLine(bl, br);
        Gizmos.DrawLine(br, tr);
        Gizmos.DrawLine(tr, tl);
        Gizmos.DrawLine(tl, bl);
    }
#endif

    private bool TryResolvePlayer()
    {
        if (player != null)
            return true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("GameState_Player");
        if (playerObject == null)
            return false;

        player = playerObject.transform;
        return true;
    }

    private bool IsManagedPoolZone(ZoneType type)
    {
        return type == ZoneType.FlyerTop
            || type == ZoneType.FlyerBottom
            || type == ZoneType.PathTop
            || type == ZoneType.PathBottom;
    }

    private void StartManagedEnemySpawners()
    {
        if (runtimeSpawnersStarted || isFirstCave || isLastCave)
            return;

        runtimeSpawnersStarted = true;

        if (IsZoneAllowed(ZoneType.FlyerTop) && GetZoneSpawnChance(ZoneType.FlyerTop) > 0f)
            StartCoroutine(ManagedSpawnLoop("FlyerTop", ZoneType.FlyerTop, flyerZone_topLeft, flyerZone_topRight));

        if (IsZoneAllowed(ZoneType.FlyerBottom) && GetZoneSpawnChance(ZoneType.FlyerBottom) > 0f)
            StartCoroutine(ManagedSpawnLoop("FlyerBottom", ZoneType.FlyerBottom, flyerZone_bottomLeft, flyerZone_bottomRight));

        if (IsZoneAllowed(ZoneType.PathTop) && GetZoneSpawnChance(ZoneType.PathTop) > 0f)
            StartCoroutine(ManagedSpawnLoop("PathTop", ZoneType.PathTop, pathZone_topLeft, pathZone_topRight));

        if (IsZoneAllowed(ZoneType.PathBottom) && GetZoneSpawnChance(ZoneType.PathBottom) > 0f)
            StartCoroutine(ManagedSpawnLoop("PathBottom", ZoneType.PathBottom, pathZone_bottomLeft, pathZone_bottomRight));
    }

    private IEnumerator ManagedSpawnLoop(string poolKey, ZoneType zoneType, SpawnRange leftZone, SpawnRange rightZone)
    {
        while (enabled)
        {
            float delay = Random.Range(pooledSpawnDelayRange.x, pooledSpawnDelayRange.y);
            yield return new WaitForSeconds(delay);

            if (!TryResolvePlayer())
                continue;

            if (!IsZoneAllowed(zoneType))
                continue;

            if (Random.value > GetZoneSpawnChance(zoneType))
                continue;

            GameObject enemy = GetFromPool(poolKey);
            if (enemy == null)
                continue;

            SpawnRange spawnZone = GetFarthestSeamZone(leftZone, rightZone);
            Vector2 localSpawnPosition = GetRandomPointInRange(spawnZone);
            bool moveRight = player.position.x > transform.TransformPoint(localSpawnPosition).x;

            PrepareSpawnedEnemy(enemy, localSpawnPosition, moveRight);
        }
    }

    private SpawnRange GetFarthestSeamZone(SpawnRange leftZone, SpawnRange rightZone)
    {
        float playerLocalX = transform.InverseTransformPoint(player.position).x;
        return playerLocalX >= 0f ? leftZone : rightZone;
    }

    private Vector2 GetRandomPointInRange(SpawnRange zone)
    {
        float x = Random.Range(Mathf.Min(zone.xRange.x, zone.xRange.y), Mathf.Max(zone.xRange.x, zone.xRange.y));
        float y = Random.Range(Mathf.Min(zone.yRange.x, zone.yRange.y), Mathf.Max(zone.yRange.x, zone.yRange.y));
        return new Vector2(x, y);
    }

    private void PrepareSpawnedEnemy(GameObject enemy, Vector2 localSpawnPosition, bool moveRight)
    {
        enemy.transform.SetParent(transform, false);
        enemy.transform.localPosition = localSpawnPosition;
        enemy.transform.localRotation = Quaternion.identity;

        Rigidbody2D rigidbody2D = enemy.GetComponent<Rigidbody2D>();
        if (rigidbody2D != null)
            rigidbody2D.velocity = Vector2.zero;

        FlyingEnemy flyingEnemy = enemy.GetComponent<FlyingEnemy>();
        if (flyingEnemy != null)
            flyingEnemy.SetMoveDirection(moveRight);

        FollowerEnemy followerEnemy = enemy.GetComponent<FollowerEnemy>();
        if (followerEnemy != null)
            followerEnemy.ConfigureSpawnDirection(moveRight);

        FleeingEnemy fleeingEnemy = enemy.GetComponent<FleeingEnemy>();
        if (fleeingEnemy != null)
            fleeingEnemy.ConfigureSpawnBehavior(true, moveRight);

        CavePoolItem poolItem = enemy.GetComponent<CavePoolItem>();
        if (poolItem != null)
            poolItem.IsInPool = false;

        enemy.SetActive(true);
    }

    private void PrewarmPool(string poolKey, GameObject[] prefabs, int size)
    {
        if (prefabs == null || prefabs.Length == 0 || size <= 0)
            return;

        if (!pool.ContainsKey(poolKey))
            pool[poolKey] = new Queue<GameObject>();

        for (int i = 0; i < size; i++)
        {
            GameObject prefab = prefabs[i % prefabs.Length];
            if (prefab == null)
                continue;

            GameObject instance = Instantiate(prefab, transform);
            instance.SetActive(false);

            CavePoolItem poolItem = instance.GetComponent<CavePoolItem>();
            if (poolItem == null)
                poolItem = instance.AddComponent<CavePoolItem>();

            poolItem.Initialize(this, poolKey);
            poolItem.IsInPool = true;
            pool[poolKey].Enqueue(instance);
        }
    }

    private GameObject GetFromPool(string poolKey)
    {
        if (!pool.TryGetValue(poolKey, out Queue<GameObject> queue))
            return null;

        while (queue.Count > 0)
        {
            GameObject obj = queue.Dequeue();
            if (obj == null)
                continue;

            CavePoolItem poolItem = obj.GetComponent<CavePoolItem>();
            if (poolItem != null)
                poolItem.IsInPool = false;

            return obj;
        }

        return null;
    }

    public void ReturnPooledObject(CavePoolItem poolItem)
    {
        if (poolItem == null || string.IsNullOrEmpty(poolItem.PoolKey) || poolItem.IsInPool)
            return;

        if (!pool.TryGetValue(poolItem.PoolKey, out Queue<GameObject> queue))
        {
            queue = new Queue<GameObject>();
            pool[poolItem.PoolKey] = queue;
        }

        GameObject pooledObject = poolItem.gameObject;
        pooledObject.transform.SetParent(transform, false);
        pooledObject.SetActive(false);
        poolItem.IsInPool = true;
        queue.Enqueue(pooledObject);
    }

}
