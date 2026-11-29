using UnityEngine;

[CreateAssetMenu(fileName = "Item_Flower_", menuName = "Item/Flower")]
public class ItemFlowers : ScriptableObject
{
    public enum Effects
    {
        protectionHot, protectionCold, protectionPhysical, protectionMental, Temperance, activeness, inactivness, poliness, rudeness,
        love, friendship, hostility, boostCharm, success, sleep, loveConfession, peace, none
    };

    public Effects effect_1;
    public Effects effect_2;
    public bool inWork;
    public Sprite img;
    public bool isPickUp;
    public int weight;

    public int volume;
    public int price;

    public int duarbility;
    private int deteriorate;

}
