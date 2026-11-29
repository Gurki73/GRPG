// ============ ENHANCED ITEM MANAGER ============
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum ShopCategory
{
    Grocery,                // A store selling veggies and fruits and prossesd foods
    GeneralStore,           // A store selling a selection from all item classes
    Hardware,               // A store selling tools and hardware supplies
    Boutique,               // A small, fashionable store selling clothes and accessories
    GiftShop,               // A store selling flowers and sweets
    FarmersMarket,          // A market selling only local foods
    FarmShop,               // A shop selling rare items like raw milk, fresh eggs, sloughtered livestuff, large numbers like box of potatos
    GarageSale,             // A Rabdom() sale of used clothes, random stuff verry cheap a dwelling houses
    Tailor,                 // A shop selling customizeable clothes (color, maybe image size )
    ShoeShop,               // A store specializing in footwear
    FabricStore,            // A store selling fabrics and sewing supplies
    SouvenirShop,           // A shop selling mementos and souvenirs ( not desided yet, maybe combine stuff with already implemented flags, postcards with building from map etc. fits travelling theme must have)
    SpiritShop,             // A store selling alcoholic beverages and tobacco products
    TravelAgency,           // A travel agency offering transportation and vacation packages like tickets for boats and planes cheaper, oportunities for fast travel
    KitchenSupplyStore,     // A store selling cooking utensils and kitchen equipment
    CostumeShop,            // A store selling costumes and accessories ( like the unique stuff not customiceable)
    LuggageShop,            // A store specializing in luggage and travel gear
    ConvenienceStore,       // A small store offering a limited selection of everyday items
    ThriftStore,            // A store selling secondhand goods at discounted prices, only shop to buy stuff limited like one purchase a day or price limit
    BeautySupplyStore,      // A store selling cosmetics and beauty products
    Pharmacy,               // A store selling medications and health supplies
    OutdoorShop,            // A store selling outdoor equipment and camping gear
    Bookstore,              // A store selling books and periodicals
    Butcher,                // A store selling meat
    Backer                  // A store selling baked goods
}

public static class InGameItemManager
{
    // === ALL ITEM DATABASES ===
    private static ItemFoods[] allFoods;
    private static ClothItem[] allClothing;
    private static ItemTrash[] allTrash;
    private static ItemFlowers[] allFlowers;
    private static ItemHygine[] allHygiene;
    private static ItemToolKitchen[] allTools;
    private static ItemSleep[] allSleep;
    private static ItemWeapon[] allWeapons;
    private static ItemSpecial[] allSpecial;
    private static Container[] allContainers;

    // === FOOD SUB-CATEGORIES ===
    private static List<ItemFoods> foodItems = new List<ItemFoods>();
    private static List<ItemFoods> foodIntermedias = new List<ItemFoods>();
    private static List<ItemFoods> foodIngredients = new List<ItemFoods>();
    private static List<ItemFoods> foodDishes = new List<ItemFoods>();
    private static List<ItemFoods> foodProvisions = new List<ItemFoods>();

    // === MASTER ITEM LIST ===
    private static List<ScriptableObject> allItems = new List<ScriptableObject>();


    // === INITIALIZATION ===
    static InGameItemManager()
    {
        Initialize();
    }

    public static void Initialize()
    {
        PopulateAllItems();
        PopulateFoods();
        BuildMasterList();
    }

    public static bool HasItem(ScriptableObject item, int quantity = 1)
    {
        if (InventoryManager.Instance == null) return false;
        return InventoryManager.Instance.HasItem(item, quantity);
    }

    private static void PopulateAllItems()
    {
        allFoods = Resources.LoadAll<ItemFoods>("Food");
        allClothing = Resources.LoadAll<ClothItem>("Clothing");
        allTrash = Resources.LoadAll<ItemTrash>("Trash");
        allFlowers = Resources.LoadAll<ItemFlowers>("Flowers");
        allHygiene = Resources.LoadAll<ItemHygine>("Hygiene");
        allTools = Resources.LoadAll<ItemToolKitchen>("Tools");
        allSleep = Resources.LoadAll<ItemSleep>("Sleep");
        allWeapons = Resources.LoadAll<ItemWeapon>("Weapons");
        allSpecial = Resources.LoadAll<ItemSpecial>("Special");
        allContainers = Resources.LoadAll<Container>("Containers");
    }

    private static void PopulateFoods()
    {
        foreach (ItemFoods i in allFoods)
        {
            if (i.isItem)
            {
                foodItems.Add(i);
                if (i.isCompound && i.isEdible)
                {
                    foodProvisions.Add(i);
                }
                if (!i.isCompound)
                {
                    foodIngredients.Add(i);
                }
            }

            if (i.isCompund)
            {
                foodIntermedias.Add(i);
                foodIngredients.Add(i);
                continue;
            }

            if (i.isCompound)
            {
                if (i.getIngredidentCount() > 1)
                {
                    foodDishes.Add(i);
                }
            }
        }
    }

    private static void BuildMasterList()
    {
        allItems.Clear();
        allItems.AddRange(allFoods);
        allItems.AddRange(allClothing);
        allItems.AddRange(allTrash);
        allItems.AddRange(allFlowers);
        allItems.AddRange(allHygiene);
        allItems.AddRange(allTools);
        allItems.AddRange(allSleep);
        allItems.AddRange(allWeapons);
        allItems.AddRange(allSpecial);
        allItems.AddRange(allContainers);
    }

    // === PUBLIC ACCESSORS ===

    public static ScriptableObject[] GetAllItems()
    {
        return allItems.ToArray();
    }

    public static ItemFoods[] GetAllFoods() => allFoods;
    public static ClothItem[] GetAllClothing() => allClothing;
    public static ItemTrash[] GetAllTrash() => allTrash;
    public static ItemFlowers[] GetAllFlowers() => allFlowers;
    public static ItemHygine[] GetAllHygiene() => allHygiene;
    public static ItemToolKitchen[] GetAllTools() => allTools;
    public static ItemSleep[] GetAllSleep() => allSleep;
    public static ItemWeapon[] GetAllWeapons() => allWeapons;
    public static ItemSpecial[] GetAllSpecial() => allSpecial;
    public static Container[] GetAllContainers() => allContainers;

    // === FOOD ACCESSORS ===
    public static ItemFoods[] GetFoodDishes() => foodDishes.ToArray();
    public static ItemFoods[] GetFoodItems() => foodItems.ToArray();
    public static ItemFoods[] GetFoodIntermedias() => foodIntermedias.ToArray();
    public static ItemFoods[] GetFoodIngredients() => foodIngredients.ToArray();
    public static ItemFoods[] GetFoodProvisions() => foodProvisions.ToArray();

    public static int GetFoodDishesCount() => foodDishes.Count;
    public static int GetFoodItemsCount() => foodItems.Count;
    public static int GetFoodIngredientsCount() => foodIngredients.Count;
    public static int GetFoodIntermediasCount() => foodIntermedias.Count;

    // === FILTERED ACCESS ===

    public static List<ItemFoods> GetFoodsByCategory(ItemFoods.Category category)
    {
        return foodItems.Where(f => f.Type == category).ToList();
    }

    public static List<ItemFoods> GetFoodsBySubCategory(string subCategory)
    {
        return foodItems.Where(f => f.GetSubCategory() == subCategory).ToList();
    }

    public static List<ItemFoods> GetNationalDishes(Location location)
    {
        return foodItems.Where(f => f.isNationalFood && f.region1 == location).ToList();
    }

    public static List<ClothItem> GetClothingByType(ClothItem.ClothingType type)
    {
        return allClothing.Where(c => c.clothingType == type).ToList();
    }

    public static List<ClothItem> GetClothingByOccasion(ClothItem.ClothingSituation situation)
    {
        return allClothing.Where(c => c.occasion == situation).ToList();
    }

    // === RANDOM SELECTION ===

    public static ScriptableObject GetRandomItem()
    {
        if (allItems.Count == 0) return null;
        return allItems[Random.Range(0, allItems.Count)];
    }

    public static T GetRandomItemOfType<T>() where T : ScriptableObject
    {
        var items = allItems.OfType<T>().ToList();
        if (items.Count == 0) return null;
        return items[Random.Range(0, items.Count)];
    }

    public static ScriptableObject GetRandomFood()
    {
        if (foodItems.Count == 0) return null;
        return foodItems[Random.Range(0, foodItems.Count)];
    }

    public static ScriptableObject GetRandomIngredient()
    {
        if (foodIngredients.Count == 0) return null;
        return foodIngredients[Random.Range(0, foodIngredients.Count)];
    }

    public static ScriptableObject GetRandomDish()
    {
        if (foodDishes.Count == 0) return null;
        return foodDishes[Random.Range(0, foodDishes.Count)];
    }

    public static ScriptableObject GetRandomClothing()
    {
        if (allClothing.Length == 0) return null;
        return allClothing[Random.Range(0, allClothing.Length)];
    }

    public static ScriptableObject GetRandomTrash()
    {
        if (allTrash.Length == 0) return null;
        return allTrash[Random.Range(0, allTrash.Length)];
    }
}

// === CONVENIENCE WRAPPER ===
public static class Food
{
    public static ItemFoods[] GetFoodIngredients() => InGameItemManager.GetFoodIngredients();
    public static ItemFoods[] GetItems() => InGameItemManager.GetFoodItems();
    public static ItemFoods[] GetIntermedias() => InGameItemManager.GetFoodIntermedias();
    public static ItemFoods[] GetDishes() => InGameItemManager.GetFoodDishes();

    public static ItemFoods[] GetDishes(int count)
    {
        var dishes = InGameItemManager.GetFoodDishes();
        return GetRandomSubset(dishes, count);
    }

    public static ItemFoods[] GetItems(int count)
    {
        var items = InGameItemManager.GetFoodItems();
        return GetRandomSubset(items, count);
    }

    public static ItemFoods[] GetIngredients(int count)
    {
        var ingredients = InGameItemManager.GetFoodIngredients();
        return GetRandomSubset(ingredients, count);
    }

    private static T[] GetRandomSubset<T>(T[] array, int count)
    {
        if (count >= array.Length) return array;

        var result = new List<T>();
        var temp = new List<T>(array);

        for (int i = 0; i < count && temp.Count > 0; i++)
        {
            int index = Random.Range(0, temp.Count);
            result.Add(temp[index]);
            temp.RemoveAt(index);
        }

        return result.ToArray();
    }
}