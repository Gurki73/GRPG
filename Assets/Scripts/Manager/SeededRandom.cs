using System;
using UnityEngine;

public static class SeededRandom
{
    private static int seed = -1;

    public static int CurrentSeed => seed;
    private static System.Random _rng = new System.Random();

    // [Start Section]
    public static void IncrementSeed()
    {
        seed++;
        _rng = new System.Random(seed);
    }

    public static void SetSeed(Location location)
    {
        seed = StableHash(location.name) & 0x7fffffff;
        _rng = new System.Random(seed);
    }

    public static void SetSeed(Location location1, Location location2)
    {
        string combinedName = string.Compare(location1.name, location2.name) < 0
            ? location1.name + location2.name
            : location2.name + location1.name;
        seed = Mathf.Abs(StableHash(combinedName));
        _rng = new System.Random(seed);
    }

    // FNV-1a: stable across runtimes/processes, unlike string.GetHashCode().
    private static int StableHash(string s)
    {
        unchecked
        {
            uint hash = 2166136261u;
            for (int i = 0; i < s.Length; i++)
            {
                hash ^= s[i];
                hash *= 16777619u;
            }
            return (int)hash;
        }
    }
    // [End Section]

    public static int GetRandomNumber(int min, int max)
        => _rng.Next(min, max);

    public static float GetRandomFloat()
        => (float)_rng.NextDouble();

    public static int GetRandomIntInRange(int min, int max)
    {
        if (min > max)
        {
            Debug.LogWarning($"Warning: min ({min}) is greater than max ({max}). Values will be swapped.");
            int temp = min; min = max; max = temp;
        }
        if (min == max)
        {
            Debug.LogWarning($"Warning: min and max are equal ({min}). Returning {min} as the only possible value.");
            return min;
        }
        return _rng.Next(min, max);
    }

    public static float GetRandomFloatInRange(float min, float max)
        => min + (float)_rng.NextDouble() * (max - min);

    public static Vector3 GetRandomPosition(float xMin, float xMax, float yMin, float yMax)
    {
        float x = GetRandomFloatInRange(xMin, xMax);
        float y = GetRandomFloatInRange(yMin, yMax);
        return new Vector3(x, y, 0);
    }

    public static T GetRandomEnumValue<T>() where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        int randomIndex = _rng.Next(0, values.Length);
        return (T)values.GetValue(randomIndex);
    }

    public static GameObject GetRandomPrefab(string prefabFolderName)
    {
        GameObject[] prefabs = Resources.LoadAll<GameObject>(prefabFolderName);
        if (prefabs.Length == 0)
        {
            Debug.LogError("No prefabs found in the specified folder: " + prefabFolderName);
            return null;
        }
        return prefabs[_rng.Next(0, prefabs.Length)];
    }

    // Unchanged body — object creation still on main thread, as before.
    public static GameObject GetRandomEntrance(string prefabFolderName, float height, string sortingLayer)
    {
        GameObject[] allEntrancePrefabs = Resources.LoadAll<GameObject>(prefabFolderName);
        if (allEntrancePrefabs.Length == 0)
        {
            Debug.LogError("No cave Entrance found in the specified folder: " + prefabFolderName);
            return null;
        }
        return Caves.Instantiate(allEntrancePrefabs[_rng.Next(0, allEntrancePrefabs.Length)]);
    }

    // Unchanged body — same reason.
    public static GameObject GetRandomCaveSprite()
    {
        DungeonSprite[] allCaveSprites = Resources.LoadAll<DungeonSprite>("DungeonSprites");
        if (allCaveSprites.Length == 0)
        {
            Debug.LogError("No cave sprites found in the 'DungeonSprites' folder.");
            return null;
        }

        DungeonSprite selectedCaveSprite = allCaveSprites[_rng.Next(0, allCaveSprites.Length)];

        GameObject CaveObject = new GameObject();
        SpriteRenderer spriteRenderer = CaveObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = selectedCaveSprite.sprite;
        spriteRenderer.sortingLayerName = "Cave_Midground";

        if (selectedCaveSprite.fillBackground)
        {
            GameObject CaveBackground = new GameObject("CaveBackground");
            SpriteRenderer spriteRendererBG = CaveBackground.AddComponent<SpriteRenderer>();

            Texture2D blackTexture = new Texture2D(1, 1);
            blackTexture.SetPixel(0, 0, Color.black);
            blackTexture.Apply();
            Sprite BlackSquare = Sprite.Create(blackTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
            spriteRendererBG.sprite = BlackSquare;
            spriteRendererBG.sortingLayerName = "Cave_Midground";
            spriteRendererBG.sortingOrder = -1;
            float width = SpriteManager.GetScreenSize().x * 25f;
            float height = SpriteManager.GetScreenSize().y * 30f;
            CaveBackground.transform.localScale = new Vector3(width, height, 1f);
            CaveBackground.transform.SetParent(CaveObject.transform);
        }

        return CaveObject;
    }
}