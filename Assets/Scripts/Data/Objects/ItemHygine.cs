using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

[CreateAssetMenu(fileName = "Item_Hygine_", menuName = "Item/Hygine")]
public class ItemHygine : ScriptableObject
{
    public enum Gender { all, male, female };

    public Gender gender;

    public bool inWork;
    public Sprite img;

    public int weight;

    public int volume;
    public int price;
    public int unitsPerPack;
    public int usesLeft;

    [Range(1, 4)] public int timeConsumed;

    public bool boostCharm;
    public bool boostHealth;
    public bool boostKarma;
    public bool boostClothes;
    public bool boostTools;
}
