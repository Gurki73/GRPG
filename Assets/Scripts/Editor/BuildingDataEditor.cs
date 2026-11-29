// Assets/Scripts/Editor/BuildingDataEditor.cs
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;

public class BuildingDataEditor : EditorWindow
{
    private BuildingData[] allBuildings;
    private List<BuildingData> filteredBuildings = new List<BuildingData>();

    // Filter states
    private enum ActiveFilterType
    {
        None,
        Continent,
        BuildingType,
        Environment,
        Rarity,
        AccommodationTier,
        RestaurantTier,
        ShopType,
        ServiceType,
        Culture,
        Theme,
        Status
    }

    // Building status enum
    private enum BuildingStatus
    {
        InProgress,
        Done
    }

    private ActiveFilterType activeFilter = ActiveFilterType.None;

    // Selected single filter values
    private Location selectedContinent;
    private BuildingType selectedBuildingType;
    private EnvironmentTag selectedEnvironmentTag;
    private RarityTier selectedRarity;
    private AccommodationTier selectedAccommodationTier;
    private RestaurantTier selectedRestaurantTier;
    private ShopType selectedShopType;
    private ServiceTypes selectedServiceType;
    private Location selectedCulture;
    private Theme selectedTheme;
    private BuildingStatus selectedStatus = BuildingStatus.InProgress;

    // UI state
    private int currentSliceIndex = 0;
    private int itemsPerScreen = 3;
    private Vector2 scrollPosition;
    private string searchFilter = "";
    private bool showFilters = true;
    private bool showStatistics = true;

    // Available options for filters
    private Location[] allContinents;
    private string[] continentNames;
    private BuildingType[] allBuildingTypes;
    private EnvironmentTag[] allEnvironmentTags;
    private RarityTier[] allRarities;
    private AccommodationTier[] allAccommodationTiers;
    private RestaurantTier[] allRestaurantTiers;
    private ShopType[] allShopTypes;
    private ServiceTypes[] allServiceTypes;
    private string[] cultureNames;
    private string[] themeNames;

    // Statistics
    private int totalBuildings = 0;
    private int filteredCount = 0;
    private int doneCount = 0;
    private int inProgressCount = 0;

    // Detailed statistics
    private Dictionary<ShopType, int> shopTypeCounts = new Dictionary<ShopType, int>();
    private Dictionary<AccommodationTier, int> accommodationTierCounts = new Dictionary<AccommodationTier, int>();
    private Dictionary<RestaurantTier, int> restaurantTierCounts = new Dictionary<RestaurantTier, int>();
    private Dictionary<ServiceTypes, int> serviceTypeCounts = new Dictionary<ServiceTypes, int>();
    private Dictionary<BuildingType, int> buildingTypeCounts = new Dictionary<BuildingType, int>();
    private Dictionary<Theme, int> themeCounts = new Dictionary<Theme, int>();
    private Dictionary<EnvironmentTag, int> environmentTagCounts = new Dictionary<EnvironmentTag, int>();
    private Dictionary<RarityTier, int> rarityCounts = new Dictionary<RarityTier, int>();

    // Foldout states for each building
    private Dictionary<BuildingData, bool> buildingFoldouts = new Dictionary<BuildingData, bool>();

    // Status tracking dictionary
    private Dictionary<string, BuildingStatus> buildingStatuses = new Dictionary<string, BuildingStatus>();
    private const string STATUS_PREF_KEY = "BuildingEditor_Statuses_";

    [MenuItem("Tools/Building System/Building Editor")]
    public static void ShowWindow()
    {
        BuildingDataEditor window = GetWindow<BuildingDataEditor>(false, "Building Data Editor");
        window.LoadAllBuildings();
        window.LoadStatuses();
        window.UpdateFilter();
        window.CalculateStatistics();
        window.Show();
    }

    private void OnEnable()
    {
        LoadAllBuildings();
        LoadFilterOptions();
        LoadStatuses();
        UpdateFilter();
        CalculateStatistics();
    }

    private void LoadAllBuildings()
    {
        allBuildings = Resources.LoadAll<BuildingData>("Buildings");
        if (allBuildings == null || allBuildings.Length == 0)
        {
            // Try alternative path
            allBuildings = FindAssetsByType<BuildingData>();
        }
        totalBuildings = allBuildings?.Length ?? 0;

        // Initialize foldout dictionary
        buildingFoldouts.Clear();
        foreach (var building in allBuildings)
        {
            if (!buildingFoldouts.ContainsKey(building))
            {
                buildingFoldouts[building] = false;
            }
        }
    }

    private T[] FindAssetsByType<T>() where T : UnityEngine.Object
    {
        string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}");
        T[] assets = new T[guids.Length];
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            assets[i] = AssetDatabase.LoadAssetAtPath<T>(path);
        }
        return assets;
    }

    private void LoadFilterOptions()
    {
        allBuildingTypes = (BuildingType[])Enum.GetValues(typeof(BuildingType));
        allEnvironmentTags = (EnvironmentTag[])Enum.GetValues(typeof(EnvironmentTag));
        allRarities = (RarityTier[])Enum.GetValues(typeof(RarityTier));
        allAccommodationTiers = (AccommodationTier[])Enum.GetValues(typeof(AccommodationTier));
        allRestaurantTiers = (RestaurantTier[])Enum.GetValues(typeof(RestaurantTier));
        allShopTypes = (ShopType[])Enum.GetValues(typeof(ShopType));
        allServiceTypes = (ServiceTypes[])Enum.GetValues(typeof(ServiceTypes));

        // Load continents
        allContinents = new Location[]
        {
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/World.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/NorthAmerica.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/SouthAmerica.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Europe.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Africa.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Asia.asset"),
            AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Oceania.asset")
        };

        continentNames = new string[] { "World", "North America", "South America", "Europe", "Africa", "Asia", "Oceania" };
        cultureNames = continentNames;
        themeNames = Enum.GetNames(typeof(Theme));
    }

    private void LoadStatuses()
    {
        buildingStatuses.Clear();
        doneCount = 0;
        inProgressCount = 0;

        foreach (var building in allBuildings)
        {
            string assetPath = AssetDatabase.GetAssetPath(building);
            if (!string.IsNullOrEmpty(assetPath))
            {
                string key = STATUS_PREF_KEY + assetPath;
                string statusStr = EditorPrefs.GetString(key, BuildingStatus.InProgress.ToString());

                if (Enum.TryParse<BuildingStatus>(statusStr, out BuildingStatus status))
                {
                    buildingStatuses[assetPath] = status;
                    if (status == BuildingStatus.Done) doneCount++;
                    else inProgressCount++;
                }
                else
                {
                    buildingStatuses[assetPath] = BuildingStatus.InProgress;
                    inProgressCount++;
                }
            }
        }
    }

    private void SaveStatus(BuildingData building, BuildingStatus status)
    {
        string assetPath = AssetDatabase.GetAssetPath(building);
        if (!string.IsNullOrEmpty(assetPath))
        {
            buildingStatuses[assetPath] = status;
            string key = STATUS_PREF_KEY + assetPath;
            EditorPrefs.SetString(key, status.ToString());
            RecalculateStatusCounts();
            UpdateFilter();
            CalculateStatistics();
        }
    }

    private void RecalculateStatusCounts()
    {
        doneCount = 0;
        inProgressCount = 0;

        foreach (var status in buildingStatuses.Values)
        {
            if (status == BuildingStatus.Done) doneCount++;
            else inProgressCount++;
        }
    }

    private BuildingStatus GetBuildingStatus(BuildingData building)
    {
        string assetPath = AssetDatabase.GetAssetPath(building);
        if (!string.IsNullOrEmpty(assetPath) && buildingStatuses.ContainsKey(assetPath))
        {
            return buildingStatuses[assetPath];
        }
        return BuildingStatus.InProgress;
    }

    private void CalculateStatistics()
    {
        // Clear all dictionaries
        shopTypeCounts.Clear();
        accommodationTierCounts.Clear();
        restaurantTierCounts.Clear();
        serviceTypeCounts.Clear();
        buildingTypeCounts.Clear();
        themeCounts.Clear();
        environmentTagCounts.Clear();
        rarityCounts.Clear();

        // Initialize dictionaries with all enum values
        foreach (ShopType type in Enum.GetValues(typeof(ShopType)))
            shopTypeCounts[type] = 0;

        foreach (AccommodationTier tier in Enum.GetValues(typeof(AccommodationTier)))
            accommodationTierCounts[tier] = 0;

        foreach (RestaurantTier tier in Enum.GetValues(typeof(RestaurantTier)))
            restaurantTierCounts[tier] = 0;

        foreach (ServiceTypes type in Enum.GetValues(typeof(ServiceTypes)))
            serviceTypeCounts[type] = 0;

        foreach (BuildingType type in Enum.GetValues(typeof(BuildingType)))
            buildingTypeCounts[type] = 0;

        foreach (Theme theme in Enum.GetValues(typeof(Theme)))
            themeCounts[theme] = 0;

        foreach (EnvironmentTag tag in Enum.GetValues(typeof(EnvironmentTag)))
            environmentTagCounts[tag] = 0;

        foreach (RarityTier rarity in Enum.GetValues(typeof(RarityTier)))
            rarityCounts[rarity] = 0;

        // Count all buildings
        foreach (var building in allBuildings)
        {
            // Building types
            buildingTypeCounts[building.buildingType]++;

            // Type-specific counts
            switch (building.buildingType)
            {
                case BuildingType.Shop:
                    if (shopTypeCounts.ContainsKey(building.shopType))
                        shopTypeCounts[building.shopType]++;
                    break;
                case BuildingType.Accommodation:
                    if (accommodationTierCounts.ContainsKey(building.accommodationTier))
                        accommodationTierCounts[building.accommodationTier]++;
                    break;
                case BuildingType.Restaurant:
                    if (restaurantTierCounts.ContainsKey(building.restaurantTier))
                        restaurantTierCounts[building.restaurantTier]++;
                    break;
                case BuildingType.Service:
                    if (serviceTypeCounts.ContainsKey(building.serviceType))
                        serviceTypeCounts[building.serviceType]++;
                    break;
            }

            // Rarity
            if (rarityCounts.ContainsKey(building.uniqueness))
                rarityCounts[building.uniqueness]++;

            // Themes
            foreach (var theme in building.themes)
            {
                if (themeCounts.ContainsKey(theme))
                    themeCounts[theme]++;
            }

            // Environment tags
            foreach (var tag in building.environmentTags)
            {
                if (environmentTagCounts.ContainsKey(tag))
                    environmentTagCounts[tag]++;
            }
        }
    }

    private void UpdateFilter()
    {
        filteredBuildings.Clear();

        foreach (BuildingData building in allBuildings)
        {
            if (MatchesFilters(building))
            {
                filteredBuildings.Add(building);
            }
        }

        filteredCount = filteredBuildings.Count;

        // Reset slice index if out of bounds
        if (currentSliceIndex >= filteredCount)
        {
            currentSliceIndex = Mathf.Max(0, filteredCount - itemsPerScreen);
        }
    }

    private bool MatchesFilters(BuildingData building)
    {
        // Search filter
        if (!string.IsNullOrEmpty(searchFilter))
        {
            if (!building.buildingName.ToLower().Contains(searchFilter.ToLower()))
            {
                return false;
            }
        }

        // Apply the active filter
        switch (activeFilter)
        {
            case ActiveFilterType.Continent:
                if (selectedContinent != null)
                {
                    bool hasContinent = building.cultures.Contains(selectedContinent);
                    if (!hasContinent) return false;
                }
                break;

            case ActiveFilterType.BuildingType:
                if (selectedBuildingType != building.buildingType) return false;
                break;

            case ActiveFilterType.Environment:
                if (!building.environmentTags.Contains(selectedEnvironmentTag)) return false;
                break;

            case ActiveFilterType.Rarity:
                if (selectedRarity != building.uniqueness) return false;
                break;

            case ActiveFilterType.AccommodationTier:
                if (building.buildingType != BuildingType.Accommodation) return false;
                if (selectedAccommodationTier != building.accommodationTier) return false;
                break;

            case ActiveFilterType.RestaurantTier:
                if (building.buildingType != BuildingType.Restaurant) return false;
                if (selectedRestaurantTier != building.restaurantTier) return false;
                break;

            case ActiveFilterType.ShopType:
                if (building.buildingType != BuildingType.Shop) return false;
                if (selectedShopType != building.shopType) return false;
                break;

            case ActiveFilterType.ServiceType:
                if (building.buildingType != BuildingType.Service) return false;
                if (selectedServiceType != building.serviceType) return false;
                break;

            case ActiveFilterType.Culture:
                if (selectedCulture != null)
                {
                    bool hasCulture = building.cultures.Contains(selectedCulture);
                    if (!hasCulture) return false;
                }
                break;

            case ActiveFilterType.Theme:
                if (!building.themes.Contains(selectedTheme)) return false;
                break;

            case ActiveFilterType.Status:
                BuildingStatus currentStatus = GetBuildingStatus(building);
                if (selectedStatus != currentStatus) return false;
                break;

            case ActiveFilterType.None:
                // No filter active
                break;
        }

        return true;
    }

    private void OnGUI()
    {
        DrawToolbar();
        DrawStatistics();
        DrawFilters();
        DrawBuildingGrid();
    }

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

        // Stats with status counts
        GUILayout.Label($"Total: {totalBuildings} | Filtered: {filteredCount} | ✅ Done: {doneCount} | 🔨 In Progress: {inProgressCount}", EditorStyles.miniLabel);

        GUILayout.FlexibleSpace();

        // Search
        GUILayout.Label("Search:", EditorStyles.miniLabel);
        string newSearch = GUILayout.TextField(searchFilter, GUILayout.Width(200));
        if (newSearch != searchFilter)
        {
            searchFilter = newSearch;
            UpdateFilter();
        }

        // Toggle filters
        showFilters = GUILayout.Toggle(showFilters, "Show Filters", EditorStyles.toolbarButton);
        showStatistics = GUILayout.Toggle(showStatistics, "Show Stats", EditorStyles.toolbarButton);

        // Refresh button
        if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
        {
            LoadAllBuildings();
            LoadStatuses();
            UpdateFilter();
            CalculateStatistics();
        }

        // Sync names button
        if (GUILayout.Button("Sync Names with Filenames", EditorStyles.toolbarButton))
        {
            SyncAllBuildingNamesWithFilenames();
        }

        // Create new building button
        if (GUILayout.Button("Create Building", EditorStyles.toolbarButton))
        {
            CreateNewBuilding();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawStatistics()
    {
        if (!showStatistics) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("📊 Building Statistics", EditorStyles.boldLabel);

        // First row: Building Types
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Types:", GUILayout.Width(40));
        foreach (var kvp in buildingTypeCounts)
        {
            if (kvp.Value > 0)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(80));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Second row: Shop Types
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Shops:", GUILayout.Width(40));
        foreach (var kvp in shopTypeCounts)
        {
            if (kvp.Value > 0 && kvp.Key != ShopType.None)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(70));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Third row: Accommodation Tiers
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Hotels:", GUILayout.Width(40));
        foreach (var kvp in accommodationTierCounts)
        {
            if (kvp.Value > 0 && kvp.Key != AccommodationTier.Free)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(60));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Fourth row: Restaurant Tiers
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Restaurants:", GUILayout.Width(70));
        foreach (var kvp in restaurantTierCounts)
        {
            if (kvp.Value > 0)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(60));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Fifth row: Service Types
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Services:", GUILayout.Width(55));
        foreach (var kvp in serviceTypeCounts)
        {
            if (kvp.Value > 0 && kvp.Key != ServiceTypes.None)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(70));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Sixth row: Rarity
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Rarity:", GUILayout.Width(40));
        foreach (var kvp in rarityCounts)
        {
            if (kvp.Value > 0)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(60));
            }
        }
        EditorGUILayout.EndHorizontal();

        // Seventh row: Themes (show only those with counts > 0)
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Themes:", GUILayout.Width(45));
        int themeCount = 0;
        foreach (var kvp in themeCounts)
        {
            if (kvp.Value > 0)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(65));
                themeCount++;
                if (themeCount % 8 == 0) // Wrap to new line if too many
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(45);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        // Eighth row: Environment Tags (show only those with counts > 0)
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Environments:", GUILayout.Width(70));
        int envCount = 0;
        foreach (var kvp in environmentTagCounts)
        {
            if (kvp.Value > 0 && kvp.Key != EnvironmentTag.None)
            {
                string label = $"{kvp.Key}: {kvp.Value}";
                EditorGUILayout.LabelField(label, EditorStyles.miniLabel, GUILayout.Width(65));
                envCount++;
                if (envCount % 8 == 0) // Wrap to new line if too many
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                    GUILayout.Space(70);
                }
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void DrawFilters()
    {
        if (!showFilters) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Filters", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();

        // Filter type selector
        EditorGUILayout.LabelField("Filter by:", GUILayout.Width(50));
        ActiveFilterType newFilter = (ActiveFilterType)EditorGUILayout.EnumPopup(activeFilter, GUILayout.Width(150));
        if (newFilter != activeFilter)
        {
            activeFilter = newFilter;
            UpdateFilter();
        }

        GUILayout.Space(20);

        // Dynamic filter value selector based on active filter type
        switch (activeFilter)
        {
            case ActiveFilterType.Continent:
                int continentIndex = Array.IndexOf(allContinents, selectedContinent);
                if (continentIndex == -1) continentIndex = 0;
                int newContinentIndex = EditorGUILayout.Popup(continentIndex, continentNames, GUILayout.Width(150));
                if (newContinentIndex != continentIndex)
                {
                    selectedContinent = allContinents[newContinentIndex];
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.BuildingType:
                BuildingType newBuildingType = (BuildingType)EditorGUILayout.EnumPopup(selectedBuildingType, GUILayout.Width(150));
                if (!newBuildingType.Equals(selectedBuildingType))
                {
                    selectedBuildingType = newBuildingType;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.Environment:
                EnvironmentTag newEnvironmentTag = (EnvironmentTag)EditorGUILayout.EnumPopup(selectedEnvironmentTag, GUILayout.Width(150));
                if (!newEnvironmentTag.Equals(selectedEnvironmentTag))
                {
                    selectedEnvironmentTag = newEnvironmentTag;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.Rarity:
                RarityTier newRarity = (RarityTier)EditorGUILayout.EnumPopup(selectedRarity, GUILayout.Width(150));
                if (!newRarity.Equals(selectedRarity))
                {
                    selectedRarity = newRarity;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.AccommodationTier:
                AccommodationTier newAccommodationTier = (AccommodationTier)EditorGUILayout.EnumPopup(selectedAccommodationTier, GUILayout.Width(150));
                if (!newAccommodationTier.Equals(selectedAccommodationTier))
                {
                    selectedAccommodationTier = newAccommodationTier;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.RestaurantTier:
                RestaurantTier newRestaurantTier = (RestaurantTier)EditorGUILayout.EnumPopup(selectedRestaurantTier, GUILayout.Width(150));
                if (!newRestaurantTier.Equals(selectedRestaurantTier))
                {
                    selectedRestaurantTier = newRestaurantTier;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.ShopType:
                ShopType newShopType = (ShopType)EditorGUILayout.EnumPopup(selectedShopType, GUILayout.Width(150));
                if (!newShopType.Equals(selectedShopType))
                {
                    selectedShopType = newShopType;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.ServiceType:
                ServiceTypes newServiceType = (ServiceTypes)EditorGUILayout.EnumPopup(selectedServiceType, GUILayout.Width(150));
                if (!newServiceType.Equals(selectedServiceType))
                {
                    selectedServiceType = newServiceType;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.Culture:
                EditorGUILayout.LabelField("Culture selector - implement as needed", GUILayout.Width(200));
                break;

            case ActiveFilterType.Theme:
                Theme newTheme = (Theme)EditorGUILayout.EnumPopup(selectedTheme, GUILayout.Width(150));
                if (!newTheme.Equals(selectedTheme))
                {
                    selectedTheme = newTheme;
                    UpdateFilter();
                }
                break;

            case ActiveFilterType.Status:
                BuildingStatus newStatus = (BuildingStatus)EditorGUILayout.EnumPopup(selectedStatus, GUILayout.Width(150));
                if (newStatus != selectedStatus)
                {
                    selectedStatus = newStatus;
                    UpdateFilter();
                }
                break;
        }

        // Clear filter button
        if (activeFilter != ActiveFilterType.None && GUILayout.Button("Clear Filter", GUILayout.Width(100)))
        {
            activeFilter = ActiveFilterType.None;
            UpdateFilter();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void DrawNavigation()
    {
        EditorGUILayout.BeginHorizontal();

        GUILayout.FlexibleSpace();

        // Items per screen selector
        EditorGUILayout.LabelField("Rows per screen:", GUILayout.Width(100));
        int rowsPerScreen = itemsPerScreen / 5;
        int newRowsPerScreen = EditorGUILayout.IntPopup(rowsPerScreen, new[] { "1", "2", "3", "4", "5" }, new[] { 1, 2, 3, 4, 5 }, GUILayout.Width(60));
        if (newRowsPerScreen != rowsPerScreen)
        {
            itemsPerScreen = newRowsPerScreen * 5;
            currentSliceIndex = Mathf.Min(currentSliceIndex, filteredCount - itemsPerScreen);
            if (currentSliceIndex < 0) currentSliceIndex = 0;
        }

        GUILayout.FlexibleSpace();

        // Page navigation
        int totalPages = Mathf.CeilToInt((float)filteredCount / itemsPerScreen);
        int currentPage = currentSliceIndex / itemsPerScreen + 1;

        if (GUILayout.Button("<<", GUILayout.Width(40)))
        {
            currentSliceIndex = 0;
        }

        if (GUILayout.Button("<", GUILayout.Width(40)))
        {
            currentSliceIndex = Mathf.Max(0, currentSliceIndex - itemsPerScreen);
        }

        EditorGUILayout.LabelField($"Page {currentPage} of {totalPages}", GUILayout.Width(80));

        if (GUILayout.Button(">", GUILayout.Width(40)))
        {
            currentSliceIndex = Mathf.Min(filteredCount - itemsPerScreen, currentSliceIndex + itemsPerScreen);
            if (currentSliceIndex < 0) currentSliceIndex = 0;
        }

        if (GUILayout.Button(">>", GUILayout.Width(40)))
        {
            currentSliceIndex = filteredCount - itemsPerScreen;
            if (currentSliceIndex < 0) currentSliceIndex = 0;
        }

        GUILayout.FlexibleSpace();

        EditorGUILayout.EndHorizontal();
    }

    private void DeleteBuilding(BuildingData building)
    {
        try
        {
            string assetPath = AssetDatabase.GetAssetPath(building);

            if (!string.IsNullOrEmpty(assetPath))
            {
                // Remove from status tracking
                if (buildingStatuses.ContainsKey(assetPath))
                {
                    buildingStatuses.Remove(assetPath);
                    string key = STATUS_PREF_KEY + assetPath;
                    EditorPrefs.DeleteKey(key);
                }

                // Remove from our lists
                allBuildings = allBuildings.Where(b => b != building).ToArray();
                filteredBuildings.Remove(building);

                // Remove from foldout dictionary
                if (buildingFoldouts.ContainsKey(building))
                {
                    buildingFoldouts.Remove(building);
                }

                // Delete the asset
                AssetDatabase.DeleteAsset(assetPath);
                AssetDatabase.SaveAssets();

                // Update counts
                totalBuildings = allBuildings.Length;
                RecalculateStatusCounts();
                filteredCount = filteredBuildings.Count;
                CalculateStatistics();

                Debug.Log($"Building '{building.buildingName}' deleted successfully.");

                // Force refresh
                Repaint();
            }
            else
            {
                Debug.LogError($"Could not delete building '{building.buildingName}' - asset path not found.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Error deleting building: {e.Message}");
        }
    }

    private void DrawServiceSubtypeFields(BuildingData building)
    {
        if (building.serviceType == ServiceTypes.None) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField($"Service Subtype: {building.serviceType}", EditorStyles.boldLabel);

        switch (building.serviceType)
        {
            case ServiceTypes.npcInteraction:
                NpcInteractionType newNpcType = (NpcInteractionType)EditorGUILayout.EnumPopup("NPC Interaction Type:", building.npcInteractionType);
                if (newNpcType != building.npcInteractionType)
                {
                    building.npcInteractionType = newNpcType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.visaSystem:
                VisaSystemType newVisaType = (VisaSystemType)EditorGUILayout.EnumPopup("Visa System Type:", building.visaSystemType);
                if (newVisaType != building.visaSystemType)
                {
                    building.visaSystemType = newVisaType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.gambling:
                GamblingType newGamblingType = (GamblingType)EditorGUILayout.EnumPopup("Gambling Type:", building.gamblingType);
                if (newGamblingType != building.gamblingType)
                {
                    building.gamblingType = newGamblingType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.stats:
                StatsType newStatsType = (StatsType)EditorGUILayout.EnumPopup("Stats Type:", building.statsType);
                if (newStatsType != building.statsType)
                {
                    building.statsType = newStatsType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.apearance:
                AppearanceType newAppearanceType = (AppearanceType)EditorGUILayout.EnumPopup("Appearance Type:", building.appearanceType);
                if (newAppearanceType != building.appearanceType)
                {
                    building.appearanceType = newAppearanceType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.enviroment:
                EnvironmentType newEnvironmentType = (EnvironmentType)EditorGUILayout.EnumPopup("Environment Type:", building.environmentType);
                if (newEnvironmentType != building.environmentType)
                {
                    building.environmentType = newEnvironmentType;
                    EditorUtility.SetDirty(building);
                }
                break;

            case ServiceTypes.recycling:
                RecyclingType newRecyclingType = (RecyclingType)EditorGUILayout.EnumPopup("Recycling Type:", building.recyclingType);
                if (newRecyclingType != building.recyclingType)
                {
                    building.recyclingType = newRecyclingType;
                    EditorUtility.SetDirty(building);
                }
                break;
        }

        EditorGUILayout.EndVertical();
    }

    private void ResetServiceSubtypes(BuildingData building)
    {
        building.npcInteractionType = NpcInteractionType.None;
        building.visaSystemType = VisaSystemType.None;
        building.gamblingType = GamblingType.None;
        building.statsType = StatsType.None;
        building.appearanceType = AppearanceType.None;
        building.environmentType = EnvironmentType.None;
        building.recyclingType = RecyclingType.None;
    }

    private void DrawEnumFlagField(List<EnvironmentTag> tags, Action onChanged)
    {
        EnvironmentTag currentFlags = EnvironmentTag.None;
        foreach (var tag in tags)
        {
            currentFlags |= tag;
        }

        EnvironmentTag newFlags = (EnvironmentTag)EditorGUILayout.EnumFlagsField(currentFlags);

        if (newFlags != currentFlags)
        {
            tags.Clear();
            foreach (EnvironmentTag value in Enum.GetValues(typeof(EnvironmentTag)))
            {
                if (value != EnvironmentTag.None && newFlags.HasFlag(value))
                {
                    tags.Add(value);
                }
            }
            onChanged?.Invoke();
        }
    }

    private void DrawBuildingGrid()
    {
        if (filteredBuildings.Count == 0)
        {
            EditorGUILayout.HelpBox("No buildings match the current filters.", MessageType.Info);
            return;
        }

        // Navigation
        DrawNavigation();

        // Scroll view for buildings
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        int startIndex = currentSliceIndex;
        int endIndex = Mathf.Min(currentSliceIndex + itemsPerScreen, filteredBuildings.Count);

        // Calculate how many rows we need
        int cardsPerRow = 5;
        int currentIndex = startIndex;

        while (currentIndex < endIndex)
        {
            // Start a new row
            EditorGUILayout.BeginHorizontal();

            // Draw up to 'cardsPerRow' cards in this row
            for (int col = 0; col < cardsPerRow && currentIndex < endIndex; col++)
            {
                BuildingData building = filteredBuildings[currentIndex];

                // Begin a vertical layout for this card with flexible width
                EditorGUILayout.BeginVertical(GUILayout.Width(300), GUILayout.ExpandWidth(true));
                DrawBuildingCard(building);
                EditorGUILayout.EndVertical();

                // Add some spacing between cards
                if (col < cardsPerRow - 1 && currentIndex + 1 < endIndex)
                {
                    GUILayout.Space(10);
                }

                currentIndex++;
            }

            EditorGUILayout.EndHorizontal();

            // Add spacing between rows
            GUILayout.Space(15);
        }

        EditorGUILayout.EndScrollView();

        // Bottom navigation
        DrawNavigation();
    }

    private void DrawBuildingCard(BuildingData building)
    {
        // Use a subtle background color for the card
        Color originalColor = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.85f, 0.85f, 0.85f);

        EditorGUILayout.BeginVertical("box");
        GUI.backgroundColor = originalColor;

        // === STATUS FLAG IN TOP-LEFT CORNER ===
        BuildingStatus currentStatus = GetBuildingStatus(building);

        // Draw status indicator in top-left corner
        EditorGUILayout.BeginHorizontal();

        // Status badge
        Color statusColor = currentStatus == BuildingStatus.Done ? Color.green : Color.yellow;
        Color originalBgColor = GUI.backgroundColor;
        GUI.backgroundColor = statusColor;

        string statusIcon = currentStatus == BuildingStatus.Done ? "✅" : "🔨";
        string statusLabel = currentStatus == BuildingStatus.Done ? " DONE" : " IN PROGRESS";

        // Make the status clickable to toggle
        if (GUILayout.Button(statusIcon + statusLabel, GUILayout.Width(120), GUILayout.Height(20)))
        {
            // Toggle status
            BuildingStatus newStatus = currentStatus == BuildingStatus.Done ? BuildingStatus.InProgress : BuildingStatus.Done;
            SaveStatus(building, newStatus);

            // Force repaint to update the display
            Repaint();
        }

        GUI.backgroundColor = originalBgColor;

        GUILayout.FlexibleSpace();

        // === FILENAME DISPLAY ===
        string assetPath = AssetDatabase.GetAssetPath(building);
        string fileName = !string.IsNullOrEmpty(assetPath) ? System.IO.Path.GetFileName(assetPath) : "Unsaved Asset";

        Color bgColor = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.7f, 0.7f, 0.7f);
        EditorGUILayout.LabelField($"📄 {fileName}", EditorStyles.centeredGreyMiniLabel, GUILayout.Width(150));
        GUI.backgroundColor = bgColor;

        // Delete button
        GUI.backgroundColor = new Color(1f, 0.3f, 0.3f);
        if (GUILayout.Button("🗑", GUILayout.Width(25), GUILayout.Height(18)))
        {
            if (EditorUtility.DisplayDialog(
                "Delete Building",
                $"Are you sure you want to delete '{building.buildingName}'?\n\nThis action cannot be undone.",
                "Delete",
                "Cancel"))
            {
                DeleteBuilding(building);
                return; // Exit early as the building is now deleted
            }
        }
        GUI.backgroundColor = originalColor;

        EditorGUILayout.EndHorizontal();

        // Separator
        GUILayout.Space(2);

        // === ALWAYS VISIBLE SPRITE PREVIEW SECTION ===
        EditorGUILayout.BeginHorizontal();

        // Larger sprite preview always visible
        if (building.sprite != null)
        {
            Texture2D previewTexture = SpriteToTexture(building.sprite);
            if (previewTexture != null)
            {
                GUILayout.Label(previewTexture, GUILayout.Width(64), GUILayout.Height(64));
            }
        }
        else
        {
            GUILayout.Box("No Sprite", GUILayout.Width(64), GUILayout.Height(64));
        }

        // Sprite selector - always visible
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField("Building Sprite:", EditorStyles.miniLabel);
        Sprite newSprite = (Sprite)EditorGUILayout.ObjectField(building.sprite, typeof(Sprite), false, GUILayout.Width(120));
        if (newSprite != building.sprite)
        {
            building.sprite = newSprite;
            EditorUtility.SetDirty(building);
        }
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();

        // Separator after sprite section
        GUILayout.Space(5);

        // === REST OF THE CARD (compact info) ===

        // Header with name and type
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Name:", GUILayout.Width(35));
        string newName = EditorGUILayout.TextField(building.buildingName);
        if (newName != building.buildingName)
        {
            building.buildingName = newName;
            EditorUtility.SetDirty(building);
        }
        EditorGUILayout.EndHorizontal();

        // Building type with tier badge
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Type:", GUILayout.Width(35));
        BuildingType newType = (BuildingType)EditorGUILayout.EnumPopup(building.buildingType, GUILayout.Width(100));
        if (newType != building.buildingType)
        {
            building.buildingType = newType;
            // Reset type-specific fields when changing type
            if (newType != BuildingType.Accommodation)
                building.accommodationTier = AccommodationTier.Free;
            if (newType != BuildingType.Restaurant)
                building.restaurantTier = RestaurantTier.OneStar;
            if (newType != BuildingType.Shop)
                building.shopType = ShopType.None;
            if (newType != BuildingType.Service)
            {
                building.serviceType = ServiceTypes.None;
                ResetServiceSubtypes(building);
            }
            EditorUtility.SetDirty(building);
            CalculateStatistics(); // Update stats when type changes
        }

        // Show tier badge if applicable
        if (building.buildingType == BuildingType.Accommodation)
        {
            GUILayout.Label($" [{building.accommodationTier}]", EditorStyles.miniLabel);
        }
        else if (building.buildingType == BuildingType.Restaurant)
        {
            GUILayout.Label($" [{building.restaurantTier}]", EditorStyles.miniLabel);
        }
        else if (building.buildingType == BuildingType.Shop)
        {
            GUILayout.Label($" [{building.shopType}]", EditorStyles.miniLabel);
        }
        else if (building.buildingType == BuildingType.Service)
        {
            GUILayout.Label($" [{building.serviceType}]", EditorStyles.miniLabel);
        }
        EditorGUILayout.EndHorizontal();

        // === SIZE FIELD ===
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Size:", GUILayout.Width(35));
        Vector2Int newSize = EditorGUILayout.Vector2IntField("", building.tileSize, GUILayout.Width(100));
        if (newSize != building.tileSize)
        {
            // Ensure minimum size of 1x1
            newSize.x = Mathf.Max(1, newSize.x);
            newSize.y = Mathf.Max(1, newSize.y);
            building.tileSize = newSize;
            EditorUtility.SetDirty(building);
        }
        EditorGUILayout.EndHorizontal();

        // === DENSITY FIELD WITH LEGEND ===
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Density:", GUILayout.Width(50));

        // Create a custom dropdown with legend values
        string[] densityOptions = new string[] {
            "0 - Border",
            "1 - Rural",
            "2 - Urban",
            "3 - City Center"
        };

        // Convert density value (1-10) to index (0-3)
        int densityIndex = Mathf.Clamp(building.density - 1, 0, 3);

        // Show dropdown
        int newDensityIndex = EditorGUILayout.Popup(densityIndex, densityOptions, GUILayout.Width(150));
        int newDensity = newDensityIndex + 1; // Convert back to 1-4 range

        if (newDensity != building.density)
        {
            building.density = newDensity;
            EditorUtility.SetDirty(building);
        }

        // Show visual indicator of density level
        GUILayout.Space(5);
        Color densityColor = GetDensityColor(building.density);
        Color originalDensityColor = GUI.backgroundColor;
        GUI.backgroundColor = densityColor;
        GUILayout.Box("", GUILayout.Width(20), GUILayout.Height(15));
        GUI.backgroundColor = originalDensityColor;

        EditorGUILayout.EndHorizontal();

        // === TYPE-SPECIFIC FIELDS ===

        // Shop Type - only show if building is a Shop
        if (building.buildingType == BuildingType.Shop)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Shop Type:", GUILayout.Width(65));
            ShopType newShopType = (ShopType)EditorGUILayout.EnumPopup(building.shopType, GUILayout.Width(150));
            if (newShopType != building.shopType)
            {
                building.shopType = newShopType;
                EditorUtility.SetDirty(building);
                CalculateStatistics();
            }
            EditorGUILayout.EndHorizontal();
        }

        // Service Type - only show if building is a Service
        if (building.buildingType == BuildingType.Service)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Service Type:", GUILayout.Width(75));
            ServiceTypes newServiceType = (ServiceTypes)EditorGUILayout.EnumPopup(building.serviceType, GUILayout.Width(150));
            if (newServiceType != building.serviceType)
            {
                building.serviceType = newServiceType;
                ResetServiceSubtypes(building);
                EditorUtility.SetDirty(building);
                CalculateStatistics();
            }
            EditorGUILayout.EndHorizontal();

            // Service Subtype - only show if a specific service type is selected
            DrawServiceSubtypeFields(building);
        }

        // Accommodation Tier - only show if building is Accommodation
        if (building.buildingType == BuildingType.Accommodation)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Accommodation Tier:", GUILayout.Width(110));
            AccommodationTier newAccommodationTier = (AccommodationTier)EditorGUILayout.EnumPopup(building.accommodationTier, GUILayout.Width(150));
            if (newAccommodationTier != building.accommodationTier)
            {
                building.accommodationTier = newAccommodationTier;
                EditorUtility.SetDirty(building);
                CalculateStatistics();
            }
            EditorGUILayout.EndHorizontal();
        }

        // Restaurant Tier - only show if building is Restaurant
        if (building.buildingType == BuildingType.Restaurant)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Restaurant Tier:", GUILayout.Width(95));
            RestaurantTier newRestaurantTier = (RestaurantTier)EditorGUILayout.EnumPopup(building.restaurantTier, GUILayout.Width(150));
            if (newRestaurantTier != building.restaurantTier)
            {
                building.restaurantTier = newRestaurantTier;
                EditorUtility.SetDirty(building);
                CalculateStatistics();
            }
            EditorGUILayout.EndHorizontal();
        }

        // Separator
        GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));

        // Quick stats in a single line
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Wealth: {building.wealth}", GUILayout.Width(60));
        EditorGUILayout.LabelField($"Rarity: {building.uniqueness}", GUILayout.Width(80));
        EditorGUILayout.LabelField($"Floors: {building.floors}", GUILayout.Width(60));
        EditorGUILayout.EndHorizontal();

        // Placement indicators
        EditorGUILayout.BeginHorizontal();
        if (building.requiresRoadAccess) GUILayout.Label("🚗", GUILayout.Width(20));
        if (building.cornerOnly) GUILayout.Label("⬛", GUILayout.Width(20));
        if (building.edgeOnly) GUILayout.Label("📏", GUILayout.Width(20));
        if (building.nearWater) GUILayout.Label("💧", GUILayout.Width(20));
        if (building.canHostEventSpace) GUILayout.Label("🎪", GUILayout.Width(20));
        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();

        // Compact environment tags display
        if (building.environmentTags.Count > 0)
        {
            string envTags = string.Join(", ", building.environmentTags.Take(3));
            if (building.environmentTags.Count > 3) envTags += "...";
            EditorGUILayout.LabelField($"Env: {envTags}", EditorStyles.miniLabel);
        }

        // Compact cultures/themes display
        if (building.cultures.Count > 0)
        {
            string cultures = string.Join(", ", building.cultures.Take(2).Select(c => c != null ? c.name : "None"));
            if (building.cultures.Count > 2) cultures += "...";
            EditorGUILayout.LabelField($"Cultures: {cultures}", EditorStyles.miniLabel);
        }

        // Expandable section for editing (collapsible)
        if (!buildingFoldouts.ContainsKey(building))
        {
            buildingFoldouts[building] = false;
        }
        buildingFoldouts[building] = EditorGUILayout.Foldout(buildingFoldouts[building], "Extended Properties");
        if (buildingFoldouts[building])
        {
            EditorGUILayout.Space(5);

            // Detailed stats in two columns
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Stats:", EditorStyles.boldLabel);
            building.floors = EditorGUILayout.IntField("Floors:", building.floors);
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField("Properties:", EditorStyles.boldLabel);
            building.canHostEventSpace = EditorGUILayout.Toggle("Can Host Event", building.canHostEventSpace);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();

            // Full environment tags editor
            EditorGUILayout.LabelField("Environment Tags:", EditorStyles.miniLabel);
            DrawEnumFlagField(building.environmentTags, UpdateBuildingDirty);

            // Cultures editor
            EditorGUILayout.LabelField("Cultures:", EditorStyles.miniLabel);
            for (int i = 0; i < building.cultures.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                Location newCulture = (Location)EditorGUILayout.ObjectField(building.cultures[i], typeof(Location), false);
                if (newCulture != building.cultures[i])
                {
                    building.cultures[i] = newCulture;
                    EditorUtility.SetDirty(building);
                }
                if (GUILayout.Button("X", GUILayout.Width(20)))
                {
                    building.cultures.RemoveAt(i);
                    EditorUtility.SetDirty(building);
                    i--;
                }
                EditorGUILayout.EndHorizontal();
            }
            if (GUILayout.Button("Add Culture", GUILayout.Width(100)))
            {
                building.cultures.Add(null);
                EditorUtility.SetDirty(building);
            }

            // Themes editor
            EditorGUILayout.LabelField("Themes:", EditorStyles.miniLabel);
            for (int i = 0; i < building.themes.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                Theme newTheme = (Theme)EditorGUILayout.EnumPopup(building.themes[i]);
                if (!newTheme.Equals(building.themes[i]))
                {
                    building.themes[i] = newTheme;
                    EditorUtility.SetDirty(building);
                    CalculateStatistics();
                }
                if (GUILayout.Button("X", GUILayout.Width(20)))
                {
                    building.themes.RemoveAt(i);
                    EditorUtility.SetDirty(building);
                    CalculateStatistics();
                    i--;
                }
                EditorGUILayout.EndHorizontal();
            }
            if (GUILayout.Button("Add Theme", GUILayout.Width(100)))
            {
                building.themes.Add(Theme.Residential);
                EditorUtility.SetDirty(building);
                CalculateStatistics();
            }
        }

        // Select button
        EditorGUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Select in Project", GUILayout.Width(120)))
        {
            Selection.activeObject = building;
            EditorGUIUtility.PingObject(building);
        }
        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void UpdateBuildingDirty()
    {
        // This will be called when building properties change
        // The actual dirty flag is set in the individual field changes
        CalculateStatistics();
    }

    private Color GetDensityColor(int density)
    {
        switch (density)
        {
            case 1: return new Color(0.8f, 0.9f, 0.8f); // Light green - Border
            case 2: return new Color(0.6f, 0.8f, 0.4f); // Medium green - Rural
            case 3: return new Color(0.8f, 0.7f, 0.3f); // Yellow - Urban
            case 4: return new Color(0.8f, 0.3f, 0.3f); // Red - City Center
            default: return Color.gray;
        }
    }

    private void SyncAllBuildingNamesWithFilenames()
    {
        int updatedCount = 0;

        foreach (BuildingData building in allBuildings)
        {
            string assetPath = AssetDatabase.GetAssetPath(building);
            if (!string.IsNullOrEmpty(assetPath))
            {
                string fileName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
                if (building.buildingName != fileName)
                {
                    building.buildingName = fileName;
                    EditorUtility.SetDirty(building);
                    updatedCount++;
                }
            }
        }

        if (updatedCount > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log($"Updated {updatedCount} building names to match filenames");
            UpdateFilter();
        }
        else
        {
            Debug.Log("All building names already match their filenames");
        }
    }

    private void CreateNewBuilding()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Save Building",
            "NewBuilding.asset",
            "asset",
            "Please enter a file name to save the building"
        );

        if (!string.IsNullOrEmpty(path))
        {
            BuildingData newBuilding = ScriptableObject.CreateInstance<BuildingData>();

            // Get the filename without extension and use it as the building name
            string fileName = System.IO.Path.GetFileNameWithoutExtension(path);
            newBuilding.buildingName = fileName;

            newBuilding.tileSize = new Vector2Int(1, 1);

            AssetDatabase.CreateAsset(newBuilding, path);
            AssetDatabase.SaveAssets();

            // Set status to In Progress by default
            SaveStatus(newBuilding, BuildingStatus.InProgress);

            LoadAllBuildings();
            LoadStatuses();
            UpdateFilter();
            CalculateStatistics();

            // Select the newly created building
            Selection.activeObject = newBuilding;
            EditorGUIUtility.PingObject(newBuilding);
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