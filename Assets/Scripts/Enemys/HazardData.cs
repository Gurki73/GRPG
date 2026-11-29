using UnityEngine;
using System;
using System.Collections.Generic;

public enum HazardEntityType { Animal, Monster, Object }

public enum HazardCategory { Blocker, AreaSlow, Dropper, Darter, Patroller, Chaser, Mover, Pickup, Jumper, Smoker }

[Flags]
public enum HazardImpact { None = 0, TimePenalty = 1, Dirty = 2, Harm = 4, TriggerBattle = 8 }

// public enum Biome { All, Urban, Rural, Farm, Forest, Desert, Swamp, Mountain, Snow, Beach, Jungle, Plains, Industrial, Vulcano }

public enum PlatformType { Valley, Cave, Hilltop }

public enum TimeOfDay { Day, Night }

[CreateAssetMenu(fileName = "NewHazardData", menuName = "Hazards/Hazard Data")]
public class HazardData : ScriptableObject
{
    [Header("Basic Info")]
    [Tooltip("Type of the hazard entity")]
    public HazardEntityType entityType;

    [Tooltip("Category of the hazard")]
    public HazardCategory category;

    [Tooltip("Impacts applied by the hazard")]
    public HazardImpact impacts;

    [Tooltip("Is this hazard in work/progress")]
    public bool inWork = true;

    [Header("Conditions")]
    [Tooltip("Allowed biome for this hazard")]
    public Biome allowedBiome;

    [Tooltip("Allowed platform type")]
    public PlatformType allowedPlatform;

    [Tooltip("Allowed time of day")]
    public TimeOfDay allowedTime;

    [Header("Region Hierarchy (for filtering)")]
    [Tooltip("Country-specific (highest priority)")]
    public string country;

    [Tooltip("Region-specific")]
    public string region;

    [Tooltip("Continent-specific")]
    public string continent;

    [Tooltip("World-wide (lowest priority)")]
    public string world;

    [Tooltip("Location reference for region")]
    public Location regionLocation;

    [Header("Visual & Prefab")]
    [Tooltip("Reference to the prefab")]
    public GameObject prefab;

    [Tooltip("Default sprite for the hazard")]
    public Sprite defaultSprite;

    [Header("Behavior")]
    [Tooltip("Possible movements for the hazard")]
    public PossibleEnemyMovements[] possibleMovements;

    [Tooltip("Possible spawn points")]
    public EnemySpawnPoint[] spawnPoints;

    [Tooltip("Trigger area multiplier (e.g., 1.0 for normal, 2.0 for wider in valleys)")]
    public float triggerAreaMultiplier = 1.0f;
}