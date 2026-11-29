using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "new Food", menuName = "Item/Food")]
public class ItemFoods : ScriptableObject
{
    public bool inWork;
    public Sprite img;

    public bool isCompound;

    public bool isMystery;
    public ItemFoods Neccesary;
    public ItemFoods[] Ingredients;

    public enum CookingOption { none, freeze, grill, bake, stir, smoke, grind, boil, fry, dress, cut, mix, pan, water }

    public CookingOption[] Options;
    public enum Category
    {
        addetives, alummies, appetizer, Apples, beef, bento, beer, BlueBerry, breakfast, bread, brooth, cabages, cake,
        candy, citrus, colb, coffee, cocktail, coldCuts, condiments, cooki, crustacea, cups, desert, dough, Eggs, EggDish, FastFood, Fat, fish, flour, game, grains, greens,
        hardCheese, herbs, hotSchocolade, ice, juice, Lamb, legumes, liqoure, Melons, milk, misc, mushrooms, mystery, nuts,
        otherFruits, otherVeggies, otherDrinks, oil, pasta, plates, pizza, pork, poultry, puree, RaisingAgent, RedBeery, roots, salads, sandwich, sauce, seafood, seasoning, seeds,
        sideDish, softCheese, softdrink, soda, soup, special, spice, spreads, squash, StoneFruit, sugar, solanaceae, stew, snack, sticks,
        tea, tubers, tropiacl, unique, water, whine, unsorted

    };
    public enum myColor { none, white, red, blue, pink, green, black, brown, yellow, orange, purple }
    public Category Type;
    public myColor[] foodColors;

    public bool isPickUp;
    public bool isItem;
    public bool isEdible;
    public bool isCompund;

    public Location region1;
    public Location region2;
    public Location region3;
    public int storability;

    public int weight;

    public int volume;
    public int price;
    public int unitsPerPack;
    public int usesLeft;
    public int water;
    public int carbs;
    public int protein;
    public int fat;
    public int vitamin;

    public bool isNationalFood;

    public int hasBeenEaten;

    private void Awake()
    {
        if (Ingredients == null)
        {
            Ingredients = new ItemFoods[6];
        }
    }
    public Image GetImage()
    {
        return SpriteToImage(img);
    }

    public int getIngredidentCount()
    {
        int score = 0;
        foreach (ItemFoods i in Ingredients)
        {
            if (i != null)
            {
                score++;
            }

        }

        return score;
    }

    public int getColorCount()
    {
        return foodColors.Length;
    }

    private Image SpriteToImage(Sprite sprite)
    {
        GameObject obj = new GameObject("ImageObject");
        Image imageComponent = obj.AddComponent<Image>();
        imageComponent.sprite = sprite;
        return imageComponent;
    }
    public bool checKOptions(CookingOption option)
    {
        if (Options == null || Options.Length < 1)
        {
            Options = new CookingOption[13];
        }

        foreach (CookingOption o in Options)
        {
            if (option.Equals(o))
            {
                return true;
            }
        }
        return false;
    }

    public bool hasOptions()
    {
        if (Options == null || Options.Length < 1)
        {
            return false;
        }
        foreach (CookingOption o in Options)
        {
            if (o != null)
            {
                return true;
            }
        }
        return false;
    }


    public void ToggleOptions(CookingOption o)
    {
        if (checKOptions(o))
        {
            List<CookingOption> optionList = new List<CookingOption>(Options);
            optionList.Remove(o);
            Options = optionList.ToArray();
        }
        else
        {
            List<CookingOption> optionList = new List<CookingOption>(Options);
            optionList.Add(o);
            Options = optionList.ToArray();
        }
    }

    public bool checkColor(myColor color)
    {
        if (foodColors == null || foodColors.Length < 1)
        {
            foodColors = new myColor[11];
        }

        foreach (myColor c in foodColors)
        {
            if (color == c)
            {
                return true;
            }
        }
        return false;
    }

    public void ToggleColor(myColor mc)
    {
        if (checkColor(mc))
        {
            List<myColor> colorList = new List<myColor>(foodColors);
            colorList.Remove(mc);
            foodColors = colorList.ToArray();
        }
        else
        {
            List<myColor> colorList = new List<myColor>(foodColors);
            colorList.Add(mc);
            foodColors = colorList.ToArray();
        }
    }
    public ItemFoods Replace()
    {
        if (!isCompound) { return this; }
        if (hasOptions()) { return this; }
        if (Neccesary != null) { return Neccesary; }
        return this;
    }
    public string GetSubCategory()
    {
        foreach (var categoryGroup in CategoryExtensions.CategoryGroups)
        {
            if (categoryGroup.Value.Contains(Type))
            {
                return categoryGroup.Key;
            }
        }

        // If the subCategory is not found in any group, return the subCategory itself
        return " no group found ";
    }


}
public static class CategoryExtensions
{
    public static Dictionary<string, List<ItemFoods.Category>> CategoryGroups = new Dictionary<string, List<ItemFoods.Category>>
    {
        { "Fish", new List<ItemFoods.Category> { ItemFoods.Category.fish, ItemFoods.Category.seafood, ItemFoods.Category.crustacea } },
        { "Meat", new List<ItemFoods.Category> { ItemFoods.Category.beef, ItemFoods.Category.poultry, ItemFoods.Category.pork, ItemFoods.Category.Lamb, ItemFoods.Category.colb,
                         ItemFoods.Category.game, ItemFoods.Category.coldCuts } },
        { "unique", new List<ItemFoods.Category> { ItemFoods.Category.unique, ItemFoods.Category.special }},
        { "Dairy", new List<ItemFoods.Category> {ItemFoods.Category.milk, ItemFoods.Category.softCheese, ItemFoods.Category.hardCheese } },
        { "Eggs", new List<ItemFoods.Category> {ItemFoods.Category.Eggs}},
        { "Alkohol", new List<ItemFoods.Category> { ItemFoods.Category.whine, ItemFoods.Category.beer, ItemFoods.Category.liqoure, ItemFoods.Category.otherDrinks, ItemFoods.Category.cocktail}},
        { "Fat", new List<ItemFoods.Category> {ItemFoods.Category.oil, ItemFoods.Category.Fat}},
        { "Intermediates", new List<ItemFoods.Category> {ItemFoods.Category.pasta, ItemFoods.Category.dough, ItemFoods.Category.brooth, ItemFoods.Category.spreads}},
        { "Grains", new List<ItemFoods.Category> {ItemFoods.Category.flour, ItemFoods.Category.nuts, ItemFoods.Category.seeds, ItemFoods.Category.grains}},
        { "Fruits", new List<ItemFoods.Category> {ItemFoods.Category.citrus, ItemFoods.Category.BlueBerry, ItemFoods.Category.StoneFruit, ItemFoods.Category.RedBeery, ItemFoods.Category.Apples,
                            ItemFoods.Category.Melons, ItemFoods.Category.tropiacl, ItemFoods.Category.otherFruits }},
        { "HotDrinks", new List<ItemFoods.Category> {ItemFoods.Category.coffee, ItemFoods.Category.tea, ItemFoods.Category.hotSchocolade }},
        { "Beverage", new List<ItemFoods.Category> {ItemFoods.Category.water, ItemFoods.Category.soda, ItemFoods.Category.juice, ItemFoods.Category.softdrink }},
        { "Flavours", new List<ItemFoods.Category> { ItemFoods.Category.sugar, ItemFoods.Category.spice, ItemFoods.Category.herbs, ItemFoods.Category.sauce, ItemFoods.Category.addetives,
                            ItemFoods.Category.condiments, ItemFoods.Category.seasoning, ItemFoods.Category.RaisingAgent,}},
        { "BackedGoods", new List<ItemFoods.Category> { ItemFoods.Category.bread, ItemFoods.Category.pizza, ItemFoods.Category.cooki, ItemFoods.Category.cake, }},
        { "Veggies", new List<ItemFoods.Category> { ItemFoods.Category.mushrooms, ItemFoods.Category.greens, ItemFoods.Category.alummies, ItemFoods.Category.cabages, ItemFoods.Category.roots,
                            ItemFoods.Category.tubers, ItemFoods.Category.solanaceae, ItemFoods.Category.legumes, ItemFoods.Category.squash, ItemFoods.Category.otherVeggies}},
        { "HotDishes", new List<ItemFoods.Category> { ItemFoods.Category.soup, ItemFoods.Category.stew, ItemFoods.Category.puree, ItemFoods.Category.bento, ItemFoods.Category.sideDish,
                            ItemFoods.Category.appetizer, ItemFoods.Category.EggDish, ItemFoods.Category.FastFood, ItemFoods.Category.mystery, ItemFoods.Category.misc, }},
        { "ColdDishes", new List<ItemFoods.Category> { ItemFoods.Category.candy, ItemFoods.Category.desert, ItemFoods.Category.breakfast,
                            ItemFoods.Category.salads, ItemFoods.Category.ice, ItemFoods.Category.snack, ItemFoods.Category.sandwich, }},
        { "TableWear", new List<ItemFoods.Category> {  ItemFoods.Category.cups,  ItemFoods.Category.sticks,  ItemFoods.Category.plates}},
        { "x", new List<ItemFoods.Category> {ItemFoods.Category.unsorted}}
    
         // Fish, Meat, unique, Dairy, Eggs, Alkohol, Fat, Intermediates, Grains, Fruits, HotDrinks, Beverages, Flavours, BackedGoods, Veggis, Dishes, TableWear
    };
    public static string GetCategoryGroupByCategory(ItemFoods.Category category)
    {
        foreach (var categoryGroup in CategoryGroups)
        {
            if (categoryGroup.Value.Contains(category))
            {
                return categoryGroup.Key;
            }
        }
        return "x";
    }
}
