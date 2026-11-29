using System;
using System.Collections.Generic;
using UnityEngine;


public class CharacterManager : MonoBehaviour
{

    public GameObject Player;

    public GameObject Player_Face_Head;
    public GameObject Player_Face_Eye_Left;
    public GameObject Player_Face_Eye_Right;
    public GameObject Player_Face_Eye_Left_Closed;
    public GameObject Player_Face_Eye_Right_Closed;
    public GameObject Player_Face_Nose;
    public GameObject Player_Face_Mouth;
    public GameObject Player_Face_Ear_Left;
    public GameObject Player_Face_Ear_Right;
    public GameObject Player_Face_Wig;
    public GameObject Player_Face_Hairline;

    public GameObject Player_Body_Torso_Male;
    public GameObject Player_Body_Torso_Female;
    public GameObject Player_Body_Shirt;
    public GameObject Player_Body_Hip_Male;
    public GameObject Player_Body_Hip_Female;
    public GameObject Player_Body_Trouser;
    public GameObject Player_Body_Hand_Left;
    public GameObject Player_Body_Hand_Right;
    public GameObject Player_Body_Foot_Left;
    public GameObject Player_Body_Foot_Right;
    public GameObject Player_Body_Shoe_Left;
    public GameObject Player_Body_Shoe_Right;
    private static CharacterManager _instance;





    public static CharacterManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<CharacterManager>();

                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(CharacterManager).ToString());
                    _instance = singletonObject.AddComponent<CharacterManager>();
                }
            }
            return _instance;
        }
    }


    public int getCharm(int charIndex)
    {
        // return Players[charIndex].politness;
        return 0; // Placeholder return value
    }
    private void OnApplicationQuit()
    {
        _instance = null;
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }


}

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character")]
public class Character : ScriptableObject
{
    public enum GenderType { Male, Female }
    public enum SkinColorType { Dark, Light, Olive }
    public enum Zodiac { Aries, Taurus, Gemini, Cancer, Leo, Virgo, Libra, Scorpio, Sagittarius, Capricorn, Aquarius, Pisces }
    public enum ChineseZodiac { Rat, Ox, Tiger, Rabbit, Dragon, Snake, Horse, Goat, Monkey, Rooster, Dog, Pig }

    public GenderType Gender;
    public Zodiac ZodiacSign;
    public ChineseZodiac ChineseZodiacSign;
    public Container Backpack;

    [Range(-12, 12)] public int Politeness;
    [Range(-12, 12)] public int Activeness;
    [Range(-12, 12)] public int Karma;
    [Range(0, 30)] public int Health;

    public Color SkinColor;
    public Color MobilePhoneColor;

    public List<ItemTrash> Inventory_Trash;
    public List<ClothItem> Inventory_currentCloth;
    public List<ClothItem> Inventory_spareCloth;
    public List<ItemFoods> Inventory_Foods;
    public List<ItemFlowers> Inventory_Flowers;
    public List<ItemHygine> Inventory_Hygine;
    public List<ItemSpecial> Inventory_Special;

    [SerializeField, Range(0, 100)] private int tiredness = 100;
    [SerializeField, Range(0, 100)] private int hunger = 100;
    [SerializeField, Range(0, 100)] private int hourlyTirednessDrain = 1;
    [SerializeField, Range(0, 100)] private int hourlyHungerDrain = 1;

    private void OnEnable()
    {
        TimeManager.OnHourPassed += OnHourPassed;
    }

    private void OnDisable()
    {
        TimeManager.OnHourPassed -= OnHourPassed;
    }

    private void OnHourPassed()
    {
        DecreaseTiredness(hourlyTirednessDrain);
        DecreaseHunger(hourlyHungerDrain);
    }

    private void DecreaseTiredness(int amount)
    {
        tiredness = Mathf.Max(0, tiredness - amount);
    }

    private void DecreaseHunger(int amount)
    {
        hunger = Mathf.Max(0, hunger - amount);
    }

    public void Sleep(int recovery)
    {
        tiredness = Mathf.Min(100, tiredness + recovery);
    }

    public void Eat(int nutrition)
    {
        hunger = Mathf.Min(100, hunger + nutrition);
    }

    public bool HasEquippedCategory(ClothItem.ClothingType category)
    {
        foreach (var cloth in Inventory_currentCloth)
        {
            if (cloth.clothingType == category)
            {
                return true;
            }
        }
        return false;
    }

    public bool HasEquippedClothItem(string itemName)
    {
        foreach (var cloth in Inventory_currentCloth)
        {
            if (cloth.name == itemName)
            {
                return true;
            }
        }
        return false;
    }

    public bool HasEquippedClothItem(ClothItem clothItem)
    {
        return Inventory_currentCloth.Contains(clothItem);
    }

    public List<ClothItem> GetEquippedItemsByCategory(ClothItem.ClothingType category)
    {
        List<ClothItem> items = new List<ClothItem>();
        foreach (var cloth in Inventory_currentCloth)
        {
            if (cloth.clothingType == category)
            {
                items.Add(cloth);
            }
        }
        return items;
    }

    public bool IsWearingAnyCloth()
    {
        return Inventory_currentCloth.Count > 0;
    }

    public bool IsWearingFullOutfit()
    {
        // Check if character is wearing at least one item from each major category
        bool hasUpperBody = HasEquippedCategory(ClothItem.ClothingType.UpperBody);
        bool hasLowerBody = HasEquippedCategory(ClothItem.ClothingType.LowerBody);
        bool hasFeet = HasEquippedCategory(ClothItem.ClothingType.Feet);

        return hasUpperBody && hasLowerBody && hasFeet;
    }

    public bool IsWearingCategory(ClothItem.ClothingType category)
    {
        return HasEquippedCategory(category);
    }

    private void UpdateBodyPartsVisibility()
    {
        CharacterManager characterManager = CharacterManager.Instance;

        characterManager.Player_Body_Torso_Male.SetActive(Gender == GenderType.Male);
        characterManager.Player_Body_Torso_Female.SetActive(Gender == GenderType.Female);
        characterManager.Player_Body_Hip_Male.SetActive(Gender == GenderType.Male);
        characterManager.Player_Body_Hip_Female.SetActive(Gender == GenderType.Female);
        characterManager.Player_Body_Foot_Left.SetActive(true);
        characterManager.Player_Body_Foot_Right.SetActive(true);

        foreach (var cloth in Inventory_currentCloth)
        {
            switch (cloth.clothingType)
            {
                case ClothItem.ClothingType.UpperBody:
                    characterManager.Player_Body_Torso_Male.SetActive(false);
                    characterManager.Player_Body_Torso_Female.SetActive(false);
                    break;
                case ClothItem.ClothingType.LowerBody:

                    characterManager.Player_Body_Hip_Male.SetActive(false);
                    characterManager.Player_Body_Hip_Female.SetActive(false);
                    break;
                case ClothItem.ClothingType.Feet:
                    characterManager.Player_Body_Foot_Left.SetActive(false);
                    characterManager.Player_Body_Foot_Right.SetActive(false);
                    break;
            }
        }
    }

    public int GetTiredness()
    {
        return tiredness;
    }

    public int GetHunger()
    {
        return hunger;
    }

    [Obsolete("Use GetTiredness instead.")]
    public int GetSleepyness()
    {
        return GetTiredness();
    }

    private Color CreateSkinColor(SkinColorType type)
    {
        switch (type)
        {
            case SkinColorType.Dark:
                return new Color(0.3f, 0.2f, 0.1f);
            case SkinColorType.Light:
                return new Color(1.0f, 0.8f, 0.6f);
            case SkinColorType.Olive:
                return new Color(0.6f, 0.5f, 0.4f);
            default:
                return Color.white;
        }
    }
}

[CreateAssetMenu(fileName = "NewFace", menuName = "Face")]
public class Face : ScriptableObject
{
    [SerializeField] private Sprite Eye;
    [SerializeField] private Sprite Nose;
    [SerializeField] private Sprite Mouth;
    [SerializeField] private Sprite Ear;
    [SerializeField] private Sprite Wig;
    [SerializeField] private Color WigColor;
}

public static class ClothHelper
{
    // Convert ItemCloth to ClothItem
    public static ClothItem ConvertToClothItem(ItemCloth itemCloth)
    {
        ClothItem clothItem = ScriptableObject.CreateInstance<ClothItem>();
        // Map properties from ItemCloth to ClothItem
        clothItem.name = itemCloth.name;
        clothItem.clothingType = MapCategoryToClothingType(itemCloth.category);
        // Add other property mappings as needed
        return clothItem;
    }

    // Convert ClothItem to ItemCloth
    public static ItemCloth ConvertToItemCloth(ClothItem clothItem)
    {
        ItemCloth itemCloth = new ItemCloth(null);
        itemCloth.name = clothItem.name;
        itemCloth.category = MapClothingTypeToCategory(clothItem.clothingType);
        // Add other property mappings as needed
        return itemCloth;
    }

    private static ClothItem.ClothingType MapCategoryToClothingType(string category)
    {
        switch (category.ToLower())
        {
            case "upperbody":
            case "shirt":
            case "top":
                return ClothItem.ClothingType.UpperBody;
            case "lowerbody":
            case "trousers":
            case "pants":
            case "bottom":
                return ClothItem.ClothingType.LowerBody;
            case "feet":
            case "shoes":
            case "footwear":
                return ClothItem.ClothingType.Feet;
            default:
                return ClothItem.ClothingType.UpperBody; // Default
        }
    }

    private static string MapClothingTypeToCategory(ClothItem.ClothingType type)
    {
        switch (type)
        {
            case ClothItem.ClothingType.UpperBody:
                return "UpperBody";
            case ClothItem.ClothingType.LowerBody:
                return "LowerBody";
            case ClothItem.ClothingType.Feet:
                return "Feet";
            default:
                return "UpperBody";
        }
    }

}