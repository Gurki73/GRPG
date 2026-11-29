using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class FoodStatisticsWindow : EditorWindow
{
    private List<ItemFoods> IconMissing = new List<ItemFoods>();
    private ItemFoods[] allFoods;
    private List<ItemFoods> dishes = new List<ItemFoods>();
    private List<ItemFoods> recipeMissing = new List<ItemFoods>();
    private List<ItemFoods> edigtables = new List<ItemFoods>();
    private List<ItemFoods> intermediates = new List<ItemFoods>();
    private List<ItemFoods> replacements = new List<ItemFoods>();
    private List<ItemFoods> mysteryFoods = new List<ItemFoods>();
    private List<ItemFoods> pickUps = new List<ItemFoods>();
    private List<ItemFoods> noneFoods = new List<ItemFoods>();
    private List<ItemFoods> cookingMissing = new List<ItemFoods>();
    private List<ItemFoods> nationalDishes = new List<ItemFoods>();
    private List<ItemFoods> regionMissing = new List<ItemFoods>();

    private int noCooking = 0;
    private int freeze = 0;
    private int water = 0;
    private int dress = 0;
    private int stir = 0;
    private int mix = 0;
    private int cut = 0;
    private int grind = 0;
    private int smoke = 0;
    private int boil = 0;
    private int grill = 0;
    private int fry = 0;
    private int bake = 0; 
    private int pan = 0;

    private bool showDishes = false;
    private bool showIntermediates = false;
    private bool showReplacables = false;
    private bool showItems = false;
    private bool showMystery = false;

    private bool showNationalDishes = false;
    private bool showCarryables = false;
    private bool showEdibles = false;

    private int filterButtonWidth = 160;

    [MenuItem("Tools/Statistics/Food")]
    public static void ShowWindow()
    {
        FoodStatisticsWindow window = (FoodStatisticsWindow)GetWindow(typeof(FoodStatisticsWindow));
        window.titleContent = new GUIContent("Food Statistics");
        window.Show();
        window.PopulateFoodArrays();
    }

    private void OnGUI()
    {
        GUILayout.BeginVertical("box");

        GUILayout.Label("Food Statistics", EditorStyles.boldLabel);

        showStatistics();
        GUILayout.Space(10);
        showFilterBar();
        GUILayout.Space(10);
        showDetails();

        GUILayout.EndVertical();
    }

    private void showStatistics()
    {
        GUILayout.BeginVertical("box");

        GUILayout.Label("Statistics:", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();
        
        showTotals();
        showCookings();

        GUILayout.EndHorizontal();

        GUILayout.EndVertical();
    }
    private void showCookings()
    {
        GUILayout.BeginVertical();
        // GUILayout.Label($"No Cooking:{noCooking}", GUILayout.Width(200));
        GUILayout.Label($"Freeze:    {freeze}", GUILayout.Width(200));
        GUILayout.Label($"Dress:     {dress}", GUILayout.Width(200));
        GUILayout.Label($"Stir:      {stir}", GUILayout.Width(200));
        GUILayout.Label($"Mix:       {mix}", GUILayout.Width(200));
        GUILayout.Label($"Cut:       {cut}", GUILayout.Width(200));
        GUILayout.Label($"Grind:     {grind}", GUILayout.Width(200));
        GUILayout.Label($"Smoke:     {smoke}", GUILayout.Width(200));
        GUILayout.Label($"Boil:      {boil}", GUILayout.Width(200));
        GUILayout.Label($"Grill:     {grill}", GUILayout.Width(200));
        GUILayout.Label($"Fry:       {fry}", GUILayout.Width(200));
        GUILayout.Label($"Bake:      {bake}", GUILayout.Width(200));
        GUILayout.Label($"Pan:       {pan}", GUILayout.Width(200));
        //bGUILayout.Label($"Water: {water}", GUILayout.Width(200));
        int t = freeze + dress + stir + mix + cut + grind + smoke + boil + grill + fry + bake + pan;
        GUILayout.Space(10);
        GUILayout.Label($"total:       {t}", GUILayout.Width(200));
        GUILayout.EndVertical();
    }
    private void showTotals()
    {
        GUILayout.BeginVertical();
        GUILayout.Label($"Total Items: {allFoods.Length}", GUILayout.Width(200));
        GUILayout.Label($"Total national: {nationalDishes.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total Recipe Missing: {recipeMissing.Count}", GUILayout.Width(200));
        GUILayout.Space(10);
        GUILayout.Label($"Total Dishes: {dishes.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total Edibles: {edigtables.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total Intermediates: {intermediates.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total Replacements: {replacements.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total Mystery Foods: {mysteryFoods.Count}", GUILayout.Width(200));
        GUILayout.Label($"Total none Foods: {noneFoods.Count}", GUILayout.Width(200));
        int t = dishes.Count + edigtables.Count + intermediates.Count + replacements.Count + mysteryFoods.Count + noneFoods.Count;
        GUILayout.Space(10);
        GUILayout.Label($"total:       {t}", GUILayout.Width(200));
        GUILayout.EndVertical();
    }
    private void clearCounter()
    {
        noCooking = 0;
        freeze = 0;
        water = 0;
        dress = 0;
        stir = 0;
        mix = 0;
        cut = 0;
        grind = 0;
        smoke = 0;
        boil = 0;
        grill = 0;
        fry = 0;
        bake = 0; 
        pan = 0;
    }

    private void clearLists()
    {
        IconMissing = new List<ItemFoods>();
        this.allFoods = new ItemFoods[0];
        dishes = new List<ItemFoods>();
        edigtables = new List<ItemFoods>();
        intermediates = new List<ItemFoods>();
        replacements = new List<ItemFoods>();
        mysteryFoods = new List<ItemFoods>();
        pickUps = new List<ItemFoods>();
        noneFoods = new List<ItemFoods>();
        recipeMissing = new List<ItemFoods>();
        cookingMissing = new List<ItemFoods>();
        nationalDishes = new List<ItemFoods>();
        regionMissing = new List<ItemFoods>();
    }

    private void clearFilter()
    {
        showDishes = false;
        showIntermediates = false;
        showReplacables = false;
        showItems = false;
        showMystery = false;
    }

    private void ToggleButton(ref bool currentValue, string label)
    {
        bool clicked = GUILayout.Toggle(currentValue, label, GUILayout.Width(filterButtonWidth));
        if (clicked)
        {
            clearFilter();
            UpdateStatistics();
            currentValue = true;
        }
    }

    private void showFilterBar()
    {
        GUILayout.BeginVertical("box");

        GUILayout.Label("Filter Bar:", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Update", GUILayout.Width(filterButtonWidth)))
        {
            UpdateStatistics();
        }

        ToggleButton(ref showDishes, "Dishes");
        ToggleButton(ref showIntermediates, "Intermediates");
        ToggleButton(ref showReplacables, "Replacables");
        ToggleButton(ref showItems, "Items");
        ToggleButton(ref showMystery, "Mystery");

        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (showDishes)
        {
            ToggleButton(ref showNationalDishes, "National Dishes");
            ToggleButton(ref showCarryables, "Carryables");
            ToggleButton(ref showEdibles, "Edibles");
        }
        GUILayout.EndHorizontal();

        GUILayout.EndVertical();
    }

    private void UpdateStatistics()
    {
        clearLists();
        clearCounter();
        PopulateFoodArrays();
    }

    private void showDetails()
    {
        GUILayout.Label("Details:", EditorStyles.boldLabel);

        // Add your details GUI elements here
    }


    private void PopulateFoodArrays()
    {
        allFoods = Resources.LoadAll<ItemFoods>("Food");
        foreach( ItemFoods i in allFoods)
        {
            // Debug.Log(i.name + "Mystery: " +i.isMystery);
            if (i.isMystery)
            {
                mysteryFoods.Add(i);
                continue;
            }
            if (i.img == null)
            {
                IconMissing.Add(i);
                continue;
            }
            if (i.isCompound)
            {
                handleDishes(i);
            }
            if (i.isItem && !i.isCompound)
            {
                handleItems(i);
            }
        }
    }
    private void handleDishes(ItemFoods i)
    {
        int totalIngredients = 0;
        if (i.isNationalFood){
            nationalDishes.Add(i);
        }
        if (i.Neccesary != null)
        {
            totalIngredients = 1;
        }
        totalIngredients += countIngredients(i.Ingredients);
        if (totalIngredients < 1)
        {
            recipeMissing.Add(i);
            return  ;
        }
        if (totalIngredients == 1)
        {
            replacements.Add(i);
        }
        else if (i.isItem && totalIngredients > 0)
        {
            intermediates.Add(i);
        }
        else
        {
            recipeMissing.Add(i);
        }

        if (countOptions(i.Options) > 0)
        {
            if (i.isNationalFood)
            {
                nationalDishes.Add(i);
            }
            else
            {
                dishes.Add(i);
            }
            addUpOptions(i);
        }
    }

    private void handleItems(ItemFoods i)
    {
        if (i.isEdible)
        {
            edigtables.Add(i);
        }
        else
        {
            noneFoods.Add(i);
        }

        addUpOptions(i);
    }
    private void addUpOptions(ItemFoods i)
    {   
        foreach (ItemFoods.CookingOption co in i.Options)
        {
            switch (co)
            {
                case ItemFoods.CookingOption.none :
                    noCooking++;
                    break;
                case ItemFoods.CookingOption.freeze :
                    freeze++;
                    break;
                case ItemFoods.CookingOption.grill :
                    grill++;
                    break;
                case ItemFoods.CookingOption.bake :
                    bake++;
                    break;
                case ItemFoods.CookingOption.stir :
                    stir++;
                    break;
                case ItemFoods.CookingOption.smoke :
                    smoke++;
                    break;
                case ItemFoods.CookingOption.grind :
                    grind++;
                    break;
                case ItemFoods.CookingOption.boil :
                    boil++;
                    break;
                case ItemFoods.CookingOption.fry :
                    fry++;
                    break;
                case ItemFoods.CookingOption.dress :
                    dress++;
                    break;
                case ItemFoods.CookingOption.cut :
                    cut++;
                    break;
                case ItemFoods.CookingOption.mix :
                    mix++;
                    break;
                case ItemFoods.CookingOption.pan :
                    pan++;
                    break;
            }
        }
    }
  
    private int countIngredients(ItemFoods[] ingredients)
    {
        int c = 0;
        for (int i = 0; i < 6; i++)
        {
            if (ingredients[i] != null ) c++;
        }
        return c;
    }

    private int countOptions(ItemFoods.CookingOption[] options)
    {
        int c = 0;
        foreach (ItemFoods.CookingOption o in options)
        {
            if (o != ItemFoods.CookingOption.none) c++;
        }
        return c;
    }

}
