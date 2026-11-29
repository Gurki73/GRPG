using UnityEngine;

[CreateAssetMenu(fileName = "Inventory_container_", menuName = "Item/Container")]
public class Container : ScriptableObject
{
    public int rank;

    public Sprite img;
    
    [Tooltip("Volume in ccm")]
    public int maxVolume;
    
    [Tooltip("weight in grams")]
    public int maxWeight;
    
    [Tooltip("price in cents")]
    public int Price;

    public ItemEffects effect;
}

