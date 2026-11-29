using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Building-", menuName = "Scene/Building")]
public class Building : ScriptableObject
{
    public enum BuildingType { none, commercial, residential, traffic, publicService, special, industrial }
    public BuildingType buildingType;
    
    public enum CookingSituation { none, fullEquipped, smallKitchen, coldKitchen, cafe, homeCooking, bar, fastFood, campfire, bbq }
    public CookingSituation cookingSituation;
    public enum ShopType
    {
        none, butcher, grocery, kiosk, supermarket, hairdresser, tailor, clothing, bookshop, flowers, gifts, farmerMarket,
        farm, fishShop, sweetsShop, bakery, auctionHouse, postOffice, mall
    }
    public ShopType[] shopTypes;
    public enum RestaurantType { none, bar, pub, foodTruck, cafe, fastFood, restaurant, vendingMachine }
    public RestaurantType[] restaurantTypes;
    public enum IngredientCategory
    {
        Fish, Meat, unique, Dairy, Eggs, Alkohol, Fat, Intermediates, Grains, Fruits, HotDrinks,
        Beverages, Flavours, BakedGoods, Veggies, Dishes, TableWare
    }
    public string subType;
    public IngredientCategory[] ingredients;
    public Location location;
    public IngredientCategory[] ingredientCategory;
    public int quality;
    public bool isInWork = true;
    public BuildingType mainType;
    public Sprite img;
    public bool requiresKey;
    public ItemFoods.CookingOption[] availableCookingOptions;
    public int rarityLevel;

    public Vector2Int[] sizes;
    public Vector2Int actualSize;
}
