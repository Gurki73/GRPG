using UnityEngine;
using System;
using System.Collections.Generic;

public static class DynamicRandom
{
    private static readonly System.Random _random = new System.Random(); // Create an instance of System.Random

    // [Start Section]

    public static int GetRandomNumber(int min, int max)
    {
        return _random.Next(min, max);
    }

    public static float GetRandomFloat()
    {
        return (float)_random.NextDouble();
    }

    public static int GetRandomIntInRange(int min, int max)
    {
        if (min > max)
        {
            Debug.LogWarning($"Warning: min ({min}) is greater than max ({max}). Values will be swapped.");
            int temp = min;
            min = max;
            max = temp;
        }

        if (min == max)
        {
            Debug.LogWarning($"Warning: min and max are equal ({min}). Returning {min} as the only possible value.");
            return min;
        }
        return _random.Next(min, max);
    }

    public static float GetRandomFloatInRange(float min, float max)
    {
        // Scale and shift the float range from System.Random
        return (float)(_random.NextDouble() * (max - min) + min);
    }

    public static Vector3 GetRandomPosition(float xMin, float xMax, float yMin, float yMax)
    {
        float x = GetRandomFloatInRange(xMin, xMax);
        float y = GetRandomFloatInRange(yMin, yMax);
        return new Vector3(x, y, 0);  // Assuming 2D world; modify for 3D if needed
    }

    // Randomizing enums
    public static T GetRandomEnumValue<T>() where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        int randomIndex = _random.Next(0, values.Length);
        return (T)values.GetValue(randomIndex);
    }

    // Random position within a 2D bounding box
    public static Vector3 GetRandomPosition2D(Vector2 min, Vector2 max)
    {
        float x = (float)(_random.NextDouble() * (max.x - min.x) + min.x);  // Scale and shift to float range
        float y = (float)(_random.NextDouble() * (max.y - min.y) + min.y);  // Scale and shift to float range
        return new Vector3(x, y, 0);  // Assuming 2D world; modify for 3D if needed
    }

    // [End Section]

    // [Start Section] Color
    public static Color GetRandomSkinColor(string locationName)
    {
        if (skinColorLikelihood.TryGetValue(locationName, out int[] likelihoods))
        {
            int skinToneIndex = GetWeightedRandomIndex(likelihoods);
            return skinColorRanges[skinToneIndex].GetRandomColor();
        }
        else
        {
            Debug.LogError($"Location {locationName} not found in skinColorLikelihood.");
            return Color.white; // Default value if location not found.
        }
    }

    public static Color GetRandomHairColor(string locationName)
    {
        if (hairColorLikelihood.TryGetValue(locationName, out int[] likelihoods))
        {
            int hairColorIndex = GetWeightedRandomIndex(likelihoods);
            return hairColorRanges[hairColorIndex].GetRandomColor();
        }
        else
        {
            Debug.LogError($"Location {locationName} not found in hairColorLikelihood.");
            return Color.black;
        }
    }

    private struct ColorRange
    {
        public float minR, minG, minB;
        public float maxR, maxG, maxB;

        public ColorRange(float minR, float minG, float minB, float maxR, float maxG, float maxB)
        {
            this.minR = minR;
            this.minG = minG;
            this.minB = minB;
            this.maxR = maxR;
            this.maxG = maxG;
            this.maxB = maxB;
        }

        public Color GetRandomColor()
        {
            float r = GetRandomFloatInRange(minR, maxR);
            float g = GetRandomFloatInRange(minG, maxG);
            float b = GetRandomFloatInRange(minB, maxB);
            return new Color(r, g, b);
        }


    }
    public static Color GetRandomTintColor()
    {
        float r = GetRandomFloatInRange(0.5f, 1.0f);
        float g = GetRandomFloatInRange(0.5f, 1.0f);
        float b = GetRandomFloatInRange(0.5f, 1.0f);
        return new Color(r, g, b);
    }

    public static GameObject GetRandomPrefab(string prefabFolderName)
    {
        GameObject[] prefabs = Resources.LoadAll<GameObject>(prefabFolderName);
        if (prefabs.Length == 0)
        {
            Debug.LogError("No prefabs found in the specified folder: " + prefabFolderName);
            return null;
        }

        int randomIndex = GetRandomIntInRange(0, prefabs.Length);
        GameObject selectedPrefab = prefabs[randomIndex];

        return selectedPrefab;
    }

    private static int GetWeightedRandomIndex(int[] weights)
    {
        int totalWeight = 0;
        foreach (var weight in weights)
        {
            totalWeight += weight;
        }

        int randomValue = _random.Next(0, totalWeight);
        int cumulativeWeight = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            cumulativeWeight += weights[i];
            if (randomValue < cumulativeWeight)
            {
                return i;
            }
        }
        return 0; // Fallback, should never hit this line.
    }

    // Define skin color ranges based on different skin tones.
    private static ColorRange[] skinColorRanges = new ColorRange[]
    {
        new ColorRange(1.0f, 0.8f, 0.6f, 1.0f, 0.9f, 0.7f),  // Light
        new ColorRange(0.7f, 0.5f, 0.4f, 0.8f, 0.6f, 0.5f),  // Medium
        new ColorRange(0.5f, 0.3f, 0.2f, 0.6f, 0.4f, 0.3f),  // Dark
        new ColorRange(0.3f, 0.2f, 0.15f, 0.4f, 0.3f, 0.2f)  // Very Dark
    };

    // Define hair color ranges based on different hair tones.
    private static ColorRange[] hairColorRanges = new ColorRange[]
    {
        new ColorRange(0.95f, 0.95f, 0.95f, 1.0f, 1.0f, 1.0f),  // Platinum
        new ColorRange(0.9f, 0.8f, 0.6f, 1.0f, 0.9f, 0.7f),    // Blonde
        new ColorRange(0.5f, 0.4f, 0.3f, 0.7f, 0.6f, 0.5f),    // Brown
        new ColorRange(0.2f, 0.15f, 0.1f, 0.4f, 0.35f, 0.3f),  // Black
        new ColorRange(1.0f, 0.3f, 0.3f, 1.0f, 0.4f, 0.4f),    // Dyed Red
        new ColorRange(0.2f, 0.8f, 0.2f, 0.3f, 0.9f, 0.3f),    // Dyed Green
        new ColorRange(0.2f, 0.2f, 0.9f, 0.3f, 0.3f, 1.0f)     // Dyed Blue
    };

    // Skin color likelihoods and hair color likelihoods remain the same
    private static Dictionary<string, int[]> skinColorLikelihood = new Dictionary<string, int[]>()
    {
        // (Same data as before)
    };

    private static Dictionary<string, int[]> hairColorLikelihood = new Dictionary<string, int[]>()
    {
        // (Same data as before)
    };
    // [End Section]
}
