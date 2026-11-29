using UnityEngine;

[CreateAssetMenu(fileName = "Weapon_", menuName = "Item/Weapon")]
public class ItemWeapon : ScriptableObject
{
    public int primaryValue;
    public int secondaryValue;
    // Add the Topic field

    public bool isRudenessAssigned;
    public bool isActivenessAssigned;
    public bool isIntelligenceAssigned;
    public Skill.Category Type;
    public Skill.EffecetedEmemies[] enemies;
    public Skill.Impact impact;
    public Skill.EffectOn[] effectOn;
    public Skill.Target target;
    public Skill.Methode methode;

    [Range(-6, 6)]
    public int Rudeness = 0;
    [Range(-6, 6)]
    public int Agressivness = 0;
    [Range(-6, 6)]
    public int Intelligence = 0;
    [Range(-5, 6)]
    public int SubRudeness = 0;
    [Range(-5, 6)]
    public int SubAgressivness = 0;
    [Range(-5, 6)]
    public int SubIntelligence = 0;

    public bool inWork;
    public Sprite img;
    public int weight;

    public int volume;
    public int price;
}
