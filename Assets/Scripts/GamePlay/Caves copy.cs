using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
/*
public enum Biom { none, city, farm, forrest, swamp, djungle, mountain, hill, desert, street, cold, cave }
public class Caves : MonoBehaviour
{
    private HilltopPattern selectedHilltop;
    private CavePatternInternal selectedCave;
    private ValleyPattern selectedValley;

    private List<ZonePattern> activePatternPool;
    private ZonePattern selectedPattern;
    public enum SeamFeature { None, CaveEntrance, CaveEdgeCover, CaveExit }
    public enum CavePattern
    {
        None,
        Mire,         // Combines Lake + Quicksand 
        Pits,
        Traffic,
        Platforms,
        BorderControl,
    }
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

    [SerializeField]
    private SpawnRange testZone;

    private SpawnRange dropperZone = new SpawnRange
    {
        xRange = new Vector2(-18.0f, 18.0f),
        yRange = new Vector2(16.5f, 20.0f), // always bottom → top order
        gizmoColor = Color.cyan
    };
    private SpawnRange flyerZone_topLeft = new SpawnRange
    {
        xRange = new Vector2(-22.0f, -21.0f),
        yRange = new Vector2(8.0f, 20.0f), // always bottom → top order
        gizmoColor = Color.blue
    };
    private SpawnRange flyerZone_topRight = new SpawnRange
    {
        xRange = new Vector2(21.0f, 22.0f),
        yRange = new Vector2(8.0f, 20.0f), // always bottom → top order
        gizmoColor = Color.blue
    };
    private SpawnRange flyerZone_bottomLeft = new SpawnRange
    {
        xRange = new Vector2(-22.0f, -21.0f),
        yRange = new Vector2(-6.0f, 8.0f), // always bottom → top order
        gizmoColor = Color.blue
    };
    private SpawnRange flyerZone_bottomRight = new SpawnRange
    {
        xRange = new Vector2(21.0f, 22.0f),
        yRange = new Vector2(-6.0f, 8.0f), // always bottom → top order
        gizmoColor = Color.blue
    };
    private SpawnRange chaserZone_bottomRight = new SpawnRange
    {
        xRange = new Vector2(-10.0f, 10.0f),
        yRange = new Vector2(8.0f, 20.0f), // always bottom → top order
        gizmoColor = Color.blue
    };
    private SpawnRange ceilingZone_bottomRight = new SpawnRange
    {
        xRange = new Vector2(-18.0f, 18.0f),
        yRange = new Vector2(-3, -2.5f), // always bottom → top order
        gizmoColor = Color.gray
    };
    private SpawnRange pathZone_bottom = new SpawnRange
    {
        xRange = new Vector2(-16.0f, 16.0f),
        yRange = new Vector2(-14f, -13.5f), // always bottom → top order
        gizmoColor = Color.yellow
    };
    private SpawnRange pathZone_bottomLeft = new SpawnRange
    {
        xRange = new Vector2(-22.0f, -21.0f),
        yRange = new Vector2(-14f, -13.5f), // always bottom → top order
        gizmoColor = Color.yellow
    };

    private SpawnRange pathZone_bottomRight = new SpawnRange
    {
        xRange = new Vector2(21.0f, 22.0f),
        yRange = new Vector2(-14f, -13.5f), // always bottom → top order
        gizmoColor = Color.yellow
    };

    private SpawnRange pathZone_top = new SpawnRange
    {
        xRange = new Vector2(-16.0f, 16.0f),
        yRange = new Vector2(0f, 1f), // always bottom → top order
        gizmoColor = Color.green
    };
    private SpawnRange pathZone_topLeft = new SpawnRange
    {
        xRange = new Vector2(-22.0f, -21.0f),
        yRange = new Vector2(0f, 1f), // always bottom → top order
        gizmoColor = Color.green
    };

    private SpawnRange pathZone_topRight = new SpawnRange
    {
        xRange = new Vector2(21.0f, 22.0f),
        yRange = new Vector2(0f, 1f), // always bottom → top order
        gizmoColor = Color.green
    };

    public Material caveMaterial;
    public enum SpawnerType { Stepstone, Ride, Marcher, Flyer, Dropper }
    public enum PlattformPattern
    {
        None, Staircase, Scattered, Destructable, Moving, OneSided, Crawling, Pipe, EffectAerea, Ladders,
        ZigZag, Single,
    }
    private bool Test;
    public int index;
    public int segmentLength;
    public bool hasBridge;
    public bool hasCaveBarrier;
    public bool hasCeilSpikes;
    public bool hasElevator;
    public bool HasHurdle;

    public enum ZoneType
    {
        Dropper, FlyerTop, FlyerBottom, ChaserTop, Ceiling, PathTop, PathBottom
    }

    private struct ZoneDefinition
    {
        public ZoneType type;
        public SpawnRange range;

        public ZoneDefinition(ZoneType type, SpawnRange range)
        {
            this.type = type;
            this.range = range;
        }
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

            new ZoneDefinition(ZoneType.PathBottom, pathZone_bottom),
            new ZoneDefinition(ZoneType.PathBottom, pathZone_bottomLeft),
            new ZoneDefinition(ZoneType.PathBottom, pathZone_bottomRight),

            new ZoneDefinition(ZoneType.PathTop, pathZone_top),
            new ZoneDefinition(ZoneType.PathTop, pathZone_topLeft),
            new ZoneDefinition(ZoneType.PathTop, pathZone_topRight),
        };
    }


    public Biom currentBiom;
    public bool isExit;
    public Location location;
    public CavePattern cavePattern;
    public SeamFeature seamFeature;
    public PlattformPattern plattformPattern;
    private (SpawnerType, Vector2)[] spawner;
    public bool hasCave;
    private static float PATH_HEIGHT = 0.075f;
    private static float TASKMENU_PADDING = 3.00f;
    private const float INDEX_CORRECTION = 1.00f;

    public GameObject gO_Caves;

    public (SpawnerType, Vector2)[] GetSpawner()
    {
        return spawner;
    }
    public void AddSpawner(SpawnerType type, Vector2 vector)
    {
        List<(SpawnerType, Vector2)> newList;
        if (spawner == null) spawner = new (SpawnerType, Vector2)[0];
        if (spawner.Length > 0)
        {
            newList = spawner.ToList();
        }
        else
        {
            newList = new List<(SpawnerType, Vector2)>();
        }
        (SpawnerType, Vector2) newCouple = (type, vector);
        newList.Add(newCouple);
        spawner = newList.ToArray();
    }

    public void DrawCave()
    {
        Test = GameManager.Instance.GetTest();
        if (Test) currentBiom = Biom.forrest;
        if (cavePattern == CavePattern.Traffic) currentBiom = Biom.street;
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
    }

    private void DrawSeamFeature()
    {
        switch (seamFeature)
        {
            case SeamFeature.None:
                return;
            case SeamFeature.CaveEntrance:
                DrawCaveEntrance();
                return;
            case SeamFeature.CaveEdgeCover:
                DrawCaveEdgeCover();
                return;
            case SeamFeature.CaveExit:
                DrawCaveExits();
                return;
        }
    }
    private void DrawCaveEntrance()
    {
        float screenWidth = SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_Entrance = SeededRandom.GetRandomEntrance("Prefabs/CaveEntrance", 0.325f, "EdgeCoverCave");
        gO_Entrance.name = "Entrance";

        CaveCheckpoint caveCheckpoint = gO_Entrance.AddComponent<CaveCheckpoint>();
        caveCheckpoint.checkpointIndex = index;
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
        CaveCheckpoint caveCheckpoint = gO_EdgeCover.AddComponent<CaveCheckpoint>();
        caveCheckpoint.checkpointIndex = index;
        gO_EdgeCover.transform.SetParent(transform);

        SpriteRenderer spriteRenderer = gO_EdgeCover.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            float spriteHeight = 1.35f * spriteRenderer.bounds.size.y;
            float newYPosition = -screenHeight + (spriteHeight / 2.0f);
            gO_EdgeCover.transform.localPosition = new Vector3(-screenWidth, newYPosition, 0.00f);
        }
        else
        {
            Debug.LogError("No SpriteRenderer found on EdgeCoverCave");
        }

        gO_EdgeCover.transform.localScale = new Vector3(4.0f * gO_EdgeCover.transform.localScale.x, 1.35f * gO_EdgeCover.transform.localScale.y, 1.00f);
    }

    private void DrawCaveExits()
    {
        float screenWidth = SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject gO_Entrance = SeededRandom.GetRandomEntrance("Prefabs/CaveEntrance", 0.325f, "EdgeCoverCave");
        gO_Entrance.name = "Exit";

        CaveCheckpoint caveCheckpoint = gO_Entrance.AddComponent<CaveCheckpoint>();
        caveCheckpoint.checkpointIndex = index;
        gO_Entrance.transform.SetParent(transform);

        gO_Entrance.transform.localPosition = new Vector3(-screenWidth, -0.4f * screenHeight, 0.00f);
        gO_Entrance.transform.localScale = new Vector3(-0.7f * gO_Entrance.transform.localScale.x, gO_Entrance.transform.localScale.y, 1.00f);
    }
    private void DrawPath(Biom biom, bool onCaveTop)
    {
        string pathPath = biomePaths[biom];
        float positionY = onCaveTop ? LevelGenerator.TOP_PATH_HEIGHT : LevelGenerator.BOTTOM_PATH_HEIGHT;

        GameObject pathPrefab = Resources.Load<GameObject>(pathPath);

        if (pathPrefab == null)
        {
            Debug.LogError("Prefab 'Path_Dirt' not found in Resources folder: " + pathPath);
            return;
        }

        GameObject newPath = Instantiate(pathPrefab);
        Renderer renderer = newPath.GetComponent<Renderer>();

        if (renderer == null)
        {
            Debug.LogError("Renderer not found on the path prefab, cannot get dimensions.");
            return;
        }
        float screenWidth = 2f * SpriteManager.GetScreenSize().x;
        float screenHeight = 0.25f * SpriteManager.GetScreenSize().y;

        float pathWidth = renderer.bounds.size.x;
        float pathHeight = renderer.bounds.size.y;

        float scaleX = screenWidth / pathWidth;
        float scaleY = screenHeight / pathHeight;

        newPath.transform.SetParent(transform);
        newPath.transform.localPosition = new Vector3(0.0f, positionY, -9.0f);
        newPath.transform.localScale = new Vector3(scaleX, scaleY, 1f);
    }

    private Vector3 CalculateExitPosition(int index)
    {
        Vector3 screenSize = SpriteManager.GetScreenSize();
        float xPos = ((index + INDEX_CORRECTION) * 2 * screenSize.x) - screenSize.x;
        return new Vector3(xPos, -10.0f, -9.0f);
    }

    private Vector3 CalculateCheckpointPosition(int index)
    {
        Vector3 screenSize = SpriteManager.GetScreenSize();
        float xPos = ((index + INDEX_CORRECTION) * 2 * screenSize.x) - screenSize.x;
        return new Vector3(xPos, -10.0f, -9.0f);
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

        // Load cave material
        Material caveMat = Resources.Load<Material>("2D_Material/InsideCave");
        if (caveMat == null)
        {
            Debug.LogError("InsideCave.mat not found in Ressources 2D_Material/");
            return;
        }

        // Assign material to sprite
        SpriteManager.AddMaterialToSprite(gO_CaveBackground, caveMat);
    }

    private void DrawPlainsAndCaveExits(Caves[] caves)
    {
        for (int i = 0; i < caves.Length; i++)
        {
            Caves cave = caves[i];
            if (cave.seamFeature == SeamFeature.CaveExit)
            {
                GameObject exitMarker = new GameObject("Exit_" + i);
                CaveCheckpoint caveCheckpoint = exitMarker.AddComponent<CaveCheckpoint>();

                exitMarker.transform.position = CalculateExitPosition(i);
                exitMarker.AddComponent<BoxCollider2D>().isTrigger = true;
                exitMarker.AddComponent<CaveCheckpoint>();
            }
            else
            {
                GameObject invisibleCheckpoint = new GameObject("InvisibleCheckpoint_" + i);
                CaveCheckpoint caveCheckpoint = invisibleCheckpoint.AddComponent<CaveCheckpoint>();

                invisibleCheckpoint.transform.position = CalculateCheckpointPosition(i);
                invisibleCheckpoint.AddComponent<BoxCollider2D>().isTrigger = true;
                invisibleCheckpoint.AddComponent<CaveCheckpoint>();
            }
        }
    }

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

#if UNITY_EDITOR

    private void OnDrawGizmosSelected()
    {
        var zones = GetAllZones();

        foreach (var zone in zones)
        {
            if (IsZoneAllowed(zone.type))
            {
                DrawSpawnZone(zone.range);
            }
        }
    }

    private void DrawSpawnZone(SpawnRange zone)
    {
        Gizmos.color = zone.gizmoColor;

        float minX = Mathf.Min(zone.xRange.x, zone.xRange.y);
        float maxX = Mathf.Max(zone.xRange.x, zone.xRange.y);
        float minY = Mathf.Min(zone.yRange.x, zone.yRange.y);
        float maxY = Mathf.Max(zone.yRange.x, zone.yRange.y);

        Vector2 bottomLeft = new Vector2(minX, minY);
        Vector2 topRight   = new Vector2(maxX, maxY);

        Vector3 bl = transform.TransformPoint(bottomLeft);
        Vector3 br = transform.TransformPoint(new Vector2(maxX, minY));
        Vector3 tl = transform.TransformPoint(new Vector2(minX, maxY));
        Vector3 tr = transform.TransformPoint(topRight);

        Gizmos.DrawLine(bl, br);
        Gizmos.DrawLine(br, tr);
        Gizmos.DrawLine(tr, tl);
        Gizmos.DrawLine(tl, bl);
    }

#endif

    private float GetZoneSpawnChance(ZoneType type)
    {
        if (hasCave)
        {
            // SPLIT SCREEN (cave + hilltop)
            switch (type)
            {
                case ZoneType.Ceiling: return 0.6f;
                case ZoneType.PathBottom: return 1.0f;
                case ZoneType.PathTop: return 0.8f;
                case ZoneType.Dropper: return 0.5f;
                case ZoneType.FlyerTop: return 0.7f;
                case ZoneType.ChaserTop: return 0.4f;
                case ZoneType.FlyerBottom: return 0f;   // disabled
            }
        }
        else
        {
            // VALLEY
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

    private List<ZonePattern> GetHilltopPatterns()
    {
        return new List<ZonePattern>
    {
        new ZonePattern("Hill_PathSides", 0.13f, ZoneGroup.PathTopCenter, ZoneGroup.PathTopSides),
        new ZonePattern("Hill_Dropper", 0.15f, ZoneGroup.PathTopCenter, ZoneGroup.Dropper),
        new ZonePattern("Hill_Chaser", 0.15f, ZoneGroup.PathTopCenter, ZoneGroup.ChaserTop),
        new ZonePattern("Hill_FlyerTop", 0.15f, ZoneGroup.PathTopCenter, ZoneGroup.FlyerTop),
        new ZonePattern("Hill_Sides_Dropper", 0.12f, ZoneGroup.PathTopCenter, ZoneGroup.PathTopSides, ZoneGroup.Dropper),
        new ZonePattern("Hill_Sides_Flyer", 0.12f, ZoneGroup.PathTopCenter, ZoneGroup.PathTopSides, ZoneGroup.FlyerTop),
    };
    }

    private List<ZonePattern> GetCavePatterns()
    {
        return new List<ZonePattern>
    {
        new ZonePattern("Cave_Path", 0.25f, ZoneGroup.PathBottomCenter),
        new ZonePattern("Cave_PathSides", 0.2f, ZoneGroup.PathBottomSides),
        new ZonePattern("Cave_Ceiling", 0.2f, ZoneGroup.Ceiling),
        new ZonePattern("Cave_Ceiling_PathSides", 0.15f, ZoneGroup.Ceiling, ZoneGroup.PathBottomSides),
    };
    }

    private List<ZonePattern> GetValleyPatterns()
    {
        return new List<ZonePattern>
    {
        new ZonePattern("Valley_Path", 0.13f, ZoneGroup.PathBottomCenter),
        new ZonePattern("Valley_Flyers", 0.1f, ZoneGroup.PathBottomCenter, ZoneGroup.FlyerBottom, ZoneGroup.FlyerTop),
        new ZonePattern("Valley_Chaser", 0.12f, ZoneGroup.PathBottomCenter, ZoneGroup.ChaserTop),
        new ZonePattern("Valley_Sides", 0.13f, ZoneGroup.PathBottomCenter, ZoneGroup.PathBottomSides),
        new ZonePattern("Valley_Sides_FlyerTop", 0.12f, ZoneGroup.PathBottomCenter, ZoneGroup.PathBottomSides, ZoneGroup.FlyerTop),
        new ZonePattern("Valley_Sides_FlyerBottom", 0.12f, ZoneGroup.PathBottomCenter, ZoneGroup.PathBottomSides, ZoneGroup.FlyerBottom),
        new ZonePattern("Valley_Sides_Chaser", 0.12f, ZoneGroup.PathBottomCenter, ZoneGroup.PathBottomSides, ZoneGroup.ChaserTop),
        new ZonePattern("Valley_AllAir", 0.08f, ZoneGroup.ChaserTop, ZoneGroup.FlyerTop, ZoneGroup.FlyerBottom),
        new ZonePattern("Valley_Air_Sides", 0.08f, ZoneGroup.ChaserTop, ZoneGroup.FlyerTop, ZoneGroup.PathBottomSides),
        new ZonePattern("Valley_OnlySides", 0.05f, ZoneGroup.PathBottomSides),
    };
    }

    private bool IsZoneAllowed(ZoneType type)
    {
        if (!hasCave)
            return IsValleyZoneAllowed(type);

        // if cave exists you decide which half is active
        if (selectedCave != 0) // crude but fine for closed system
            return IsCaveZoneAllowed(type);

        return IsHilltopZoneAllowed(type);
    }

    private bool IsValleyZoneAllowed(ZoneType type)
    {
        switch (selectedValley)
        {
            case ValleyPattern.Path:
                return type == ZoneType.PathBottom;

            case ValleyPattern.Flyers:
                return type == ZoneType.PathBottom
                    || type == ZoneType.FlyerBottom
                    || type == ZoneType.FlyerTop;

            case ValleyPattern.Chaser:
                return type == ZoneType.PathBottom
                    || type == ZoneType.ChaserTop;

            case ValleyPattern.Sides:
                return type == ZoneType.PathBottom
                    || type == ZoneType.PathBottom;

            case ValleyPattern.OnlySides:
                return type == ZoneType.PathBottom;

            case ValleyPattern.AllAir:
                return type == ZoneType.ChaserTop
                    || type == ZoneType.FlyerTop
                    || type == ZoneType.FlyerBottom;

            // continue rest…

            default:
                return false;
        }
    }


    private void SelectPattern()
    {
        if (hasCave)
        {
            if (Random.value > 0.5f)
                selectedHilltop = PickHilltopPattern();
            else
                selectedCave = PickCavePattern();
        }
        else
        {
            selectedValley = PickValleyPattern();
        }
    }


    private enum HilltopPattern
    {
        PathSides,
        Dropper,
        Chaser,
        FlyerTop,
        SidesDropper,
        SidesFlyerTop
    }

    private enum CavePatternInternal
    {
        Path,
        PathSides,
        Ceiling,
        CeilingPathSides
    }

    private enum ValleyPattern
    {
        Path,
        Flyers,
        Chaser,
        Sides,
        SidesFlyerTop,
        SidesFlyerBottom,
        SidesChaser,
        AllAir,
        AirSides,
        OnlySides
    }


}

*/
