using UnityEngine;

[CreateAssetMenu(fileName = "KitchenTool_", menuName = "Item/Tool_Kitchen")]
public class ItemToolKitchen : ScriptableObject
{
    public enum FoodGroup
    {
        none, Fish, Meat, Dairy, Eggs, Alkohol, Fat, Intermediates, Grains, Fruits,
        HotDrinks, Beverage, Flavours, BackedGoods, Veggies, HotDishes, ColdDishes, TableWear
    }
    public FoodGroup bonusOn;
    [Range(-2, 2)] public int improoves;
    [Range(-2, 1)]
    public int timeConsumedBonus
    ;
    public ItemFoods.Category cookingOption;

    public ScriptableObject substitutes;
    public bool inWork;
    public Sprite img;
    public bool needElectricity;
    public int weight;
    public int volume;
    public int price;

}
