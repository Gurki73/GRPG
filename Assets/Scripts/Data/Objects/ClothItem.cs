using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "new ClothItem", menuName = "Item/Cloth")]
public class ClothItem : ScriptableObject
{
    public bool inWork;
    public Sprite sprite; // Sprite to use on 2D character during gameplay
    public Sprite img; // Icon for inventory/menu representation
    public bool shouldBeTinted;
    public enum ClothingType { Head, UpperBody, LowerBody, Feet, Hand, Eyes, Neck }
    public ClothingType clothingType;

    public enum ClothingGender { Unisex, Male, Female }
    public ClothingGender clothingGender;

    public enum ClothingEnviroment { None, Hot, Cold, Wet, Harmfull, other_1, other_2 }
    public ClothingEnviroment weather;
    
    public enum ClothingSituation { Traveling, Kitchen, Sleeping, Fighting, Party, Business, Casual, other_A, other_B }
    public ClothingSituation occasion;

    public int defaultDurability_days;
    private int durability;
    
    private Color tintColor;

    public int charmEffect;
    public int price;
    public int volume_ccm;
    public int weight_gram;

    public Location region1;

    public Vector2 pivotPoint; // Pivot point for positioning the sprite on the character

    public Image GetImage()
    {
        return SpriteToImage(img);
    }

    private Image SpriteToImage(Sprite sprite)
    {
        GameObject obj = new GameObject("ImageObject");
        Image imageComponent = obj.AddComponent<Image>();
        imageComponent.sprite = sprite;
        return imageComponent;
    }
}
