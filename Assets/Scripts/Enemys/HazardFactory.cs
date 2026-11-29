using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class HazardFactory : MonoBehaviour
{
    public static HazardFactory Instance;

    private Dictionary<string, List<HazardData>> hazardPools = new Dictionary<string, List<HazardData>>();
    private List<HazardData> allHazards;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private string currentLevelKey;

    // Call this at level start to prepare pools
    public void InitializePools(Biome[] levelBiomes, Location startLocation, Location endLocation)
    {
        allHazards = Resources.LoadAll<HazardData>("Hazards").ToList();

        // Create a key for the level
        currentLevelKey = string.Join(",", levelBiomes) + "_" + startLocation.name + "_" + endLocation.name;

        if (!hazardPools.ContainsKey(currentLevelKey))
        {
            hazardPools[currentLevelKey] = FilterHazards(levelBiomes, startLocation, endLocation);
        }
    }

    // Get available hazards for a specific platform and time
    public List<HazardData> GetAvailableHazards(PlatformType platform, TimeOfDay time)
    {
        string levelKey = GetCurrentLevelKey();
        if (!hazardPools.ContainsKey(levelKey)) return new List<HazardData>();

        return hazardPools[levelKey].Where(h =>
            h.allowedPlatform == platform &&
            h.allowedTime == time
        ).ToList();
    }

    private List<HazardData> FilterHazards(Biome[] levelBiomes, Location startLocation, Location endLocation)
    {
        List<HazardData> filtered = new List<HazardData>();

        foreach (HazardData hazard in allHazards)
        {
            if (levelBiomes.Contains(hazard.allowedBiome))
            {
                filtered.Add(hazard);
            }
        }

        // Sort by region priority: country > region > continent > world
        filtered.Sort((a, b) =>
        {
            int priorityA = GetRegionPriority(a, startLocation, endLocation);
            int priorityB = GetRegionPriority(b, startLocation, endLocation);
            return priorityB.CompareTo(priorityA); // Higher priority first
        });

        return filtered;
    }

    private int GetRegionPriority(HazardData hazard, Location start, Location end)
    {
        // Check location match (highest priority)
        if (hazard.regionLocation != null)
        {
            if (hazard.regionLocation == start || hazard.regionLocation == end)
                return 4;
            if (hazard.regionLocation.partOf == start || hazard.regionLocation.partOf == end)
                return 3;
            if (hazard.regionLocation.Conti == start.Conti || hazard.regionLocation.Conti == end.Conti)
                return 2;
        }

        // Fallback to string matches
        if (!string.IsNullOrEmpty(hazard.country) &&
            (hazard.country == start.name || hazard.country == end.name))
        {
            return 4;
        }
        if (!string.IsNullOrEmpty(hazard.region) &&
            (hazard.region == start.partOf?.name || hazard.region == end.partOf?.name))
        {
            return 3;
        }
        if (!string.IsNullOrEmpty(hazard.continent) &&
            (hazard.continent == start.Conti.ToString() || hazard.continent == end.Conti.ToString()))
        {
            return 2;
        }
        if (!string.IsNullOrEmpty(hazard.world))
        {
            return 1;
        }
        return 0; // No match
    }

    private string GetCurrentLevelKey()
    {
        return currentLevelKey;
    }

    // Method to spawn a hazard
    public GameObject SpawnHazard(HazardData data, Vector3 position)
    {
        if (data.prefab == null) return null;
        GameObject instance = Instantiate(data.prefab, position, Quaternion.identity);
        // Apply trigger area multiplier if applicable
        // e.g., if has collider, scale
        Collider2D collider = instance.GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.transform.localScale *= data.triggerAreaMultiplier;
        }
        return instance;
    }
}