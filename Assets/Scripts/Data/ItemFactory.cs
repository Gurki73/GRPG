// ============ REFACTORED ITEM FACTORY ============
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class ItemFactory : MonoBehaviour
{
    // === SHOP INVENTORY GENERATION ===

    public List<ScriptableObject> GenerateShopInventory(ShopCategory shopCategory, Location location)
    {
        var inventory = new List<ScriptableObject>();
        var luckMod = 1.0f;

        switch (shopCategory)
        {
            // ===== FOOD SHOPS =====
            case ShopCategory.Grocery:
                inventory.AddRange(GetGroceryItems(location));
                break;

            case ShopCategory.FarmersMarket:
                inventory.AddRange(GetFarmersMarketItems(location));
                break;

            case ShopCategory.FarmShop:
                inventory.AddRange(GetFarmShopItems(location));
                break;

            case ShopCategory.Butcher:
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.beef));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.pork));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.poultry));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.Lamb));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.game));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.coldCuts));
                break;

            case ShopCategory.Backer:
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.bread));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.cake));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.cooki));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.pizza));
                break;

            // ===== CLOTHING SHOPS =====
            case ShopCategory.Boutique:
                inventory.AddRange(InGameItemManager.GetAllClothing().Where(c =>
                    c.occasion == ClothItem.ClothingSituation.Party ||
                    c.occasion == ClothItem.ClothingSituation.Business
                ));
                break;

            case ShopCategory.Tailor:
                inventory.AddRange(InGameItemManager.GetAllClothing());
                // Tailors can tint!
                break;

            case ShopCategory.ShoeShop:
                inventory.AddRange(InGameItemManager.GetAllClothing().Where(c =>
                    c.clothingType == ClothItem.ClothingType.Feet
                ));
                break;

            case ShopCategory.FabricStore:
                inventory.AddRange(InGameItemManager.GetAllClothing().Where(c =>
                    c.shouldBeTinted
                ));
                break;

            case ShopCategory.CostumeShop:
                inventory.AddRange(InGameItemManager.GetAllClothing().Where(c =>
                    c.occasion == ClothItem.ClothingSituation.Fighting ||
                    c.occasion == ClothItem.ClothingSituation.Party
                ));
                break;

            case ShopCategory.ThriftStore:
                // Cheap used clothing
                var allClothing = InGameItemManager.GetAllClothing();
                inventory.AddRange(allClothing.Take(Mathf.Min(10, allClothing.Length)));
                break;

            // ===== GENERAL STORES =====
            case ShopCategory.GeneralStore:
                inventory.AddRange(InGameItemManager.GetAllFoods().Take(10));
                inventory.AddRange(InGameItemManager.GetAllHygiene());
                inventory.AddRange(InGameItemManager.GetAllTrash().Take(5));
                break;

            case ShopCategory.ConvenienceStore:
                inventory.AddRange(InGameItemManager.GetFoodItems().Where(f =>
                    f.Type == ItemFoods.Category.snack ||
                    f.Type == ItemFoods.Category.sandwich ||
                    f.Type == ItemFoods.Category.softdrink
                ));
                inventory.AddRange(InGameItemManager.GetAllTrash().Take(3));
                break;

            // ===== TOOL SHOPS =====
            case ShopCategory.Hardware:
                inventory.AddRange(InGameItemManager.GetAllTools());
                inventory.AddRange(InGameItemManager.GetAllSleep());
                break;

            case ShopCategory.KitchenSupplyStore:
                inventory.AddRange(InGameItemManager.GetAllTools());
                break;

            case ShopCategory.OutdoorShop:
                inventory.AddRange(InGameItemManager.GetAllSleep());
                inventory.AddRange(InGameItemManager.GetAllTools());
                break;

            case ShopCategory.LuggageShop:
                inventory.AddRange(InGameItemManager.GetAllContainers());
                break;

            // ===== SPECIALTY SHOPS =====
            case ShopCategory.GiftShop:
                inventory.AddRange(InGameItemManager.GetAllFlowers());
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.candy));
                break;

            case ShopCategory.SouvenirShop:
                inventory.AddRange(InGameItemManager.GetAllSpecial());
                inventory.AddRange(InGameItemManager.GetAllFlowers());
                break;

            case ShopCategory.SpiritShop:
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.whine));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.beer));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.liqoure));
                inventory.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.cocktail));
                break;

            case ShopCategory.BeautySupplyStore:
                inventory.AddRange(InGameItemManager.GetAllHygiene());
                break;

            case ShopCategory.Pharmacy:
                inventory.AddRange(InGameItemManager.GetAllHygiene());
                inventory.AddRange(InGameItemManager.GetAllTrash().Where(t =>
                    t.Type == ItemTrash.RecyclingType.Harzordous
                ));
                break;

            case ShopCategory.Bookstore:
                // Books would be a new type
                break;

            case ShopCategory.GarageSale:
                // Random cheap stuff
                inventory.AddRange(GetGarageSaleItems());
                break;

            case ShopCategory.TravelAgency:
                // Special travel items
                inventory.AddRange(InGameItemManager.GetAllSpecial());
                break;

            default:
                inventory.AddRange(InGameItemManager.GetAllItems().Take(10));
                break;
        }

        // === APPLY FILTERS ===

        // 1. Filter by location (region availability)
        inventory = inventory.Where(item => IsItemAvailableInLocation(item, location)).ToList();

        // 2. Add national dish ingredients (guaranteed)
        var nationalDishes = InGameItemManager.GetNationalDishes(location);
        foreach (var dish in nationalDishes)
        {
            if (!inventory.Contains(dish))
                inventory.Add(dish);
        }

        // 3. Apply luck modifier
        inventory = ApplyLuckModifier(inventory, luckMod);

        // 4. Apply weather effects (no farmer's market on rainy days)
        if (shopCategory == ShopCategory.FarmersMarket && WeatherManager.Instance != null)
        {
            var currentWeather = WeatherManager.Instance.CurrentWeather;
            if (currentWeather == Weather.Rainy ||
                currentWeather == Weather.Stormy)
            {
                inventory.Clear(); // No farmer's market in bad weather
            }
        }

        return inventory;
    }

    // === SHOP-SPECIFIC GENERATORS ===

    private List<ScriptableObject> GetGroceryItems(Location location)
    {
        var items = new List<ScriptableObject>();

        // Vegetables
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.greens));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.cabages));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.roots));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.tubers));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.solanaceae));

        // Fruits
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.citrus));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.Apples));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.StoneFruit));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.tropiacl));

        // Dairy & Eggs
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.milk));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.softCheese));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.hardCheese));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.Eggs));

        // Grains & Baking
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.flour));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.grains));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.sugar));

        // Condiments
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.spice));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.herbs));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.sauce));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.oil));

        return items;
    }

    private List<ScriptableObject> GetFarmersMarketItems(Location location)
    {
        var items = new List<ScriptableObject>();

        // Only local foods
        var allFoods = InGameItemManager.GetAllFoods();
        foreach (var food in allFoods)
        {
            if (food.region1 == location || food.region2 == location || food.region3 == location)
            {
                items.Add(food);
            }
        }

        return items;
    }

    private List<ScriptableObject> GetFarmShopItems(Location location)
    {
        var items = new List<ScriptableObject>();

        // Raw milk, fresh eggs, whole animals
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.milk));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.Eggs));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.beef));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.pork));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.poultry));

        // Bulk items
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.tubers));
        items.AddRange(InGameItemManager.GetFoodsByCategory(ItemFoods.Category.roots));

        return items;
    }

    private List<ScriptableObject> GetGarageSaleItems()
    {
        var items = new List<ScriptableObject>();

        // Random cheap stuff
        items.AddRange(InGameItemManager.GetAllClothing().Take(Random.Range(3, 8)));
        items.AddRange(InGameItemManager.GetAllTrash().Take(Random.Range(2, 5)));
        items.AddRange(InGameItemManager.GetAllTools().Take(Random.Range(1, 3)));
        items.AddRange(InGameItemManager.GetAllFlowers().Take(Random.Range(0, 2)));

        return items;
    }

    // === FILTER HELPERS ===

    private bool IsItemAvailableInLocation(ScriptableObject item, Location location)
    {
        if (item is ItemFoods food)
        {
            return food.region1 == location || food.region2 == location || food.region3 == location;
        }

        if (item is ClothItem cloth)
        {
            return cloth.region1 == location;
        }

        // Most items are available everywhere
        return true;
    }

    private List<ScriptableObject> ApplyLuckModifier(List<ScriptableObject> items, float luck)
    {
        var result = new List<ScriptableObject>();

        foreach (var item in items)
        {
            int price = 0;
            bool isRare = false;

            // Get price from item
            if (item is ItemFoods food)
            {
                price = food.price;
                isRare = food.isNationalFood || food.price > 200;
            }
            else if (item is ClothItem cloth)
            {
                price = cloth.price;
                isRare = cloth.charmEffect > 3 || cloth.price > 500;
            }
            else if (item is ItemToolKitchen tool)
            {
                price = tool.price;
                isRare = tool.timeConsumedBonus < 0 || tool.improoves > 1;
            }
            else if (item is ItemFlowers flower)
            {
                price = flower.price;
                isRare = flower.effect_1 != ItemFlowers.Effects.none;
            }
            else if (item is ItemHygine hygiene)
            {
                price = hygiene.price;
                isRare = hygiene.boostCharm || hygiene.boostKarma;
            }
            else if (item is Container container)
            {
                price = container.Price;
                isRare = container.rank > 2;
            }

            // Skip very rare items on bad luck days
            if (isRare && luck < 0.6f)
                continue;

            // On very lucky days, include more expensive items
            if (price > 300 && luck < 0.7f)
                continue;

            result.Add(item);
        }

        return result;
    }

    // === WORLD PICKUPS ===

    public ScriptableObject GetRandomPickup(Location location, Biome biome)
    {
        // 60% trash, 40% useful
        if (Random.value < 0.6f)
        {
            return InGameItemManager.GetRandomTrash();
        }

        // Useful items based on biome
        switch (biome)
        {
            case Biome.Forest:
                return PickRandom(
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.mushrooms),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.greens),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.BlueBerry),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.RedBeery)
                );

            case Biome.Desert:
                return PickRandom(
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.citrus),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.tropiacl)
                );

            case Biome.Coastal:
                return PickRandom(
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.fish),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.seafood),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.crustacea)
                );

            case Biome.Mountain:
                return PickRandom(
                    InGameItemManager.GetAllClothing().Where(c =>
                        c.weather == ClothItem.ClothingEnviroment.Cold
                    ).Cast<ScriptableObject>().ToList(),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.herbs)
                );

            case Biome.Swamp:
                return PickRandom(
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.mushrooms),
                    InGameItemManager.GetFoodsByCategory(ItemFoods.Category.greens)
                );

            default:
                return InGameItemManager.GetRandomFood();
        }
    }

    private ScriptableObject PickRandom(params List<ItemFoods>[] lists)
    {
        var combined = new List<ScriptableObject>();
        foreach (var list in lists)
        {
            combined.AddRange(list);
        }
        return combined.Count > 0 ? combined[Random.Range(0, combined.Count)] : InGameItemManager.GetRandomTrash();
    }

    private ScriptableObject PickRandom(List<ScriptableObject> list1, List<ItemFoods> list2)
    {
        var combined = new List<ScriptableObject>(list1);
        combined.AddRange(list2);
        return combined.Count > 0 ? combined[Random.Range(0, combined.Count)] : InGameItemManager.GetRandomTrash();
    }
}

// === ENUM EXTENSIONS ===
public enum Biome
{
    Forest,
    Desert,
    Coastal,
    Mountain,
    Plains,
    Swamp,
    Urban,
    Tundra,
    Jungle,
    Rural
}

public class WeatherCondition
{
    // public WeatherConditionGroup Group;
    public Dictionary<Weather, float> WeatherProbabilities;
}

/*
public enum Planet
{
    Mercury,  // Travel/Trade
    Venus,    // Love/Commerce
    Mars,     // Courage/Conflict
    Jupiter,  // Abundance/Luck
    Saturn,   // Discipline/Restriction
    Uranus,   // Innovation/Surprise
    Neptune,  // Dreams/Intuition
    Pluto     // Transformation/Depth
}
*/