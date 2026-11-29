using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;
using System;

public class FoodItemGenerator : EditorWindow
{
    private Sprite allOptions;

    private FoodPicker foodPicker;

    private ItemFoods slot_item;
    private int slot_index;

    public static FoodItemGenerator Instance;
    public SpriteRenderer spriteRenderer;
    Color customBrown = new Color(0.5f, 0.2f, 0.0f);
    Color customOrange = new Color(1.0f, 0.5f, 0.0f);
    Color customPurple = new Color(0.5f, 0.0f, 0.5f);
    Color customPink = new Color(1.0f, 0.41f, 0.70f);

    private Texture2D selectedFood;
    private int currentSliceIndex = 0;

    private Dictionary<string, Dictionary<string, int>> categoryStatistics = new Dictionary<string, Dictionary<string, int>>();

    private Texture2D[] FoodItems;

    private int itemsPerSreen = 6;
    private int totalItems = 0;
    private int inWorkCount = 0;
    private List<ItemFoods> inWorkFoods = new List<ItemFoods>();

    public ItemFoods[] allFoods;

    private bool showInWork = false;
    private bool showIntermedias = false;
    private bool showRecipe = false;
    private bool showItems = false;
    private bool showEdible = false;
    private bool showPickUp = false;
    private bool showMystery = false;
    private bool showNational = false;

    private bool showType = false;

    private ItemFoods.Category showTypeType;

    private ItemFoods[] PopulateSkillsArray()
    {
        allFoods = Resources.LoadAll<ItemFoods>("Items/Food");
        totalItems = allFoods.Length;
        return allFoods;
    }
    private void OnEnable()
    {
        FoodEventManager.FoodPickerButtonClicked += HandleFoodPickerButtonClicked;
    }

    private void HandleFoodPickerButtonClicked(ItemFoods selectedItem)
    {
        // Debug.Log(selectedItem.name);
        if (selectedItem is UnityEngine.Object && selectedItem.GetType() == typeof(ItemFoods))
        {
            if (slot_index == 7)
            {
                slot_item.Neccesary = selectedItem;
                EditorUtility.SetDirty(slot_item);
            }
            else if (slot_index >= 0 && slot_index <= 5)
            {
                ItemFoods[] ingredients = slot_item.Ingredients;
                ingredients[slot_index] = selectedItem;
                slot_item.Ingredients = ingredients;
                EditorUtility.SetDirty(slot_item);
            }
            Repaint();
        }
    }
    private void OnDisable()
    {
        FoodEventManager.FoodPickerButtonClicked -= HandleFoodPickerButtonClicked;
    }
    private void UpdateInWork()
    {
        inWorkFoods.Clear();

        foreach (ItemFoods IF in allFoods)
        {
            if ((
                !showType &&
                IF.inWork == showInWork &&
                IF.isCompund == showIntermedias &&
                IF.isCompound == showRecipe &&
                IF.isItem == showItems &&
                IF.isEdible == showEdible &&
                IF.isPickUp == showPickUp &&
                IF.isMystery == showMystery &&
                IF.isNationalFood == showNational
            ))
            {
                inWorkFoods.Add(IF);
            }
            if (showType && IF.Type == showTypeType)
            {
                inWorkFoods.Add(IF);
            }
        }

        inWorkCount = inWorkFoods.Count;
    }


    private Color GetColorFromEnum(ItemFoods.myColor color, bool enabled)
    {
        if (!enabled)
        {
            switch (color) // white, red, blue, pink, green, black, brown, yellow, orange, purple
            {
                case ItemFoods.myColor.white:
                    return Color.white;
                case ItemFoods.myColor.red:
                    return Color.red;
                case ItemFoods.myColor.blue:
                    return Color.blue;
                case ItemFoods.myColor.pink:
                    return customPink;
                case ItemFoods.myColor.green:
                    return Color.green;
                case ItemFoods.myColor.black:
                    return Color.black;
                case ItemFoods.myColor.brown:
                    return customBrown;
                case ItemFoods.myColor.yellow:
                    return Color.yellow;
                case ItemFoods.myColor.orange:
                    return customOrange;
                case ItemFoods.myColor.purple:
                    return customPurple;
                default:
                    return Color.magenta;
            }
        }
        else
        {
            return Color.gray;
        }
    }
    private int GetCategoryTotal(Dictionary<string, int> subcategories)
    {
        int total = 0;
        foreach (var kvp in subcategories)
        {
            total += kvp.Value;
        }
        return total;
    }



    [MenuItem("Tools/Items/Food")]
    public static void ShowWindow()
    {
        FoodItemGenerator window = GetWindow<FoodItemGenerator>(false, "Food Item Generator");
        window.PopulateSkillsArray();
        window.UpdateInWork();

        Instance = window;
    }

    void OnGUI()
    {
        ShowNav();
        ShowFilters();

        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
        EditorGUILayout.BeginHorizontal();
        int startItemIndex = currentSliceIndex;
        int endItemIndex = Mathf.Min(currentSliceIndex + itemsPerSreen, inWorkFoods.Count);
        for (int i = startItemIndex; i < endItemIndex; i++)
        {
            GUILayout.Box("", GUILayout.Width(10), GUILayout.Height(800));
            EditorGUILayout.BeginVertical();
            ItemFoods item = inWorkFoods[i];
            ShowHeader(item);
            ShowCommon(item);
            ShowColors(item);
            ShowItemVal(item);
            ShowNutricion(item);
            ShowNeccesary(item);
            ShowOptions(item);
            ShowIngridients1(item);
            ShowIngridients2(item);
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndHorizontal();
    }

    private void ShowFilters()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space();
        // showInWork, showIntermediates, showRecipe, showItems, showEdible, showPickUp, showMystery, showType, showTypeType        
        showInWork = GUILayout.Toggle(showInWork, "In Work", GUILayout.Width(110));
        showIntermedias = GUILayout.Toggle(showIntermedias, "Intermediates", GUILayout.Width(110));
        showRecipe = GUILayout.Toggle(showRecipe, "has Recipe", GUILayout.Width(110));
        showItems = GUILayout.Toggle(showItems, "is Item", GUILayout.Width(110));
        showEdible = GUILayout.Toggle(showEdible, "is Edible", GUILayout.Width(110));
        showPickUp = GUILayout.Toggle(showPickUp, "is PickUp", GUILayout.Width(110));
        showMystery = GUILayout.Toggle(showMystery, "is Mystery", GUILayout.Width(110));
        showNational = GUILayout.Toggle(showNational, "is National", GUILayout.Width(110));
        showType = GUILayout.Toggle(showType, "Type", GUILayout.Width(110));

        if (showType)
        {
            showTypeType = (ItemFoods.Category)EditorGUILayout.EnumPopup("Type", showTypeType, GUILayout.Width(350));
        }

        EditorGUILayout.Space(20);
        EditorGUILayout.EndHorizontal();
    }


    private void ShowNav()
    {
        GUILayout.Label("Food Item Generator", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        GUILayout.Label("Total: " + totalItems);
        GUILayout.Label("In Work: " + inWorkCount);
        GUILayout.Label("Current Index: " + currentSliceIndex);

        // Show Current Focus Label
        GUILayout.Label("Current Focus: " + (slot_item != null ? "Slot " + slot_item.name + " " + slot_index.ToString() : "None"));

        if (GUILayout.Button("|<", GUILayout.Width(60)))
        {
            currentSliceIndex = 0;
        }
        if (GUILayout.Button("<<", GUILayout.Width(60)))
        {
            currentSliceIndex -= 25;
            if (currentSliceIndex < 0)
            {
                currentSliceIndex = inWorkCount - itemsPerSreen;
            }
        }

        if (GUILayout.Button("<", GUILayout.Width(60)))
        {
            currentSliceIndex -= itemsPerSreen;
            if (currentSliceIndex < 0)
            {
                currentSliceIndex = inWorkCount - itemsPerSreen;
            }
        }

        if (GUILayout.Button("Update", GUILayout.Width(120)))
        {
            UpdateInWork();
        }

        if (GUILayout.Button("Open Food Picker", GUILayout.Width(120)))
        {
            if (FoodPicker.Instance == null)
            {
                FoodPicker.Instance = CreateInstance<FoodPicker>();
                Debug.Log("new instance of Food Picker created");
            }
            FoodPicker.Instance.Show();
        }

        if (GUILayout.Button(">", GUILayout.Width(60)))
        {
            currentSliceIndex += itemsPerSreen;
            if (currentSliceIndex > inWorkCount - itemsPerSreen)
            {
                currentSliceIndex = 0;
            }
        }
        if (GUILayout.Button(">>", GUILayout.Width(60)))
        {
            currentSliceIndex += 25;
            if (currentSliceIndex > inWorkCount - itemsPerSreen)
            {
                currentSliceIndex = 0;
            }
        }
        if (GUILayout.Button(">|", GUILayout.Width(60)))
        {
            currentSliceIndex = inWorkCount - itemsPerSreen;
        }

        EditorGUILayout.EndHorizontal();
    }

    private void ShowHeader(ItemFoods item)
    {
        EditorGUILayout.LabelField(item.name);
        EditorGUILayout.BeginHorizontal();
        Texture2D previewTexture = SpriteToTexture(item.img);
        if (previewTexture != null)
        {
            GUILayout.Label(previewTexture, GUILayout.Width(64), GUILayout.Height(64));
        }
        item.img = (Sprite)EditorGUILayout.ObjectField("Image", item.img, typeof(Sprite), false);
        EditorGUILayout.EndHorizontal();
    }

    private void ShowCommon(ItemFoods item)
    {
        item.inWork = EditorGUILayout.Toggle("in Work?:", item.inWork);
        item.isItem = EditorGUILayout.Toggle("is Item?:", item.isItem);
        item.isEdible = EditorGUILayout.Toggle("is edible?:", item.isEdible);
        item.isCompound = EditorGUILayout.Toggle("Recipe ?:", item.isCompound);
        item.isCompund = EditorGUILayout.Toggle("Intermediate ?:", item.isCompund);
        item.isNationalFood = EditorGUILayout.Toggle("is national?:", item.isNationalFood);
        item.isPickUp = EditorGUILayout.Toggle("is Pick Up?:", item.isPickUp);
        item.isMystery = EditorGUILayout.Toggle("is Mystery?:", item.isMystery);
        item.Type = (ItemFoods.Category)EditorGUILayout.EnumPopup("Type", item.Type);
        EditorGUILayout.Space();
        item.price = EditorGUILayout.IntField("Price:", item.price);
        EditorGUILayout.Space();
        item.region1 = (Location)EditorGUILayout.ObjectField("Region 1:", item.region1, typeof(Location), false);
        item.region2 = (Location)EditorGUILayout.ObjectField("Region 2:", item.region2, typeof(Location), false);
        item.region3 = (Location)EditorGUILayout.ObjectField("Region 3:", item.region3, typeof(Location), false);
        EditorGUILayout.Space();
        EditorUtility.SetDirty(item);
    }

    private void ShowColors(ItemFoods item)
    {
        int buttonSize = 24;
        EditorGUILayout.BeginHorizontal();
        Color buttonColor = GetColorFromEnum(ItemFoods.myColor.white, item.checkColor(ItemFoods.myColor.white));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.white);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.red, item.checkColor(ItemFoods.myColor.red));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.red);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.green, item.checkColor(ItemFoods.myColor.green));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.green);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.black, item.checkColor(ItemFoods.myColor.black));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.black);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.brown, item.checkColor(ItemFoods.myColor.brown));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.brown);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.blue, item.checkColor(ItemFoods.myColor.blue));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.blue);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.yellow, item.checkColor(ItemFoods.myColor.yellow));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.yellow);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.pink, item.checkColor(ItemFoods.myColor.pink));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.pink);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.purple, item.checkColor(ItemFoods.myColor.purple));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.purple);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);
        buttonColor = GetColorFromEnum(ItemFoods.myColor.orange, item.checkColor(ItemFoods.myColor.orange));
        if (GUILayout.Button("", GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            item.ToggleColor(ItemFoods.myColor.orange);
            EditorUtility.SetDirty(item);
        }
        EditorGUI.DrawRect(GUILayoutUtility.GetLastRect(), buttonColor);

        EditorGUILayout.EndHorizontal();
    }

    private void ShowItemVal(ItemFoods item)
    {
        if (item.isItem)
        {
            EditorGUILayout.Space();
            item.storability = EditorGUILayout.IntField("Storabilty in days:", item.storability);
            item.weight = EditorGUILayout.IntField("Weight per unit in [g]:", item.weight);
            item.unitsPerPack = EditorGUILayout.IntField("Units per Pack:", item.unitsPerPack);
            item.volume = EditorGUILayout.IntField("Volume per unit:", item.volume);
        }

    }

    private void ShowNutricion(ItemFoods item)
    {
        if (item.isEdible)
        {
            EditorGUILayout.Space();
            item.water = EditorGUILayout.IntField("water in percent:", item.water);
            item.carbs = EditorGUILayout.IntField("carbs in percent:", item.carbs);
            item.protein = EditorGUILayout.IntField("protein percent:", item.protein);
            item.fat = EditorGUILayout.IntField("fat in percent  :", item.fat);
        }
    }

    private void ShowNeccesary(ItemFoods item)
    {
        if (item.isCompound)
        {
            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            allOptions = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/CookingOptions.png");
            Texture2D previewNeccesary = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
            if (item.Neccesary is UnityEngine.Object)
            {
                previewNeccesary = SpriteToTexture(item.Neccesary.img);
            }

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);

            if (slot_item == item && slot_index == 7)
            {
                buttonStyle.normal.background = MakeTex(64, 64, Color.green);
            }

            if (GUILayout.Button(previewNeccesary, buttonStyle, GUILayout.Width(64), GUILayout.Height(64)))
            {
                slot_item = item;
                slot_index = 7;
                Repaint();
            }
            if (item.Neccesary is UnityEngine.Object)
            {
                EditorGUILayout.LabelField(item.Neccesary.name);
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void ShowOptions(ItemFoods item)
    {
        if (item.isCompound)
        {
            int iconSize = 64;
            GUIStyle buttonActive = new GUIStyle(GUI.skin.button);
            buttonActive.normal.background = MakeTex(iconSize, iconSize, Color.blue);
            GUIStyle buttonInactive = new GUIStyle(GUI.skin.button);
            buttonInactive.normal.background = MakeTex(iconSize, iconSize, Color.red);
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.normal.background = MakeTex(iconSize, iconSize, Color.cyan);
            EditorGUILayout.Space();

            if (allOptions != null)
            {
                EditorGUILayout.BeginHorizontal();

                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.freeze))
                {
                    buttonStyle = buttonActive;
                }

                Rect sliceRect = new Rect(0 * (iconSize + 10) + 5, 3 * (iconSize + 10) + 5, iconSize, iconSize);
                Sprite slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.freeze);
                    EditorUtility.SetDirty(item);
                }

                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.mix)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(1 * (iconSize + 10) + 5, 3 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.mix);
                    EditorUtility.SetDirty(item);
                }

                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.grill)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(2 * (iconSize + 10) + 5, 3 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.grill);
                    EditorUtility.SetDirty(item);
                }

                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.bake)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(3 * (iconSize + 10) + 5, 3 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.bake);
                    EditorUtility.SetDirty(item);
                }

                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.stir)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(0 * (iconSize + 10) + 5, 2 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.stir);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.smoke)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(1 * (iconSize + 10) + 5, 2 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.smoke);
                    EditorUtility.SetDirty(item);
                }
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal();
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.grind)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(2 * (iconSize + 10) + 5, 2 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.grind);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.boil)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(0 * (iconSize + 10) + 5, 1 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.boil);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.fry)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(1 * (iconSize + 10) + 5, 1 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.fry);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.pan)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(2 * (iconSize + 10) + 5, 1 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.pan);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.dress)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(3 * (iconSize + 10) + 5, 1 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.dress);
                    EditorUtility.SetDirty(item);
                }
                buttonStyle = buttonInactive;
                if (item.checKOptions(ItemFoods.CookingOption.cut)) { buttonStyle = buttonActive; }
                sliceRect = new Rect(0 * (iconSize + 10) + 5, 0 * (iconSize + 10) + 5, iconSize, iconSize);
                slicedSprite = Sprite.Create(allOptions.texture, sliceRect, new Vector2(0.5f, 0.5f));
                if (GUILayout.Button(new GUIContent(SpriteToTexture(slicedSprite)), buttonStyle, GUILayout.Width(40), GUILayout.Height(40)))
                {
                    item.ToggleOptions(ItemFoods.CookingOption.cut);
                    EditorUtility.SetDirty(item);
                }
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("Sliced sprite not found!");
            }
        }
    }
    private void ShowIngridients1(ItemFoods item)
    {
        if (item.isCompound)
        {
            if (item.Ingredients.Length < 1)
            {
                item.Ingredients = new ItemFoods[6];
            }
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient1 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[0] is UnityEngine.Object)
                {
                    previewIngridient1 = SpriteToTexture(item.Ingredients[0].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 0)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient1, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 0;
                    Repaint();
                }
                item.Ingredients[0] = EditorGUILayout.ObjectField(item.Ingredients[0], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient2 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[1] is UnityEngine.Object)
                {
                    previewIngridient2 = SpriteToTexture(item.Ingredients[1].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 1)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient2, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 1;
                    Repaint();
                }
                item.Ingredients[1] = EditorGUILayout.ObjectField(item.Ingredients[1], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient3 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[2] is UnityEngine.Object)
                {
                    previewIngridient3 = SpriteToTexture(item.Ingredients[2].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 2)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient3, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 2;
                    Repaint();
                }
                item.Ingredients[2] = EditorGUILayout.ObjectField(item.Ingredients[2], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private void ShowIngridients2(ItemFoods item)
    {
        if (item.isCompound)
        {
            if (item.Ingredients.Length < 1)
            {
                item.Ingredients = new ItemFoods[6];
            }
            EditorGUILayout.Space();

            EditorGUILayout.BeginHorizontal();

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient1 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[3] is UnityEngine.Object)
                {
                    previewIngridient1 = SpriteToTexture(item.Ingredients[3].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 3)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient1, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 3;
                    Repaint();
                }
                item.Ingredients[3] = EditorGUILayout.ObjectField(item.Ingredients[3], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient2 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[4] is UnityEngine.Object)
                {
                    previewIngridient2 = SpriteToTexture(item.Ingredients[4].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 4)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient2, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 4;
                    Repaint();
                }
                item.Ingredients[4] = EditorGUILayout.ObjectField(item.Ingredients[4], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }

            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(85)))
            {
                EditorGUILayout.BeginVertical();
                Texture2D previewIngridient3 = SpriteToTexture(AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/X_marc.png"));
                if (item.Ingredients[5] is UnityEngine.Object)
                {
                    previewIngridient3 = SpriteToTexture(item.Ingredients[5].img);
                }

                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
                if (slot_item == item && slot_index == 5)
                {
                    buttonStyle.normal.background = MakeTex(64, 64, Color.green);
                }

                if (GUILayout.Button(previewIngridient3, buttonStyle, GUILayout.Width(80), GUILayout.Height(64)))
                {
                    slot_item = item;
                    slot_index = 5;
                    Repaint();
                }
                item.Ingredients[5] = EditorGUILayout.ObjectField(item.Ingredients[5], typeof(ItemFoods), false, GUILayout.Width(80)) as ItemFoods;
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    public Texture2D SpriteToTexture(Sprite sprite)
    {
        if (sprite == null)
        {
            return null;
        }

        if (!sprite.texture.isReadable)
        {
            Debug.LogError("SPRITE TO TEXTURE Texture is not readable." + sprite.name);
            return null;
        }

        Texture2D texture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
        try
        {
            texture.SetPixels(sprite.texture.GetPixels((int)sprite.rect.x, (int)sprite.rect.y, (int)sprite.rect.width, (int)sprite.rect.height));
            texture.Apply();
        }
        catch (System.Exception e)
        {
            Debug.LogError(" +++ Error +++ converting Sprite to Texture2D: " + e.Message);
            return null;
        }

        return texture;
    }
    private Texture2D MakeTex(int width, int height, Color color)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
        {
            pix[i] = color;
        }
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}

public class FoodPicker : EditorWindow
{
    Dictionary<string, Dictionary<string, List<ItemFoods>>> organizedItems = new Dictionary<string, Dictionary<string, List<ItemFoods>>>();
    public delegate void ItemSelectedDelegate(ItemFoods selectedItem);
    public static event ItemSelectedDelegate OnItemSelected;
    public List<ItemFoods> foodItems;
    private FoodItemGenerator foodGeneratorInstance;
    public static FoodPicker Instance;
    private Vector2 scrollPosition;
    private float buttonSize = 56f;
    private float spacing = 10f;
    private bool shouldRepaint = true;

    private string selectedGroup = "Fish";

    private void OnEnable()
    {
        Debug.Log("FoodPicker onEnable");

        EditorApplication.update -= RepaintIfNecessary;

        if (foodGeneratorInstance == null)
        {
            foodGeneratorInstance = FoodItemGenerator.Instance;
            if (foodGeneratorInstance == null)
            {
                Debug.LogError("FoodGeneratorInstance is null or not found.");
                return;
            }

        }

        foodItems = foodGeneratorInstance.allFoods.ToList();
        SortAndDisplayItems();
    }

    private void RepaintIfNecessary()
    {
        if (shouldRepaint)
        {
            Repaint();
            shouldRepaint = false;
        }
    }
    private void showNavBar()
    {
        EditorGUILayout.BeginHorizontal();
        foreach (var group in organizedItems.Keys)
        {
            if (GUILayout.Button(group, GUILayout.Width(72 + spacing)))
            {
                selectedGroup = group;
            }
        }
        EditorGUILayout.EndHorizontal();
    }
    private void OnGUI()
    {
        if (GUI.changed)
        {
            Repaint();
        }
        if (GUILayout.Button("Force Repaint"))
        {
            shouldRepaint = true;
        }
        showNavBar();
        showItems();
    }

    private void showItems()
    {
        if (organizedItems.ContainsKey(selectedGroup))
        {
            foreach (var subCategory in organizedItems[selectedGroup].Keys)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(subCategory);
                EditorGUILayout.EndHorizontal();

                int buttonsInCurrentRow = 0;

                EditorGUILayout.BeginHorizontal();
                foreach (var item in organizedItems[selectedGroup][subCategory])
                {
                    DisplayItemButton(item);
                    buttonsInCurrentRow++;

                    if (buttonsInCurrentRow >= 27)
                    {
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                        buttonsInCurrentRow = 0;
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
        }
    }


    private void DisplayItemButton(ItemFoods item)
    {
        Texture2D previewTexture = foodGeneratorInstance.SpriteToTexture(item.img);
        if (previewTexture == null)
        {
            EditorGUILayout.HelpBox("Error: Sprite is null for item " + item.name, MessageType.Error);
            return;
        }

        if (GUILayout.Button(previewTexture, GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
        {
            FoodEventManager.TriggerFoodPickerButtonClicked(item);
            UnityEditor.EditorWindow.FocusWindowIfItsOpen(typeof(FoodItemGenerator));
        }
    }
    private void SortAndDisplayItems()
    {
        foreach (var item in foodItems)
        {
            string generalCategory = item.GetSubCategory();
            string subCategory = item.Type.ToString();

            if (!organizedItems.ContainsKey(generalCategory))
            {
                organizedItems[generalCategory] = new Dictionary<string, List<ItemFoods>>(StringComparer.OrdinalIgnoreCase);
            }

            if (!organizedItems[generalCategory].ContainsKey(subCategory))
            {
                organizedItems[generalCategory][subCategory] = new List<ItemFoods>();
            }

            organizedItems[generalCategory][subCategory].Add(item);
        }
    }
}
public static class FoodEventManager
{
    public static event Action<ItemFoods> FoodPickerButtonClicked;

    public static void TriggerFoodPickerButtonClicked(ItemFoods item)
    {
        Debug.Log("Triggering FoodPickerButtonClicked event");
        FoodPickerButtonClicked?.Invoke(item);
    }
}