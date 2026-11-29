using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class HazardGenerator : EditorWindow
{
    private string newHazardName = "NewHazard";

    private HazardData selectedHazard;
    private HazardData[] allHazards;
    private List<HazardData> inWorkHazards = new List<HazardData>();

    private Vector2 scrollPos;

    private bool showFilters = true;
    private bool showEntityFilters = true;
    private bool showCategoryFilters = true;
    private bool showLocationFilters = true;
    private bool showDetails = true;

    private bool showInWork = false;
    private bool showAnimal = true;
    private bool showMonster = true;
    private bool showObject = true;

    private bool showBlocker = true;
    private bool showAreaSlow = true;
    private bool showDropper = true;
    private bool showDarter = true;
    private bool showPatroller = true;
    private bool showChaser = true;
    private bool showMover = true;
    private bool showPickup = true;
    private bool showJumper = true;
    private bool showSmoker = true;

    private Continent filterContinent = Continent.World;
    private Region filterRegion = Region.All;
    private string filterCountry = "";

    private int selectedContinentIndex = 0;
    private int selectedRegionIndex = 0;
    private int selectedCountryIndex = 0;

    public enum Continent
    {
        World,          // means ALL continents
        Asia,
        Africa,
        NorthAmerica,
        SouthAmerica,
        Europe,
        Oceania,
        Sea
    }

    public enum Region
    {
        All,
        // Europe
        Caspian,
        CentralEurope,
        EastEurope,
        GreatBritton,
        Scandinavia,
        SouthEurope,
        WestEurope,
        // Africa
        CentralAfrica,
        EastAfrica,
        Madagascar,
        NorthAfrica,
        SouthAfrica,
        WestAfrica,
        // Asia
        Caucasus,
        EastAsia,
        IndianPensua,
        IndoChina,
        NearEast,
        // NorthAmerica
        Carebean,
        Greenland,
        MiddleAmerica,
        USA,
        // SouthAmerica
        Amazonia,
        Anden,
        Orrinoco,
        Patagonia,
        // Oceania
        Australia,
        Melanesia,
        TropicalIsland
    }

    public enum Country
    {
        // Europe
        Albania, Andorra, Austria, Belarus, Belgium, BosniaHezogovina, Bulgaria, Croatia, Cyprus, Czechia, Denmark, Estonia, Finland, France, Germany, Greece, Hungary, Iceland, Ireland, Italy, Kosovo, Latvia, Liechtenstein, Lithuania, Luxemburg, Macedonia, Malta, Moldova, Monaco, Montenegro, Netherlands, Norway, Poland, Portugal, Romania, Russia, SanMarino, Serbia, Slovakia, Slovenia, Spain, Sweden, Switzerland, UK, Ukraine, Vatican,
        // Africa
        Algeria, Angola, Benin, Botwana, BurkinaFaso, Burrundi, Cameroon, CapoVerde, CentralAfricanRep, Chad, Comores, Congo, Congo_DemRep, Djibouti, EcuatoralGuiena, Egypt, Eritrea, Ethiopia, Gabon, Gambia, Ghana, Guiena, GuienaBissau, IvoryCoast, Kenya, Lesotho, Liberia, Libya, Madagascar, Malawi, Maledives, Mali, Mauritania, Mauritius, Morocco, Mozambique, Namibia, Niger, Nigeria, Rwanda, SaoTommeAndPrincipe, Senegal, SierraLeone, Somalia, SouthAfrica, SouthSudan, Sudan, Swaziland, Sychelles, Tanzania, Togo, Tunesia, Uganda, Zambia, Zimbabve,
        // Asia
        Afghanistan, Armenia, Azerbaijan, Bahrain, Bangladesh, Bhutan, Brunei, Cambodia, China, Georgia, India, Indonesia, Iran, Iraq, Israel, Japan, Jordan, Kazakhstan, Kuwait, Kyrgyzstan, Laos, Lebanon, Malaysia, Maldives, Mongolia, Myanmar, Nepal, NorthKorea, Oman, Pakistan, Palestine, Philippines, Qatar, SaudiArabia, Singapore, SouthKorea, SriLanka, Syria, Taiwan, Tajikistan, Thailand, TimorLeste, Turkey, Turkmenistan, UAE, Uzbekistan, Vietnam, Yemen,
        // NorthAmerica
        Alska, AntiguaAndBarbuda, Bahamas, Barbados, Belize, Canada, CostaRica, Cuba, Dominica, DominicanRepublic, ElSalvador, Greenland, Grenada, Guatemala, Haiti, Honduras, Jamaica, Mexico, Nicaragua, Panama, SaintKittsAndNevis, SaintLucia, SaintVincentAndGrenadines, TrinidadAndTobago, USA,
        // SouthAmerica
        Argentina, Bolivia, Brazil, Chile, Colombia, Ecuador, Guyana, Paraguay, Peru, Suriname, Uruguay, Venezuela,
        // Oceania
        Australia, Fiji, Kiribati, MarshallIslands, Micronesia, Nauru, NewZealand, Palau, PapuaNewGuinea, Samoa, SolomonIslands, Tonga, Tuvalu, Vanuatu
    }

    private static readonly Dictionary<Continent, Region[]> continentRegions = new Dictionary<Continent, Region[]>()
{
    { Continent.Europe, new [] { Region.Caspian, Region.CentralEurope, Region.EastEurope, Region.GreatBritton, Region.Scandinavia, Region.SouthEurope, Region.WestEurope } },
    { Continent.Africa, new [] { Region.NorthAfrica, Region.CentralAfrica, Region.EastAfrica, Region.SouthAfrica, Region.WestAfrica, Region.Madagascar } },
    { Continent.Asia, new [] { Region.NearEast, Region.Caucasus, Region.IndoChina, Region.IndianPensua, Region.EastAsia } },
    { Continent.NorthAmerica, new [] { Region.Carebean, Region.Greenland, Region.MiddleAmerica, Region.USA } },
    { Continent.SouthAmerica, new [] { Region.Amazonia, Region.Anden, Region.Orrinoco, Region.Patagonia } },
    { Continent.Oceania, new [] { Region.Australia, Region.Melanesia, Region.TropicalIsland } },
    { Continent.World, new [] { Region.All } }
};

    private static readonly Dictionary<Region, Country[]> regionCountries = new Dictionary<Region, Country[]>()
{
    { Region.NearEast, new [] { Country.Yemen, Country.Oman, Country.SaudiArabia, Country.Iraq, Country.Iran, Country.Jordan, Country.Syria, Country.Lebanon, Country.Israel, Country.Palestine } },
    { Region.Scandinavia, new [] { Country.Denmark, Country.Sweden, Country.Finland, Country.Norway } },
    { Region.WestEurope, new [] { Country.Germany, Country.France, Country.Belgium, Country.Netherlands, Country.Luxemburg, Country.UK } },
    { Region.SouthEurope, new [] { Country.Italy, Country.Spain, Country.Portugal, Country.Greece, Country.Malta, Country.Cyprus } },
    { Region.EastEurope, new [] { Country.Poland, Country.Czechia, Country.Slovakia, Country.Hungary, Country.Romania, Country.Bulgaria, Country.Ukraine, Country.Belarus, Country.Moldova } },
    { Region.CentralEurope, new [] { Country.Austria, Country.Switzerland, Country.Slovenia, Country.Croatia, Country.Serbia, Country.BosniaHezogovina, Country.Montenegro, Country.Kosovo, Country.Macedonia, Country.Albania } },
    { Region.GreatBritton, new [] { Country.UK, Country.Ireland } },
    { Region.Caspian, new [] { Country.Russia, Country.Kazakhstan, Country.Azerbaijan, Country.Turkmenistan, Country.Uzbekistan } },
    // Add more as needed
};
    public static HazardGenerator Instance;

    [MenuItem("Tools/Enemy/Hazard Generator")]
    public static void ShowWindow()
    {
        Instance = GetWindow<HazardGenerator>("Hazard Generator");
        Instance.PopulateHazardsArray();
    }

    private void OnGUI()
    {
        if (Instance == null)
            Instance = this;

        PopulateHazardsArray();
        UpdateInWork();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Hazard Generator", EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        DrawCreateSection();
        EditorGUILayout.Space(10);

        DrawFiltersSection();
        EditorGUILayout.Space(10);

        DrawHazardGrid();
        EditorGUILayout.Space(10);

        DrawSelectedHazardSection();

        HandleSpritePickerSelection();
    }
    private void MarkDirtyAndSave()
    {
        if (selectedHazard != null)
        {
            EditorUtility.SetDirty(selectedHazard);
            // Optional: Auto-save after changes
            // AssetDatabase.SaveAssetIfDirty(selectedHazard);
        }
    }
    private void DrawCreateSection()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Create New Hazard", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        newHazardName = EditorGUILayout.TextField("Name", newHazardName);

        if (GUILayout.Button("Create", GUILayout.Width(100)))
            CreateNewHazard(newHazardName);

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private void DrawFiltersSection()
    {
        showFilters = EditorGUILayout.Foldout(showFilters, "Filters", true);
        if (!showFilters) return;

        EditorGUILayout.BeginVertical("box");

        // In Work
        showInWork = EditorGUILayout.ToggleLeft("In Work Only", showInWork);
        EditorGUILayout.Space(5);

        // Entity Types
        showEntityFilters = EditorGUILayout.Foldout(showEntityFilters, "Entity Types", true);
        if (showEntityFilters)
        {
            EditorGUILayout.BeginHorizontal();
            showAnimal = GUILayout.Toggle(showAnimal, "Animal", "Button");
            showMonster = GUILayout.Toggle(showMonster, "Monster", "Button");
            showObject = GUILayout.Toggle(showObject, "Object", "Button");
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(5);

        // Categories
        showCategoryFilters = EditorGUILayout.Foldout(showCategoryFilters, "Categories", true);
        if (showCategoryFilters)
        {
            EditorGUILayout.BeginHorizontal();
            showBlocker = GUILayout.Toggle(showBlocker, "Blocker", "Button");
            showAreaSlow = GUILayout.Toggle(showAreaSlow, "Area Slow", "Button");
            showDropper = GUILayout.Toggle(showDropper, "Dropper", "Button");
            showDarter = GUILayout.Toggle(showDarter, "Darter", "Button");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            showPatroller = GUILayout.Toggle(showPatroller, "Patroller", "Button");
            showChaser = GUILayout.Toggle(showChaser, "Chaser", "Button");
            showMover = GUILayout.Toggle(showMover, "Mover", "Button");
            showPickup = GUILayout.Toggle(showPickup, "Pickup", "Button");
            showJumper = GUILayout.Toggle(showJumper, "Jumper", "Button");
            showSmoker = GUILayout.Toggle(showSmoker, "Smoker", "Button");
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(5);

        // Locations
        showLocationFilters = EditorGUILayout.Foldout(showLocationFilters, "Locations", true);
        if (showLocationFilters)
        {
            filterContinent = (Continent)EditorGUILayout.EnumPopup("Continent", filterContinent);
            filterRegion = (Region)EditorGUILayout.EnumPopup("Region", filterRegion);
            filterCountry = EditorGUILayout.TextField("Country", filterCountry);
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawHazardGrid()
    {
        EditorGUILayout.LabelField("Hazards", EditorStyles.boldLabel);

        Vector2 scrollPosHorizontal = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(120), GUILayout.Width(position.width - 20));

        EditorGUILayout.BeginHorizontal();

        int buttonSize = 90;
        foreach (HazardData hazard in inWorkHazards)
        {
            GUIStyle style = new GUIStyle(GUI.skin.button);
            if (hazard == selectedHazard)
                style.normal.textColor = Color.green;

            if (GUILayout.Button(hazard.name, style, GUILayout.Width(buttonSize), GUILayout.Height(buttonSize)))
            {
                selectedHazard = hazard;
                Selection.activeObject = hazard;
            }
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndScrollView();
    }

    private void DrawSelectedHazardSection()
    {
        if (selectedHazard == null) return;

        showDetails = EditorGUILayout.Foldout(showDetails, "Selected Hazard", true);
        if (!showDetails) return;

        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.LabelField(selectedHazard.name, EditorStyles.boldLabel);
        EditorGUILayout.Space(5);

        // In Work toggle
        EditorGUI.BeginChangeCheck();
        selectedHazard.inWork = EditorGUILayout.Toggle("In Work", selectedHazard.inWork);
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();

        EditorGUILayout.Space(5);

        // --- SINGLE ROW for Entity Type, Category, Impacts ---
        EditorGUILayout.BeginHorizontal();

        // Entity Type (1/3 width)
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField("Entity Type", EditorStyles.miniLabel);
        EditorGUI.BeginChangeCheck();
        selectedHazard.entityType = (HazardEntityType)EditorGUILayout.EnumPopup(selectedHazard.entityType, GUILayout.MinWidth(100));
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();
        EditorGUILayout.EndVertical();

        // Category (1/3 width)
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField("Category", EditorStyles.miniLabel);
        EditorGUI.BeginChangeCheck();
        selectedHazard.category = (HazardCategory)EditorGUILayout.EnumPopup(selectedHazard.category, GUILayout.MinWidth(100));
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();
        EditorGUILayout.EndVertical();

        // Impacts (1/3 width)
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField("Impacts", EditorStyles.miniLabel);
        EditorGUI.BeginChangeCheck();
        selectedHazard.impacts = (HazardImpact)EditorGUILayout.EnumFlagsField(selectedHazard.impacts, GUILayout.MinWidth(150));
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();
        // --- END SINGLE ROW ---

        EditorGUILayout.Space(10);

        DrawEnvironmentSection();
        EditorGUILayout.Space(10);
        DrawLocationSection();

        EditorGUI.BeginChangeCheck();
        selectedHazard.regionLocation = (Location)EditorGUILayout.ObjectField("Region Location", selectedHazard.regionLocation, typeof(Location), false);
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();

        EditorGUILayout.Space(10);

        EditorGUI.BeginChangeCheck();
        selectedHazard.prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", selectedHazard.prefab, typeof(GameObject), false);
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();

        // Sprite field with preview
        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginChangeCheck();
        selectedHazard.defaultSprite = (Sprite)EditorGUILayout.ObjectField("Sprite", selectedHazard.defaultSprite, typeof(Sprite), false);
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();

        if (GUILayout.Button("Select Sprite", GUILayout.Width(100)))
        {
            EditorGUIUtility.ShowObjectPicker<Sprite>(selectedHazard.defaultSprite, false, "", GetInstanceID());
        }
        EditorGUILayout.EndHorizontal();

        // Sprite preview
        if (selectedHazard.defaultSprite != null)
        {
            Texture2D preview = SpriteToTexture(selectedHazard.defaultSprite);
            if (preview != null)
            {
                GUILayout.Label(preview, GUILayout.Width(64), GUILayout.Height(64));
            }
        }

        EditorGUI.BeginChangeCheck();
        selectedHazard.triggerAreaMultiplier = EditorGUILayout.FloatField("Trigger Area Multiplier", selectedHazard.triggerAreaMultiplier);
        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave();

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Save Changes", GUILayout.Height(30)))
        {
            EditorUtility.SetDirty(selectedHazard);
            AssetDatabase.SaveAssets();
        }

        EditorGUILayout.EndVertical();
    }

    private void HandleSpritePickerSelection()
    {
        if (Event.current.commandName == "ObjectSelectorUpdated" &&
            EditorGUIUtility.GetObjectPickerControlID() == GetInstanceID())
        {
            selectedHazard.defaultSprite = (Sprite)EditorGUIUtility.GetObjectPickerObject();
            Repaint();
        }
    }

    private HazardData[] PopulateHazardsArray()
    {
        allHazards = Resources.LoadAll<HazardData>("Hazards");
        totalItems = allHazards.Length;
        return allHazards;
    }

    private void UpdateInWork()
    {
        inWorkHazards.Clear();

        foreach (HazardData h in allHazards)
        {
            bool matchesFilters = true;

            if (showInWork && !h.inWork)
                matchesFilters = false;

            if (showAnimal || showMonster || showObject)
            {
                if (h.entityType == HazardEntityType.Animal && !showAnimal) matchesFilters = false;
                if (h.entityType == HazardEntityType.Monster && !showMonster) matchesFilters = false;
                if (h.entityType == HazardEntityType.Object && !showObject) matchesFilters = false;
            }

            // Location filters
            if (filterContinent != Continent.World && h.continent != filterContinent.ToString()) matchesFilters = false;
            if (filterRegion != Region.All && h.region != filterRegion.ToString()) matchesFilters = false;
            if (!string.IsNullOrEmpty(filterCountry) && !h.country.Contains(filterCountry)) matchesFilters = false;

            if (matchesFilters)
            {
                bool categoryMatch = false;
                if (showBlocker && h.category == HazardCategory.Blocker) categoryMatch = true;
                if (showAreaSlow && h.category == HazardCategory.AreaSlow) categoryMatch = true;
                if (showDropper && h.category == HazardCategory.Dropper) categoryMatch = true;
                if (showDarter && h.category == HazardCategory.Darter) categoryMatch = true;
                if (showPatroller && h.category == HazardCategory.Patroller) categoryMatch = true;
                if (showChaser && h.category == HazardCategory.Chaser) categoryMatch = true;
                if (showMover && h.category == HazardCategory.Mover) categoryMatch = true;
                if (showPickup && h.category == HazardCategory.Pickup) categoryMatch = true;
                if (showJumper && h.category == HazardCategory.Jumper) categoryMatch = true;
                if (showSmoker && h.category == HazardCategory.Smoker) categoryMatch = true;

                if (categoryMatch)
                    inWorkHazards.Add(h);
            }
        }
    }

    private void CreateNewHazard(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Debug.LogError("Hazard name cannot be empty.");
            return;
        }

        string path = $"Assets/Resources/Hazards/{name}.asset";
        if (AssetDatabase.LoadAssetAtPath<HazardData>(path) != null)
        {
            Debug.LogError("Hazard with this name already exists!");
            return;
        }

        HazardData newHazard = CreateInstance<HazardData>();
        newHazard.name = name; // Set the name

        // Register undo for creation
        Undo.RegisterCreatedObjectUndo(newHazard, "Create Hazard");

        AssetDatabase.CreateAsset(newHazard, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        selectedHazard = newHazard;
        PopulateHazardsArray();
        Repaint();
    }

    private int totalItems = 0;

    public Texture2D SpriteToTexture(Sprite sprite)
    {
        if (sprite == null)
            return null;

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

    // -----------------------------
    // LOCATION SELECTION HIERARCHY
    // -----------------------------
    private void DrawLocationSection()
    {
        EditorGUILayout.LabelField("Location", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.BeginHorizontal();

        EditorGUI.BeginChangeCheck(); // Add change tracking for location

        // --- CONTINENT ---
        string[] continentNames = Enum.GetNames(typeof(Continent));
        selectedContinentIndex = Array.IndexOf(continentNames, selectedHazard.continent);
        if (selectedContinentIndex < 0) selectedContinentIndex = 0;
        selectedContinentIndex = EditorGUILayout.Popup("Continent", selectedContinentIndex, continentNames, GUILayout.Width(position.width / 3 - 10));
        selectedHazard.continent = continentNames[selectedContinentIndex];
        Continent selectedCont = (Continent)selectedContinentIndex;

        // --- REGION ---
        Region[] validRegions = continentRegions[selectedCont];
        string[] regionNames = new[] { "All" }.Concat(validRegions.Select(r => r.ToString())).ToArray();
        if (selectedHazard.region == "All")
            selectedRegionIndex = 0;
        else
        {
            int idx = Array.IndexOf(validRegions.Select(r => r.ToString()).ToArray(), selectedHazard.region);
            selectedRegionIndex = idx >= 0 ? idx + 1 : 0;
        }
        selectedRegionIndex = EditorGUILayout.Popup("Region", selectedRegionIndex, regionNames, GUILayout.Width(position.width / 3 - 10));
        if (selectedRegionIndex == 0)
            selectedHazard.region = "All";
        else
            selectedHazard.region = validRegions[selectedRegionIndex - 1].ToString();
        Region selectedReg = selectedRegionIndex == 0 ? Region.All : validRegions[selectedRegionIndex - 1];

        // --- COUNTRY ---
        if (regionCountries.TryGetValue(selectedReg, out Country[] validCountries))
        {
            string[] countryNames = new[] { "All" }.Concat(validCountries.Select(c => c.ToString())).ToArray();
            if (selectedHazard.country == "All")
                selectedCountryIndex = 0;
            else
            {
                int idx = Array.IndexOf(validCountries.Select(c => c.ToString()).ToArray(), selectedHazard.country);
                selectedCountryIndex = idx >= 0 ? idx + 1 : 0;
            }
            selectedCountryIndex = EditorGUILayout.Popup("Country", selectedCountryIndex, countryNames, GUILayout.Width(position.width / 3 - 10));
            if (selectedCountryIndex == 0)
                selectedHazard.country = "All";
            else
                selectedHazard.country = validCountries[selectedCountryIndex - 1].ToString();
        }
        else
        {
            selectedHazard.country = EditorGUILayout.TextField("Country", selectedHazard.country, GUILayout.Width(position.width / 3 - 10));
        }

        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave(); // Mark dirty if any location field changed

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    // -----------------------------
    // BIOMES / PLATFORMS / TIMES
    // -----------------------------
    private void DrawEnvironmentSection()
    {
        EditorGUILayout.LabelField("Environment", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.BeginHorizontal();

        EditorGUI.BeginChangeCheck(); // Add change tracking for environment

        // --- Biome (Dropdown) ---
        EditorGUILayout.LabelField("Biome", GUILayout.Width(50));
        selectedHazard.allowedBiome = (Biome)EditorGUILayout.EnumPopup(selectedHazard.allowedBiome);

        // --- Platform (Dropdown) ---
        EditorGUILayout.LabelField("Platform", GUILayout.Width(60));
        selectedHazard.allowedPlatform = (PlatformType)EditorGUILayout.EnumPopup(selectedHazard.allowedPlatform);

        // --- Time (Dropdown) ---
        EditorGUILayout.LabelField("Time", GUILayout.Width(40));
        selectedHazard.allowedTime = (TimeOfDay)EditorGUILayout.EnumPopup(selectedHazard.allowedTime);

        if (EditorGUI.EndChangeCheck()) MarkDirtyAndSave(); // Mark dirty if any environment field changed

        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }


}
