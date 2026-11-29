using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UIElements;

public class LevelGenerator : MonoBehaviour
{
    public const float TOP_PATH_HEIGHT = -0.25f;
    public const float BOTTOM_PATH_HEIGHT = -15.00f;
    public Material BackGroundMaterial;
    public Material MiddleGroundMaterial;
    public Material ForeGroundMaterial;

    public Material tilemapMaterial;
    public GameObject gO_Caves;

    public GameObject gO_Sidescroller;
    public GameObject gO_BackGroundGenerator;

    public GameObject gO_Flag_Start;
    public GameObject gO_Flag_End;
    private bool Test;
    public static LevelGenerator Instance;

    public Location startCountry;
    public Location endCountry;
    public Biome[] levelBiomes = { Biome.Urban, Biome.Rural, Biome.Forest }; // Default, can be set per level
    private Vector2Int startCountrySize = new Vector2Int(2, 4);
    private Vector2Int endCountrySize = new Vector2Int(2, 6);

    private int LevelLength = 16;
    private static int MIN_CAVE_LENGTH = 4;
    private static int MIN_VALLY_LENGTH = 1;

    private static int MAX_SEGMENT_LENGTH = 8;

    private static int MAX_TRAFFIC_LENGTH = 5;
    private static int MAX_BRIDGE_LENGTH = 3;

    private static float CHANCE_FOR_BRIDGE = 0.4f;
    private static float CHANCE_FOR_CAVE_BARRIER = 0.13f;
    private static float CHANCE_FOR_CEIL_SPIKES = 0.19f;
    private static float CHANCE_FOR_TRAFFIC = 0.22f;
    private static float CHANCE_FOR_PITS = 0.20f;
    private static float CHANCE_FOR_HILLTOP_HAZARD = 0.45f;
    private static float CHANCE_FOR_VALLEY_MIRE = 0.30f;

    public Material CaveMaterial;
    public struct LevelScreen
    {
        public Terrain terrainType;
        public bool isFullScreen;
        public bool hasEdgeCover;

        public LevelScreen(Terrain terrainType, bool isFullScreen, bool hasEdgeCover)
        {
            this.terrainType = terrainType;
            this.isFullScreen = isFullScreen;
            this.hasEdgeCover = hasEdgeCover;
        }
    }

    void Start()
    {
        Initialize();
        GenerateLevel();
    }
    public int GetLevelLength()
    {
        return LevelLength;
    }
    private void Initialize()
    {
        Test = GameManager.Instance.GetTest();
        if (Test)
        {
            LevelLength = 12;
        }
        else
        {
            startCountrySize = startCountry.GetCountrysize();
            endCountrySize = endCountry.GetCountrysize();
            LevelLength = startCountrySize.y + endCountrySize.y;
        }

        // Initialize Hazard Factory
        if (HazardFactory.Instance != null)
        {
            HazardFactory.Instance.InitializePools(levelBiomes, startCountry, endCountry);
        }
    }

    public void GenerateLevel()
    {
        SeededRandom.SetSeed(startCountry, endCountry);

        LevelScreen[] levelScreens = new LevelScreen[LevelLength];
        ParallaxHandler.Instance.UpdateParallaxValues(LevelLength);

        GameObject[] caves = new GameObject[ParallaxHandler.Instance.GetCaveCount()];

        gO_Caves.SetActive(true);
        for (int i = 0; i < caves.Length; i++)
        {
            caves[i] = new GameObject("Cave_" + i.ToString());
            caves[i].transform.SetParent(gO_Caves.transform);
            float screenWidth = i * 2 * SpriteManager.GetScreenSize().x;
            caves[i].transform.localPosition = new Vector3(screenWidth, 0f, -9f);
            Caves newCave = caves[i].AddComponent<Caves>();
            newCave.InitializeIndex(i, caves.Length);
            newCave.cavePattern = Caves.CavePattern.None;
            newCave.isExit = i == caves.Length - 1;
        }

        caves = AddCaves(caves);
        caves = GenerateCaves(caves);

        bool[] isFullscreen = ParallaxHandler.Instance.MatchCaveIntervals(caves);

        for (int i = 0; i < LevelLength; i++)
        {
            levelScreens[i].isFullScreen = isFullscreen[i];
        }

        levelScreens = AddEdgeCovers(levelScreens);
        GenerateLevelScreens(ref levelScreens, isFullscreen);

        caves = AddMultiscreenPattern(caves);
        caves = AddAllMissingPattern(caves);
        caves = AddSeamFeatures(caves);

        // if (Test) DebugCaves(caves);

        if (BackgroundGenerator.Instance != null)
        {
            BackgroundGenerator.Instance.DrawMultiScreens(levelScreens);
        }
        else
        {
            gO_BackGroundGenerator.GetComponent<BackgroundGenerator>().DrawMultiScreens(levelScreens);
        }

        DrawCaves(caves);

        gO_Flag_Start.GetComponent<SpriteRenderer>().sprite = startCountry.Flag;
        gO_Flag_End.GetComponent<SpriteRenderer>().sprite = endCountry.Flag;
        MiniMapUpdater.Instance.SetFlags(startCountry.Flag, endCountry.Flag);
        gO_Sidescroller.GetComponent<Sidecroller>().DrawLevel(caves);

        // if (Test) Debug.Log("# finished generating a new Level from " + startCountry + " to " + endCountry);
    }

    private void DebugCaves(GameObject[] caveObjects)
    {
        int patternLength = 15;
        Debug.Log("Index  | Pattern          | Has Cave | Seam Feature       | Elevator");

        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves cave = caveObjects[i].GetComponent<Caves>();
            string pattern = cave.cavePattern.ToString().PadRight(patternLength);
            string hasCave = cave.hasCave ? "Yes" : "No ";
            string seamFeature = cave.seamFeature.ToString().PadRight(15);
            string hasElevator = cave.hasElevator ? "Yes" : "No ";

            Debug.Log(
                $"{i.ToString().PadLeft(5)} | {pattern} | {hasCave.PadRight(8)} | {seamFeature} | {hasElevator}"
            );
        }
    }

    private void DrawCaves(GameObject[] caveObjects)
    {
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves checkCave = caveObjects[i].GetComponent<Caves>();
            checkCave.InitializeIndex(i, caveObjects.Length);
            checkCave.DrawCave();
        }
    }
    private GameObject[] AddSeamFeatures(GameObject[] caveObjects)
    {
        Caves checkCave = caveObjects[0].GetComponent<Caves>();
        bool previousCaveState = checkCave.hasCave;
        checkCave.seamFeature = previousCaveState ? Caves.SeamFeature.CaveEdgeCover : Caves.SeamFeature.None;

        for (int i = 1; i < caveObjects.Length; i++)
        {
            checkCave = caveObjects[i].GetComponent<Caves>();
            if (previousCaveState == checkCave.hasCave)
            {
                checkCave.seamFeature = previousCaveState ? Caves.SeamFeature.CaveEdgeCover : Caves.SeamFeature.None;
            }
            else
            {
                checkCave.seamFeature = previousCaveState ? Caves.SeamFeature.CaveExit : Caves.SeamFeature.CaveEntrance;
                previousCaveState = checkCave.hasCave;
            }
        }

        return caveObjects;
    }


    private LevelScreen[] AddEdgeCovers(LevelScreen[] level)
    {
        for (int i = 0; i < level.Length; i++)
        {
            level[i].hasEdgeCover = i == 0 || i == level.Length - 1;
        }
        return level;
    }
    private GameObject[] AddAllMissingPattern(GameObject[] caveObjects)
    {
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves checkCave = caveObjects[i].GetComponent<Caves>();
            if (i == 0 || i == caveObjects.Length - 1)
            {
                checkCave.cavePattern = Caves.CavePattern.BorderControl;
                checkCave.hasElevator = checkCave.hasCave;
                continue;
            }
            if (checkCave.cavePattern == Caves.CavePattern.Traffic) continue;

            if (checkCave.hasElevator)
            {
                checkCave.cavePattern = Caves.CavePattern.Pits;
                continue;
            }
            if (checkCave.hasCave)
            {
                checkCave.cavePattern = chooseCavePattern(checkCave);
            }
            else
            {
                checkCave.cavePattern = chooseValleyPattern();
            }
        }

        return caveObjects;
    }
    private Caves.CavePattern chooseValleyPattern()
    {
        float randy = SeededRandom.GetRandomFloat();

        if (randy < CHANCE_FOR_VALLEY_MIRE) return Caves.CavePattern.Mire;
        return Caves.CavePattern.Platforms;
    }
    private Caves.CavePattern chooseCavePattern(Caves cave)
    {
        cave.hasCeilSpikes = SeededRandom.GetRandomFloat() < CHANCE_FOR_CEIL_SPIKES;

        float randy = SeededRandom.GetRandomFloat();

        if (randy < CHANCE_FOR_PITS)
        {
            if (SeededRandom.GetRandomFloat() < 0.12f)
            {
                cave.hasElevator = true;
                cave.hasCaveBarrier = true;
            }
            return Caves.CavePattern.Pits;
        }
        else if (SeededRandom.GetRandomFloat() > 0.8f)
        {
            cave.hasCaveBarrier = true;
        }
        if (randy < CHANCE_FOR_HILLTOP_HAZARD) return Caves.CavePattern.Platforms;
        return Caves.CavePattern.Mire;
    }

    private GameObject[] AddMultiscreenPattern(GameObject[] caveObjects)
    {
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves checkCave = caveObjects[i].GetComponent<Caves>();
            i += checkCave.hasCave ? i += CheckAndAddCaveBarrier(caveObjects, i) : CheckAndAddTraffic(caveObjects, i);
        }
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves checkCave = caveObjects[i].GetComponent<Caves>();
            i += checkCave.hasCave ? i += CheckIfElevatorIsNeeded(caveObjects, i) : CheckAndAddBridges(caveObjects, i);
        }
        return caveObjects;
    }
    private int CheckAndAddBridges(GameObject[] caveObjects, int index)
    {
        Caves checkCave = caveObjects[index].GetComponent<Caves>();
        if (checkCave.segmentLength < MAX_BRIDGE_LENGTH && SeededRandom.GetRandomFloat() < CHANCE_FOR_BRIDGE)
        {
            for (int j = 0; j < checkCave.segmentLength; j++)
            {
                Caves bridgeCave = caveObjects[index + j].GetComponent<Caves>();
                bridgeCave.hasBridge = true;
            }
            return checkCave.segmentLength - 1;
        }
        return 0;
    }
    private int CheckIfElevatorIsNeeded(GameObject[] caveObjects, int index)
    {
        int caveBarrierCount = 0;
        int culDeSacLength = 0;

        for (int i = 0; i < caveObjects.Length - index; i++)
        {
            if (index + i < caveObjects.Length)
            {
                Caves checkCave = caveObjects[index + i].GetComponent<Caves>();
                if (checkCave.hasCaveBarrier)
                {
                    caveBarrierCount++;
                    culDeSacLength++;
                }
                else
                {
                    culDeSacLength = 0;
                }

                if (caveBarrierCount > 1)
                {
                    int elevatorIndex = index + SeededRandom.GetRandomIntInRange(1, culDeSacLength) - 1;
                    if (elevatorIndex < caveObjects.Length)
                    {
                        Caves elevatorCave = caveObjects[elevatorIndex].GetComponent<Caves>();
                        elevatorCave.hasElevator = true;
                    }

                    caveBarrierCount = 0;
                    culDeSacLength = 0;
                }
            }
        }
        return caveObjects[index].GetComponent<Caves>().segmentLength;
    }


    private int CheckAndAddCaveBarrier(GameObject[] caveObjects, int index)
    {
        if (SeededRandom.GetRandomFloat() < CHANCE_FOR_CAVE_BARRIER)
        {
            Caves checkCaves = caveObjects[index].GetComponent<Caves>();
            checkCaves.hasCaveBarrier = true;
            return 1;
        }
        return 0;
    }

    private int CheckAndAddTraffic(GameObject[] caveObjects, int index)
    {
        Caves checkCave = caveObjects[index].GetComponent<Caves>();
        if (checkCave.segmentLength < MAX_TRAFFIC_LENGTH && SeededRandom.GetRandomFloat() < CHANCE_FOR_TRAFFIC)
        {
            for (int j = 0; j < checkCave.segmentLength; j++)
            {
                Caves trafficCave = caveObjects[index + j].GetComponent<Caves>();
                trafficCave.cavePattern = Caves.CavePattern.Traffic;
            }
            return checkCave.segmentLength - 1;
        }
        return 0;
    }


    private GameObject[] GenerateCaves(GameObject[] caveObjects)
    {
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Caves updateCave = caveObjects[i].GetComponent<Caves>();

            Caves.CavePattern randomCavePattern = SeededRandom.GetRandomEnumValue<Caves.CavePattern>();
            updateCave.cavePattern = randomCavePattern;
            if (randomCavePattern == Caves.CavePattern.Platforms)
            {
                Caves.PlattformPattern randomPlattformPattern = SeededRandom.GetRandomEnumValue<Caves.PlattformPattern>();
                // updateCave.cavePattern = randomPlattformPattern;
            }
        }
        return caveObjects;
    }

    private void GenerateLevelScreens(ref LevelScreen[] levelScreens, bool[] isFullscreen)
    {
        for (int i = 0; i < levelScreens.Length; i++)
        {
            Terrain terrainType = (i < startCountrySize.x) ? Terrain.Urban : Terrain.Mountain;

            bool hasEdgeCover = i < LevelLength;

            levelScreens[i] = new LevelScreen(terrainType, isFullscreen[i], hasEdgeCover);
        }
    }

    public GameObject[] AddCaves(GameObject[] caveObjects)
    {
        for (int i = 0; i < caveObjects.Length; i++)
        {
            Terrain terrain = Terrain.Industrial;
            if (i <= caveObjects.Length / 2) terrain = startCountry.terrainCountry;
            if (i > caveObjects.Length / 2) terrain = endCountry.terrainCountry;
            if (i == 0) terrain = startCountry.terrainCity;
            if (i >= caveObjects.Length - MIN_CAVE_LENGTH) terrain = endCountry.terrainCity;

            bool hasCave = ShouldHaveCave(terrain);

            int maxSegmentLength = Math.Min(caveObjects.Length - i, MAX_SEGMENT_LENGTH);
            int segmentLength = hasCave
                ? SeededRandom.GetRandomIntInRange(MIN_CAVE_LENGTH, maxSegmentLength)
                : SeededRandom.GetRandomIntInRange(MIN_VALLY_LENGTH, maxSegmentLength);

            for (int j = 0; j < segmentLength && (i + j) < caveObjects.Length; j++)
            {
                if (caveObjects[i + j] == null) continue;
                Caves newCave = caveObjects[i + j].GetComponent<Caves>();
                if (newCave == null)
                {
                    newCave = caveObjects[i + j].AddComponent<Caves>();
                    newCave.InitializeIndex(i + j, caveObjects.Length);
                    newCave.cavePattern = Caves.CavePattern.None;
                    newCave.isExit = i + j == caveObjects.Length;
                }
                newCave.hasCave = hasCave;
                newCave.segmentLength = segmentLength;
            }

            i += segmentLength - 1;
        }
        return caveObjects;
    }

    private bool ShouldHaveCave(Terrain terrain)
    {
        if (caveLikelihoods.ContainsKey(terrain))
        {
            float chance = caveLikelihoods[terrain];
            float randy = SeededRandom.GetRandomFloat();
            return randy > chance;
        }

        return false;
    }

    public Dictionary<Terrain, float> caveLikelihoods = new Dictionary<Terrain, float>()
{
    { Terrain.Mountain, 0.65f },     // High chance of caves
    { Terrain.Industrial, 0.3f },   // Moderate chance (man-made tunnels, mines)
    { Terrain.Beach, 0.0f },        // Low chance
    { Terrain.Urban, 0.55f },        // Moderate (sewers, underground systems)
    { Terrain.Rural, 0.15f },        // No caves

    { Terrain.Farm, 0.05f },        // Very low chance
    { Terrain.Forest, 0.35f },      // Moderate (natural erosion, hills)
    { Terrain.Desert, 0.25f },      // Some caves (rock formations, erosion)
    { Terrain.Swamp, 0.05f },       // Rare (unstable terrain)
    { Terrain.Snow, 0.4f },         // Ice caves possible
    { Terrain.Jungle, 0.4f },       // High humidity + limestone areas
    { Terrain.Plains, 0.1f }        // Mostly flat, low chance
};

}
