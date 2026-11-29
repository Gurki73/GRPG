using System;
using UnityEngine;

public class ParallaxHandler : MonoBehaviour
{
    public static ParallaxHandler Instance;

    private int totalScreens;
    private int slowMemberInGroup = 2;
    private int fastMemberInGroup = 3;

    private float slowSpeed = 0.75f;
    private float fastSpeed = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateParallaxValues(totalScreens);
    }

    public void UpdateParallaxValues(int newTotalScreens)
    {
        if (slowMemberInGroup != 0)
        {
            totalScreens = CalculateValidTotalScreens(newTotalScreens);

            slowSpeed = (float)fastSpeed * (slowMemberInGroup - 1) / (fastMemberInGroup - 1);

            // Debug.Log($"Updated Parallax Values: totalScreens = {totalScreens}, slowSpeed = {slowSpeed}, fastSpeed = {fastSpeed}");
        }
        else
        {
            Debug.LogError("slowMemberInGroup cannot be zero.");
        }
        Camera.main.GetComponent<CameraHandler>().SetParallaxSpeedMidground(slowSpeed);
        MiniMapUpdater.Instance.SetSlowSpeed(slowSpeed);
    }

    public int GetCaveCount()
    {
        return (int)Math.Round(totalScreens * fastSpeed) + 2;
    }

    public float GetSlowSpeed()
    {
        return slowSpeed;
    }

    public int CalculateValidTotalScreens(int desiredTotalScreens)
    {
        if (slowMemberInGroup == 0)
        {
            Debug.LogError("slowMemberInGroup cannot be zero.");
            return 0;
        }

        if (desiredTotalScreens % slowMemberInGroup == 0)
        {
            return desiredTotalScreens;
        }
        else
        {
            return ((desiredTotalScreens / slowMemberInGroup) + 1) * slowMemberInGroup;
        }
    }

    public bool[] MatchCaveIntervals(GameObject[] caveObject)
    {
        if (caveObject == null)
        {
            Debug.LogError("caves array is null.");
            return new bool[0];
        }

        bool[] result = new bool[totalScreens];

        for (int i = 0; i < totalScreens; i++)
        {
            int lowerCaveIndex = Mathf.FloorToInt(i * slowSpeed);
            int upperCaveIndex = Mathf.Min(Mathf.CeilToInt((i + 1) * slowSpeed) - 1, caveObject.Length - 1);

            bool caveDetected = false;

            for (int j = lowerCaveIndex; j <= upperCaveIndex; j++)
            {
                if (j < 0 || j >= caveObject.Length) continue;
                if (caveObject[j] == null) continue;
                Caves checkCave = caveObject[j].GetComponent<Caves>();
                if (checkCave != null && !checkCave.hasCave)
                {
                    caveDetected = true;
                    break;
                }
            }
            result[i] = caveDetected;
        }
        return result;
    }

}
