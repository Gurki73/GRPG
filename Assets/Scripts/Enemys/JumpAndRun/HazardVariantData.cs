using UnityEngine;

public enum HazardType
{
    Animal,
    Monster,
    Object,
    Human
}

public enum HazardBiome
{
    Urban, Rural, Farm, Forest, Desert, Swamp, Mountain, Snow, Beach, Jungle, Plains, Industrial, Vulcano, Sewer, Cave
}

[CreateAssetMenu(fileName = "NewHazardData", menuName = "Hazards/Variant")]
public class HazardVariantData : ScriptableObject
{
    [Header("Prefab")]
    public GameObject prefab;

    [Header("Type")]
    public HazardType type;

    [Header("Modules")]
    public MovementConfig[] movements;
    public AttackConfig[] attacks;
    public InteractionConfig interaction;
    public EnemyAnimationConfig animation;

    [Header("Spawn")]
    public Location location;
    public HazardBiome[] biome;

    public bool spawnNightOnly;
    public bool spawnValleyOnly;
}

