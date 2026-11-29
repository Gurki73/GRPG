using UnityEngine;

[CreateAssetMenu(fileName = "Sleep_", menuName = "Item/Sleep")]
public class ItemSleep : ScriptableObject
{
    public enum Type
    {
        protection, cushion, blanket, bolster

    };
    public Type type;
    public bool inWork;
    public Sprite img;
    public int weight;
    public int volume;
    public int price;
    public bool isTinted;
    public Color color;

    public bool isKey;
    public Location city;
    public int adress;

    [Range(1, 4)] public int comfort;
    public ScriptableObject Replacement;
}
