using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Person", menuName = "Char/Person")]
public class Person : ScriptableObject
{

    // from Inventory (scripteable Objects)

    public bool wearsHat;
    public bool wearsGlasses;

    public ItemCloth item_shirt;
    public ItemCloth item_trousers;
    public ItemCloth item_socks;
    public ItemCloth item_schoes;
    public ItemCloth item_gloves;
    public ItemCloth item_hat;
    public ItemCloth item_glasses;

    // from  Sprites (simple sprites)

    public bool isNude;
    public bool isBareFoot;
    public bool wearPanties;

    public bool isGenderMale;
    public Color skinColor;

    public CZodiac Chinese;
    public Zodiac Western;
    public Vector2 Birthday;

    public Location CurrentLoaction;
    public Location NextLocation;

    public Color phoneColor;

    // public Person[] contacts;
    // public BagPack bagPack;
    // public Item[] Inventory;

    public Vector3 physique;

    public float speed;
    public float strength;
    public float brains;

    //public skill[] skills;

    public Vector3 shape;

    public Sprite wig;
    public Color hairColor;

    public Sprite trousers;

    public Sprite eyes;
    public float eyesDistance;
    public Sprite nose;
    public Sprite mouth;
    public Sprite ears;

    public bool hasBeard;
    public Sprite beard;

    public bool IsWearingAnyCloth()
    {
        return item_shirt != null || item_trousers != null || item_socks != null || item_schoes != null || item_gloves != null || item_hat != null || item_glasses != null || wearsHat || wearsGlasses;
    }

    public bool IsWearingFullOutfit()
    {
        return item_shirt != null && item_trousers != null && item_schoes != null;
    }

    public bool IsWearingCategory(ClothItem.ClothingType category)
    {
        return HasEquippedClothCategory(category);
    }

    public bool HasEquippedClothCategory(ClothItem.ClothingType category)
    {
        switch (category)
        {
            case ClothItem.ClothingType.Head:
                return wearsHat || item_hat != null;
            case ClothItem.ClothingType.UpperBody:
                return item_shirt != null;
            case ClothItem.ClothingType.LowerBody:
                return item_trousers != null;
            case ClothItem.ClothingType.Feet:
                return item_schoes != null;
            case ClothItem.ClothingType.Hand:
                return item_gloves != null;
            case ClothItem.ClothingType.Eyes:
                return wearsGlasses || item_glasses != null;
            case ClothItem.ClothingType.Neck:
                return false;
            default:
                return false;
        }
    }

    public bool HasEquippedClothItem(ClothItem clothItem)
    {
        if (clothItem == null)
            return false;

        return HasEquippedClothCategory(clothItem.clothingType);
    }
}
