using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Sidecroller : MonoBehaviour
{
    [HideInInspector] public bool Test;

    public Transform Transform_Start;
    public Transform Transform_End;
    public GameObject gO_Player;
    public Transform SpawnLeft;
    public Transform SpawnRight;
    public Sprite CavePath_Bottom;
    public Sprite CavePath_Top;
    private float TopPathHeight;
    private float BottomPathHeight;
    private Material BackgroundMaterial;
    private Material MiddlegroundMaterial;
    public Location StartLocation;
    public Location EndLocation;
    public int ScreensInLevel = 10;
    public GameObject gO_Caves;
    public Material CaveMaterial;
    public GameObject gO_Screens;
    public GameObject gO_CameraBoundary_left;
    public GameObject gO_CameraBoundary_right;
    private Vector3 ScreenSize;

    public GameObject Encounter;

    public float parallaxMidground = 1f;

    public float GetParallaxMidground()
    {
        return parallaxMidground;
    }

    public void SetParallaxSpeedMidground(float value)
    {
        parallaxMidground = value;
    }


    public void Awake()
    {
        Test = GameManager.Instance.GetTest();
    }
    public void DrawLevel(GameObject[] caves)
    {
        if (caves == null || caves.Length == 0)
        {
            Debug.LogWarning("Sidecroller.DrawLevel called with empty or null caves array.");
            return;
        }

        for (int i = 0; i < caves.Length; i++)
        {
            if (caves[i] == null) continue;

            Caves cave = caves[i].GetComponent<Caves>();
            if (cave != null)
            {
                cave.InitializeIndex(i, caves.Length);
            }
        }

        TopPathHeight = LevelGenerator.TOP_PATH_HEIGHT + 0.5f;
        BottomPathHeight = LevelGenerator.BOTTOM_PATH_HEIGHT + 0.5f;
        DrawStaticObstacles(caves);
        DrawDynamicObstacles(caves);
        SpawnPlayer(caves);
        if (MiniMapUpdater.Instance != null)
            MiniMapUpdater.Instance.InitializeMinimap();
    }
    private void DrawStaticObstacles(GameObject[] caves)
    {

        for (int i = 0; i < caves.Length; i++)
        {
            if (caves[i] == null)
            {
                Debug.LogWarning($"Skip static obstacle draw for null cave at index {i}.");
                continue;
            }

            Caves cave = caves[i].GetComponent<Caves>();
            if (cave == null)
            {
                Debug.LogWarning($"Skip static obstacle draw for object without Caves component at index {i}.");
                continue;
            }


            Debug.Log(i + ")" + " ==>  " + cave.cavePattern + "    has cave :" + cave.hasCave + " has cave wall:" + cave.hasCaveBarrier);

            if (Test)
            {
                if (cave.cavePattern != Caves.CavePattern.BorderControl)
                {
                    // cave.cavePattern = Caves.CavePattern.Pits;
                }
            }
            if (cave.hasCaveBarrier && cave.cavePattern != Caves.CavePattern.Pits) DrawCaveHurdles(cave);

            switch (cave.cavePattern)
            {
                case Caves.CavePattern.BorderControl:
                    if (cave.index == 0) DrawStart(cave);
                    else DrawExit(cave);
                    break;
                case Caves.CavePattern.Mire:
                    switch (SeededRandom.GetRandomIntInRange(0, 3))
                    {
                        case 0:
                            DrawQuicksand(cave);
                            break;
                        case 1:
                            DrawRideLake(cave);
                            break;
                        case 2:
                            DrawStepsones(cave);
                            break;
                    }
                    break;
                case Caves.CavePattern.Pits:
                    DrawPits(cave);
                    break;
            }

            // Spawn additional hazards from factory
            PlatformType platform = cave.hasCave ? PlatformType.Cave : (cave.cavePattern == Caves.CavePattern.Platforms ? PlatformType.Hilltop : PlatformType.Valley);
            TimeOfDay time = (TimeManager.CurrentDayTime == DayTime.Night || TimeManager.CurrentDayTime == DayTime.Sunset || TimeManager.CurrentDayTime == DayTime.Evening)
                ? TimeOfDay.Night : TimeOfDay.Day;

            if (HazardFactory.Instance == null)
            {
                Debug.LogWarning("HazardFactory.Instance is null; skipping hazard spawning.");
                continue;
            }

            List<HazardData> available = HazardFactory.Instance.GetAvailableHazards(platform, time);
            if (available == null || available.Count == 0)
            {
                continue;
            }

            HazardData selected = available[SeededRandom.GetRandomIntInRange(0, available.Count - 1)];
            Vector3 spawnPos = cave.transform.position + new Vector3(0, cave.hasCave ? TopPathHeight : BottomPathHeight, 0);
            GameObject hazard = HazardFactory.Instance.SpawnHazard(selected, spawnPos);
            if (hazard != null)
            {
                hazard.transform.SetParent(cave.transform);
                SpriteRenderer sr = hazard.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sortingLayerName = "Enemys_Back";
                    sr.sortingOrder = 750;
                }
            }
        }
    }

    #region MIRE

    private void DrawQuicksand(Caves cave)
    {
        int index = cave.index;
        GameObject gO_Quick = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Quicksand"));
        string name = "Quicksand:" + index;
        // Reassign tag and layer
        gO_Quick.tag = "Pond";                    // Tag assigned in prefab
        gO_Quick.layer = LayerMask.NameToLayer("Water"); // Layer assigned in prefab
        gO_Quick.name = name;
        gO_Quick.transform.SetParent(cave.transform);
        SpriteRenderer renderer = gO_Quick.GetComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Back";
        renderer.sortingOrder = 750;
        float height = cave.hasCave ? TopPathHeight : BottomPathHeight;
        gO_Quick.transform.localPosition = new Vector3(0f, height, -10.00f);
        float randy = SeededRandom.GetRandomFloat();
        if (randy < 0.1)
        {
            DrawLiana(cave);
        }
    }
    private void DrawStepsones(Caves cave)
    {
        int index = cave.index;
        GameObject gO_Lake = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Lake"));
        string name = "Stepstone Lake:" + index;
        gO_Lake.tag = "Pond";                    // Tag assigned in prefab
        gO_Lake.layer = LayerMask.NameToLayer("Water"); // Layer assigned in prefab
        gO_Lake.name = name;
        gO_Lake.transform.SetParent(cave.transform);
        SpriteRenderer renderer = gO_Lake.GetComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Back";
        renderer.sortingOrder = 750;
        float height = (cave.hasCave) ? TopPathHeight : BottomPathHeight;
        gO_Lake.transform.localPosition = new Vector3(0f, height, -10.00f);
        if (cave.hasCave)
        {
            float randy = SeededRandom.GetRandomFloat();
            if (randy < 0.15) DrawLiana(cave);
        }
        Stepstones2 stepstoneScript = gO_Lake.GetComponent<Stepstones2>();
        stepstoneScript.screenIndex = cave.index;
        Vector3[] spawners = stepstoneScript.RandomizeAndTrackSkipped();
        if (spawners.Length > 0)
        {
            foreach (Vector3 vec in spawners)
            {
                Vector3 vec2 = new Vector2(vec.x, vec.y);
                cave.AddSpawner(Caves.SpawnerType.Stepstone, vec2);
            }
        }
    }
    private void DrawRideLake(Caves cave)
    {
        int index = cave.index;
        GameObject gO_Lake = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/RideLake"));
        string name = "Ride Lake:" + index;
        gO_Lake.tag = "Pond";                    // Tag assigned in prefab
        gO_Lake.layer = LayerMask.NameToLayer("Water"); // Layer assigned in prefab
        gO_Lake.name = name;
        gO_Lake.transform.SetParent(cave.transform);
        SpriteRenderer renderer = gO_Lake.GetComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Back";
        renderer.sortingOrder = 750;
        float height = (cave.hasCave) ? TopPathHeight : BottomPathHeight;
        gO_Lake.transform.localPosition = new Vector3(0f, height, -10.00f);
        if (cave.hasCave)
        {
            float randy = SeededRandom.GetRandomFloat();
            if (randy < 0.4) DrawLiana(cave);
            if (randy > 0.3)
            {
                cave.AddSpawner(Caves.SpawnerType.Ride, gO_Lake.transform.localPosition);
            }
        }
        else
        {
            cave.AddSpawner(Caves.SpawnerType.Ride, gO_Lake.transform.localPosition);
        }
    }
    private void DrawLiana(Caves cave)
    {
        int index = cave.index;
        GameObject gO_Liana = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Liana"));
        string name = "Liana:" + index;
        gO_Liana.name = name;
        gO_Liana.transform.SetParent(cave.transform);
        SpriteRenderer renderer = gO_Liana.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        renderer.sortingLayerName = "Enemys_Back";
        renderer.sortingOrder = 750;
        gO_Liana.transform.localPosition = new Vector3(0f, SpriteManager.GetScreenSize().y, -10.00f);
    }
    #endregion
    private void DrawDynamicObstacles(GameObject[] level)
    {
        if (level == null || level.Length == 0)
            return;

        for (int i = 0; i < level.Length; i++)
        {
            if (level[i] == null)
            {
                Debug.LogWarning($"Skip dynamic obstacle draw for null cave at index {i}.");
                continue;
            }

            Caves cave = level[i].GetComponent<Caves>();
            if (cave == null)
            {
                Debug.LogWarning($"Skip dynamic obstacle draw for object without Caves component at index {i}.");
                continue;
            }

            (Caves.SpawnerType, Vector2)[] spawners = cave.GetSpawner();
            if (spawners == null) continue;
            for (int j = 0; j < spawners.Length; j++)
            {
                (Caves.SpawnerType spawnerType, Vector2 position) = spawners[j];
                switch (spawnerType)
                {
                    case Caves.SpawnerType.Stepstone:
                        Debug.Log(" Draw a Stepstone for cave: " + cave.index + " at position: " + position);
                        break;
                    case Caves.SpawnerType.Ride:
                        Debug.Log(" Draw a Ride for cave: " + cave.index + " at position: " + position);
                        break;
                }
            }
        }
    }

    private void SpawnPlayer(GameObject[] caves)
    {
        gO_Caves.transform.position = new Vector3(0.0f, gO_Caves.transform.position.y, gO_Caves.transform.position.z);
        bool startLeft = true;
        startLeft = StartLocation.name.CompareTo(EndLocation.name) > 0;

        float distanceCaves = caves.Length > 1 ? caves[1].transform.position.x - caves[0].transform.position.x : 0f;
        if (distanceCaves < 1f)
        {
            Debug.LogError("Cave distance is zero! This may cause division errors.");
            return;
        }

        float totalLengthAllCaves = caves.Length * distanceCaves;
        float totalLengthAllScreens = ScreensInLevel * distanceCaves;
        float BackGroundOffset = totalLengthAllCaves - totalLengthAllScreens;


        Rigidbody2D rb = gO_Player.GetComponent<Rigidbody2D>();
        rb.isKinematic = true;

        if (startLeft)
        {
            rb.transform.position = new Vector3(20f, 10f, 0f);
        }
        else
        {
            gO_Screens.transform.localPosition = new Vector3(BackGroundOffset, 0f, 0f);
            rb.transform.position = new Vector3((ParallaxHandler.Instance.GetSlowSpeed() * totalLengthAllCaves) - 20f, 10f, 0f);
        }

        rb.isKinematic = false;

        gO_Player.SetActive(true);
        Camera.main.GetComponent<CameraHandler>().MoveManualCenter();
    }


    private void DrawPits(Caves cave)
    {
        if (!cave.hasCave) return;

        int count = SeededRandom.GetRandomIntInRange(1, 4);

        if (cave.hasElevator)
        {
            // do something
        }
        if (cave.hasCaveBarrier)
        {
            // do more Stuff
        }


        for (int i = 0; i < count; i++)
        {
            float fraction = (i + 1f) / (count + 1f);
            float posX = (-0.5f * SpriteManager.GetScreenSize().x) + (fraction * SpriteManager.GetScreenSize().x);
            GameObject gO_Pit = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Pits"));
            gO_Pit.name = "Pit" + cave.index + "_" + (i + 1) + "/" + count;
            gO_Pit.transform.SetParent(cave.transform);
            SpriteRenderer renderer = gO_Pit.GetComponent<SpriteRenderer>();
            renderer.sortingLayerName = "Path_Main";
            renderer.sortingOrder = 751;
            gO_Pit.transform.localPosition = new Vector3(2f * posX, TopPathHeight, -10.00f);
        }
    }

    private void DrawPlattformPattern(Caves cave, int index)
    {
        int segments = 6;  // into how many Segments the Vector is Split
        int density = 2;   // How many Plattform for a Vector

        List<Vector2> startPoints = new List<Vector2>();
        List<Vector2> endPoints = new List<Vector2>();

        float randy = Random.Range(0.00f, 1.00f);
        bool direction;

        switch (cave.plattformPattern)
        {
            case Caves.PlattformPattern.Staircase:
                density = 4;
                segments = 6;
                direction = (Random.Range(0.00f, 1.00f) > 0.50);
                startPoints.Add((direction) ? GetRandomPointInCell(3, 1) : GetRandomPointInCell(3, 4));
                endPoints.Add((direction) ? GetRandomPointInCell(3, 4) : GetRandomPointInCell(3, 1));
                break;
            case Caves.PlattformPattern.Scattered:
                density = 2;
                segments = 6;
                startPoints.Add(GetRandomPointInCell(1, 2));
                startPoints.Add(GetRandomPointInCell(4, 1));
                endPoints.Add(GetRandomPointInCell(2, 4));
                endPoints.Add(GetRandomPointInCell(3, 3));
                break;
            case Caves.PlattformPattern.Destructable:
                density = 5;
                segments = 6;
                startPoints.Add(GetRandomPointInCell(1, 1));
                startPoints.Add(GetRandomPointInCell(2, 1));
                startPoints.Add(GetRandomPointInCell(3, 1));
                endPoints.Add(GetRandomPointInCell(1, 4));
                endPoints.Add(GetRandomPointInCell(2, 4));
                endPoints.Add(GetRandomPointInCell(3, 4));
                break;
            case Caves.PlattformPattern.ZigZag:
                density = 3;
                segments = 5;
                direction = (Random.Range(0.00f, 1.00f) > 0.50);
                startPoints.Add((direction) ? GetRandomPointInCell(3, 1) : GetRandomPointInCell(3, 4));
                startPoints.Add((direction) ? GetRandomPointInCell(2, 4) : GetRandomPointInCell(2, 1));
                startPoints.Add((direction) ? GetRandomPointInCell(1, 1) : GetRandomPointInCell(1, 4));
                endPoints.Add((direction) ? GetRandomPointInCell(3, 4) : GetRandomPointInCell(3, 1));
                endPoints.Add((direction) ? GetRandomPointInCell(2, 1) : GetRandomPointInCell(2, 4));
                endPoints.Add((direction) ? GetRandomPointInCell(1, 4) : GetRandomPointInCell(3, 1));
                break;
            case Caves.PlattformPattern.Single:
                density = 2;
                segments = 4;
                startPoints.Add(GetRandomPointInCell(3, 1));
                endPoints.Add(GetRandomPointInCell(3, 4));
                break;
        }

        for (int i = 0; i < startPoints.Count; i++)
        {
            Vector2[] vectors = GeneratePointsOnLine(startPoints[i], endPoints[i], density, segments);
            foreach (Vector2 point in vectors)
            {
                GameObject gO_platform = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/PlattformPattern"));
                gO_platform.name = "-- (plain) Plattforms: /" + i;
                gO_platform.transform.position = new Vector3(2.00f * ScreenSize.x * (i + 1) + point.x, point.y, -10.00f);
                gO_platform.transform.SetParent(gO_Caves.transform);
            }
        }

    }

    private Vector2 GetRandomPointInCell(int row, int col)
    {
        float x = (row == 1 || row == 4) ? Random.Range(0.7f * ScreenSize.x, 0.85f * ScreenSize.x) : Random.Range(0.25f * ScreenSize.x, 0.65f * ScreenSize.x);
        if (row < 3) x *= -1;

        float y = 0.00f;
        if (col == 4) y = -0.85f * ScreenSize.y;
        if (col == 3) y = Random.Range(0.00f, -0.55f * ScreenSize.y);
        if (col == 2) y = Random.Range(0.00f, 0.40f * ScreenSize.y);
        if (col == 1) y = Random.Range(0.55f, 0.85f * ScreenSize.y);

        return new Vector2(x, y);
    }

    private Vector2[] GeneratePointsOnLine(Vector2 start, Vector2 end, int density, int segments)
    {
        Vector2[] allPoints = new Vector2[segments];

        for (int i = 0; i < segments; i++)
        {
            float t = (float)i / (segments - 1);
            allPoints[i] = Vector2.Lerp(start, end, t);
        }
        List<int> indices = new List<int>();
        for (int i = 0; i < segments; i++)
        {
            indices.Add(i);
        }
        Shuffle(indices);
        Vector2[] points = new Vector2[density];
        for (int i = 0; i < density; i++)
        {
            points[i] = allPoints[indices[i]];
        }
        return points;
    }
    private void Shuffle(List<int> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            int value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
    private void DrawBossArena(Caves cave, int index)
    {

        GameObject gO_Boss = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/BossArena"));
        gO_Boss.name = "-- (plain) Boss Arena:" + index;
        gO_Boss.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1), 0.00f, -10.00f);
        gO_Boss.transform.SetParent(gO_Caves.transform);

        bool direction = false;
        int density = 2;
        int segments = 4;
        List<Vector2> startPoints = new List<Vector2>();
        List<Vector2> endPoints = new List<Vector2>();

        string platformFolder = "Prefabs/Obstacles/PlattformPattern";

        int randy = Random.Range(1, 4);
        switch (randy)
        {
            case 1:
                density = 5;
                segments = 6;
                startPoints.Add(GetRandomPointInCell(4, 4));
                endPoints.Add(GetRandomPointInCell(4, 1));

                break;
            case 2:
                density = 3;
                segments = 4;
                direction = (Random.Range(0.00f, 1.00f) > 0.50);

                startPoints.Add((direction) ? GetRandomPointInCell(3, 1) : GetRandomPointInCell(4, 4));
                startPoints.Add((direction) ? GetRandomPointInCell(4, 1) : GetRandomPointInCell(3, 4));

                endPoints.Add((direction) ? GetRandomPointInCell(1, 2) : GetRandomPointInCell(3, 3));
                endPoints.Add((direction) ? GetRandomPointInCell(2, 2) : GetRandomPointInCell(1, 3));
                break;
            case 3:
                density = 3;
                segments = 4;
                direction = (Random.Range(0.00f, 1.00f) > 0.50);

                startPoints.Add((direction) ? GetRandomPointInCell(3, 1) : GetRandomPointInCell(3, 4));
                startPoints.Add((direction) ? GetRandomPointInCell(2, 4) : GetRandomPointInCell(2, 1));

                endPoints.Add((direction) ? GetRandomPointInCell(3, 4) : GetRandomPointInCell(3, 1));
                endPoints.Add((direction) ? GetRandomPointInCell(2, 1) : GetRandomPointInCell(2, 4));

                platformFolder = "Prefabs/Obstacles/PlattformPattern/OneSided";
                break;
        }
        for (int i = 0; i < startPoints.Count; i++)
        {
            Vector2[] vectors = GeneratePointsOnLine(startPoints[i], endPoints[i], density, segments);
            foreach (Vector2 point in vectors)
            {
                GameObject gO_platform = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/PlattformPattern"));
                gO_platform.name = "-- (plain) Plattforms:" + index + "/" + i;
                gO_platform.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1) + point.x, point.y, -10.00f);
                gO_platform.transform.SetParent(gO_Caves.transform);
            }
        }
    }
    private void DrawTraffic(Caves cave, int index)
    {
        if (cave.hasCave) return;

        GameObject gO_Traffic = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Traffic"));
        gO_Traffic.name = "-- (plain) Traffic:" + index;
        gO_Traffic.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1), TopPathHeight, -10.00f);
        gO_Traffic.transform.SetParent(gO_Caves.transform);
    }
    private void DrawElevator(Caves cave, int index)
    {
        if (cave.hasCave) return;

        GameObject gO_Elevator = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Elevator"));
        gO_Elevator.name = "-- (cave) Elevator:" + index;
        gO_Elevator.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1), TopPathHeight, -10.00f);
        gO_Elevator.transform.SetParent(gO_Caves.transform);
    }

    private void DrawCaveHurdles(Caves cave)
    {
        int index = cave.index;
        GameObject gO_Wall = Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/CaveWalls"));
        gO_Wall.name = "CaveWall:" + index;
        float randomWidth = SeededRandom.GetRandomFloatInRange(-0.5f, 0.5f) * SpriteManager.GetScreenSize().x;
        gO_Wall.transform.SetParent(cave.transform);
        gO_Wall.transform.localScale = new Vector3(0.75f, 0.70f, 1f);
        gO_Wall.transform.localPosition = new Vector3(randomWidth, BottomPathHeight, -10.00f);
    }
    private void DrawWall(Caves cave, int index)
    {
        GameObject gO_Wall = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Walls"));
        string name = (cave.hasCave) ? "-- (cave) Wall:" + index : "-- (plain) Walls:" + index;
        gO_Wall.name = name;
        float randomWidth = Random.Range(-0.5f * ScreenSize.x, 0.5f * ScreenSize.x);
        float height = (cave.hasCave) ? TopPathHeight : BottomPathHeight;
        gO_Wall.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1) + randomWidth, height + 2.50f, -10.00f);
        gO_Wall.transform.SetParent(gO_Caves.transform);
    }

    private void DrawSmog(Caves cave, int index)
    {
        GameObject gO_Smog = GameObject.Instantiate(SeededRandom.GetRandomPrefab("Prefabs/Obstacles/Smog"));
        string name = (cave.hasCave) ? "-- (cave) Smog:" + index : "-- (plain) Smog:" + index;
        gO_Smog.name = name;
        SmogObstacleListener obstacleListener = gO_Smog.AddComponent<SmogObstacleListener>();
        obstacleListener.obstacleIndex = index;

        float randomWidth = Random.Range(-0.5f * ScreenSize.x, 0.5f * ScreenSize.x);
        float height = (cave.hasCave) ? TopPathHeight : BottomPathHeight;
        if (!cave.hasCave && Random.Range(0.00f, 1.00f) > 0.50f)
        {
            height = Random.Range(-0.15f * ScreenSize.y, 0.65f * ScreenSize.y);
        }
        gO_Smog.transform.position = new Vector3(2.00f * ScreenSize.x * (index + 1) + randomWidth, height + 2.45f, -10.00f);
        gO_Smog.transform.SetParent(gO_Caves.transform);
    }
    private void DrawExit(Caves cave)
    {
        Transform_End.SetParent(cave.transform, false);
        float height = (cave.hasCave) ? 6.65f : -7.50f;
        Transform_End.localPosition = new Vector3(10.00f, height, 0.00f);
        GameObject wall = Transform_End.Find("Wall").gameObject;
        SetChildrenActive(Transform_End.gameObject);
        wall.SetActive(cave.hasCave);
        MiniMapUpdater.Instance.SetEndPoint(Transform_End.position.x);
    }

    private void DrawStart(Caves cave)
    {
        Transform_Start.SetParent(cave.transform, true);
        float height = (cave.hasCave) ? 6.65f : -7.50f;
        Transform_Start.position = new Vector3(-10.00f, height, 0.00f);
        GameObject wall = Transform_Start.Find("Wall").gameObject;
        SetChildrenActive(Transform_Start.gameObject);
        wall.SetActive(cave.hasCave);
        MiniMapUpdater.Instance.SetStartPoint(Transform_Start.position.x);
    }

    private void SetChildrenActive(GameObject obj)
    {
        obj.SetActive(true);

        foreach (Transform child in obj.transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    private void CreateMainObstacles(Caves[] caves, int index)
    {
        for (int i = 0; i < caves.Length; i++)
        {
            Caves cave = caves[i];
            if (i == 0 || i == caves.Length - 1)
            {
                cave.cavePattern = (cave.hasCave) ? Caves.CavePattern.Pits : Caves.CavePattern.None;
                // cave.plainObstacles = LevelGenerator.LevelScreen.MainObstacles.None;
                // cave.hasMinorObstacles = true;
                continue;
            }
            if (cave.hasCave) CreatePlateauObstacles(cave, i);
            if (!cave.hasCave) CreatePlainObstacles(caves, i);
        }
    }
    private void CreatePlainObstacles(Caves[] caves, int index)
    {
        Caves cave = caves[index];
        if (cave.cavePattern == Caves.CavePattern.Traffic) return;

        if (cave.seamFeature == Caves.SeamFeature.CaveExit)
        {
            float randy = Random.Range(0.00f, 1.00f);
            bool addTrafic = false;
            if (cave.segmentLength < 2) addTrafic = (randy < 0.1f);
            else if (cave.segmentLength > 3) addTrafic = (randy < 0.15f);
            else addTrafic = (randy < 0.40f);

            if (addTrafic)
            {
                for (int i = index; i < index + cave.segmentLength; i++) caves[i].cavePattern = Caves.CavePattern.Traffic;
                return;
            }

            List<Caves.CavePattern> obstacleOptions = new List<Caves.CavePattern>();
            obstacleOptions.Add(Caves.CavePattern.None);
            if (cave.location.terrainCity == Terrain.Rural) obstacleOptions.Add(Caves.CavePattern.Mire);
            if (cave.location.terrainCity == Terrain.Rural) obstacleOptions.Add(Caves.CavePattern.Pits);
            if (cave.location.terrainCity == Terrain.Rural) obstacleOptions.Add(Caves.CavePattern.Platforms);
            if (cave.location.terrainCity == Terrain.Rural) obstacleOptions.Add(Caves.CavePattern.Traffic);
            obstacleOptions.Add(Caves.CavePattern.Platforms);
            obstacleOptions.Add(Caves.CavePattern.Platforms);

            cave.cavePattern = obstacleOptions[Random.Range(0, obstacleOptions.Count)];
        }
    }
    private void CreatePlateauObstacles(Caves cave, int index)
    {
        List<Caves.CavePattern> obstacleOptions = new List<Caves.CavePattern>();
        if (cave.location.terrainCity == Terrain.Urban) obstacleOptions.Add(Caves.CavePattern.Platforms);
        obstacleOptions.Add(Caves.CavePattern.None);
        obstacleOptions.Add(Caves.CavePattern.Mire);
        obstacleOptions.Add(Caves.CavePattern.Pits);
        obstacleOptions.Add(Caves.CavePattern.Platforms);
        obstacleOptions.Add(Caves.CavePattern.BorderControl);

        for (int i = 0; i < cave.segmentLength; i++)
        {
            Caves.CavePattern mod2 = Caves.CavePattern.None;
            if (cave.location.terrainCountry == Terrain.Rural) mod2 = (i % 2 == 0) ? Caves.CavePattern.Mire : Caves.CavePattern.Mire;
            if (cave.location.terrainCountry == Terrain.Urban) mod2 = (i % 2 == 0) ? Caves.CavePattern.Pits : Caves.CavePattern.Pits;
            obstacleOptions.Add(mod2);

            if (i % 3 == 0)
            {
                obstacleOptions.Add(Caves.CavePattern.Pits);
                obstacleOptions.Add(Caves.CavePattern.None);
            }
        }
        cave.cavePattern = obstacleOptions[Random.Range(0, obstacleOptions.Count)];
    }
    private int GetLevelLength()
    {
        return (int)(GetComponent<Camera>().GetComponent<CameraHandler>().GetParallaxMidground() * ScreensInLevel);
    }

    private void InitializeCaveIndices(GameObject[] caves)
    {
        if (caves == null) return;

        for (int i = 0; i < caves.Length; i++)
        {
            if (caves[i] == null) continue;

            Caves cave = caves[i].GetComponent<Caves>();
            if (cave != null)
            {
                cave.InitializeIndex(i, caves.Length);
            }
        }
    }
}


