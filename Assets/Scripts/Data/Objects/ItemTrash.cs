using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "new ItemTrash", menuName = "Item/Trash")]
public class ItemTrash : ScriptableObject
{
    public bool inWork;
    public Sprite img; // Icon for inventory/menu representation
    
    public enum RecyclingType { None, Metal, Paper, Glas, Harzordous, Plastics, Compost }
    public RecyclingType Type;

    public int karmaEffect;
    public int price;
    public int volume_ccm;
    public int weight_gram;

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
