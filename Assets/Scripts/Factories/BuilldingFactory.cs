using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.IO;

/// <summary>
/// BuilldingFactory - Generates BuildingCollectionSO assets for cities
/// 
/// RESPONSIBILITIES:
/// - Select appropriate buildings based on Location theme + hierarchy
/// - Generate unique BuildingCollection for each city
/// - Output ScriptableObject that can be saved/loaded
/// 
/// DOES NOT handle:
/// - Event Spaces (separate system)
/// - Building placement (CityBuilder handles this)
/// - Runtime visual variants
/// </summary>
/// 
/// 

/*
 * JSON GENERATION LOGS
 * --------------------
 * Detailed per-city generation reports for debugging
 * and future analysis.
 *
 * FUTURE IDEA:
 * Investigate using a JSON index/cache to reduce repeated
 * Resources loading if profiling shows this is a bottleneck.
 *
 * If implemented, compare the cached asset inventory with
 * the actual Resources inventory and rebuild the cache
 * when its contents or version become stale.
 *
 * Not currently used as an asset cache.
 */

/*
 * CSV GENERATION SUMMARY
 * ----------------------
 * Append-only developer report.
 *
 * Used to monitor the distribution of available/generated
 * building categories and identify missing asset types.
 *
 * Artistic workflow aid: helps decide when to stop drawing
 * more homes and create more supermarkets, malls, etc.
 */


public class BuilldingFactory : MonoBehaviour
{

    [Header("Fallback Buildings")]
    public BuildingData fallbackLandmark;
    public BuildingData fallbackHome;
    public BuildingData fallbackRestaurant;
    public BuildingData fallbackShop;
    public BuildingData fallbackFiller;

    public static BuilldingFactory Instance { get; private set; }

    [Header("Data Sources")]
    [SerializeField] private string buildingDataPath = "Buildings";
    [SerializeField] private bool useStreamingAssets = true;
    [SerializeField] private bool fallbackToResources = true;
    [SerializeField] private string outputCollectionPath = "GeneratedCities/";

    [Header("Theme Generation Profiles")]
    [SerializeField] private ThemeGenerationProfile[] themeProfiles;

    // Core data
    private Dictionary<Theme, ThemeGenerationProfile> profileMap;
    private List<BuildingData> allBuildings;
    private Dictionary<string, List<BuildingData>> buildingsByCulture;

    // Services
    private BuildingSelector selector;
    private GenerationLogger logger;
    private CollectionBuilder builder;

    private bool isInitialized;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        InitializeIfNeeded();
    }

    private void InitializeIfNeeded()
    {
        if (isInitialized)
            return;

        InitializeServices();
        LoadBuildings();
        LoadProfiles();

        isInitialized = true;
    }


    public static BuilldingFactory EnsureInstance()
    {
        if (Instance != null)
        {
            Instance.InitializeIfNeeded();
            return Instance;
        }

        BuilldingFactory existing =
            FindObjectOfType<BuilldingFactory>();

        if (existing != null)
        {
            Instance = existing;
            existing.InitializeIfNeeded();
            return existing;
        }

        GameObject go = new GameObject("BuilldingFactory");
        BuilldingFactory factory =
            go.AddComponent<BuilldingFactory>();

        // Awake normally initializes the factory.
        // The guard makes this call safe if it already did.
        factory.InitializeIfNeeded();

        DontDestroyOnLoad(go);

        Debug.Log(
            "BuilldingFactory: Created via EnsureInstance");

        return factory;
    }


    // Make InitializeServices public so we can call it if needed
    public void InitializeServices()
    {
        selector = new BuildingSelector();
        logger = new GenerationLogger();
        builder = new CollectionBuilder(selector);
    }

    // Add a public method to load buildings if needed
    public void LoadBuildings()
    {
        allBuildings = new List<BuildingData>(
           Resources.LoadAll<BuildingData>("Buildings")
       );
        BuildCultureIndex();
        Debug.Log($"BuilldingFactory: Loaded {allBuildings.Count} building assets");
    }

    public void LoadProfiles()
    {
        profileMap = new Dictionary<Theme, ThemeGenerationProfile>();

        if (themeProfiles != null)
        {
            foreach (var profile in themeProfiles)
            {
                if (profile != null && !profileMap.ContainsKey(profile.theme))
                {
                    profileMap[profile.theme] = profile;
                }
            }
        }
    }

    private void BuildCultureIndex()
    {
        buildingsByCulture = new Dictionary<string, List<BuildingData>>();

        foreach (var building in allBuildings)
        {
            if (building.cultures == null) continue;

            foreach (var culture in building.cultures)
            {
                string cultureKey = GetCultureKey(culture);
                if (!buildingsByCulture.ContainsKey(cultureKey))
                    buildingsByCulture[cultureKey] = new List<BuildingData>();

                buildingsByCulture[cultureKey].Add(building);
            }
        }
    }

    private string GetCultureKey(Location culture)
    {
        List<string> path = new List<string>();
        Location current = culture;

        while (current != null)
        {
            path.Insert(0, current.name);
            current = current.partOf;
        }

        return string.Join("/", path);
    }

    public BuildingCollectionSO GenerateBuildingCollection(Location location)
    {
        Debug.Log($"[BuilldingFactory] ⚡ GENERATION STARTED for: {(location != null ? location.name : "NULL")}");

        if (location == null)
        {
            Debug.LogError("[BuilldingFactory] ❌ Cannot generate collection for null location");
            return CreateEmptyCollection();
        }

        Debug.Log($"[BuilldingFactory] 📍 Location: {location.name}, Theme: {location.theme}");

        // Initialize generation context
        var context = new GenerationContext
        {
            Location = location,
            Theme = location.theme,
            CulturePath = GetCulturePath(location)
        };

        Debug.Log($"[BuilldingFactory] 📝 Context created, CulturePath: {context.CulturePath}");

        // Start logging
        logger.StartGeneration(context);
        Debug.Log("[BuilldingFactory] 📊 Logger started");

        // Get and filter candidates
        var candidates = GetCandidatesFromHierarchy(location);
        context.Candidates = candidates;
        logger.LogCandidates(candidates);

        Debug.Log($"[BuilldingFactory] 🏗️ Found {candidates.Count} candidates before filtering");

        // Filter by theme and profile
        candidates = FilterByTheme(candidates, location.theme);
        logger.LogAfterFilter(candidates);

        Debug.Log($"[BuilldingFactory] 🔍 {candidates.Count} candidates after filtering");

        // Build the collection
        Debug.Log("[BuilldingFactory] 🏗️ Building collection...");
        var selectionPlan = builder.PlanSelection(candidates, location);
        var collection = builder.BuildCollection(selectionPlan);

        Debug.Log($"[BuilldingFactory] ✅ Collection built with {collection.GetTotalBuildingCount()} buildings");

        // Assign exit prefabs
        AssignExitPrefabs(collection, location);

        // Complete logging
        Debug.Log("[BuilldingFactory] 📝 Completing generation log...");
        logger.CompleteGeneration(collection, selectionPlan);
        logger.LogSummary(collection);
        logger.SaveToFile();

        Debug.Log($"✅ Collection generated: {collection.GetTotalBuildingCount()} total buildings");

        return collection;
    }

    #region Candidate Selection

    private List<BuildingData> GetCandidatesFromHierarchy(Location location)
    {
        var candidates = new HashSet<BuildingData>();
        Location current = location;

        // Traverse up: City -> Region -> Continent -> World fallback
        while (current != null)
        {
            string cultureKey = GetCultureKey(current);

            if (buildingsByCulture.ContainsKey(cultureKey))
            {
                foreach (var building in buildingsByCulture[cultureKey])
                {
                    candidates.Add(building);
                }
            }

            current = current.partOf;
        }

        // Always include global buildings
        AddGlobalCandidates(candidates);

        return candidates.ToList();
    }

    private void AddGlobalCandidates(HashSet<BuildingData> candidates)
    {
        // World culture
        if (buildingsByCulture.ContainsKey("World"))
        {
            foreach (var building in buildingsByCulture["World"])
            {
                candidates.Add(building);
            }
        }

        // No culture assigned
        foreach (var building in allBuildings)
        {
            if (building.cultures == null || building.cultures.Count == 0)
            {
                candidates.Add(building);
            }
        }
    }

    private List<BuildingData> FilterByTheme(List<BuildingData> candidates, Theme theme)
    {
        return candidates.Where(b => IsValidForTheme(b, theme)).ToList();
    }

    private bool IsValidForTheme(BuildingData building, Theme theme)
    {
        if (building.themes == null || building.themes.Count == 0)
            return true;
        return building.themes.Contains(theme);
    }

    #endregion

    #region Helper Methods

    private string GetCulturePath(Location location)
    {
        List<string> path = new List<string>();
        Location current = location;

        while (current != null)
        {
            path.Add(current.name);
            current = current.partOf;
        }

        return string.Join(" -> ", path);
    }

    private void AssignExitPrefabs(BuildingCollectionSO collection, Location location)
    {
        // Exit prefabs are loaded from Resources or assigned in CityBuilder
        // The BuilldingFactory just marks which exits are needed based on location
        var data = collection.data;

        // Border controls based on neighbours
        if (location.Neigbohrs != null && location.Neigbohrs.Length > 0)
        {
            data.BorderControlNorthPrefab = null;
            data.BorderControlSouthPrefab = null;
            data.BorderControlEastPrefab = null;
            data.BorderControlWestPrefab = null;
        }

        // Harbour if touching water
        if (location.BorderingSeas != null && location.BorderingSeas.Length > 0)
        {
            data.HarbourPrefabs = null;
        }

        // Airport if location has one
        if (location.hasAirport)
        {
            data.AirportPrefab = null;
        }
    }

    private BuildingCollectionSO CreateEmptyCollection()
    {
        var so = ScriptableObject.CreateInstance<BuildingCollectionSO>();
        so.data = new BuildingCollection();
        so.data.Fillers = new BuildingData[0];
        so.data.Homes = new BuildingData[0];
        so.data.Shops = new BuildingData[0];
        so.data.Rare = new BuildingData[0];
        return so;
    }

    #endregion
}

#region Core Services

/// <summary>
/// Handles building selection logic
/// </summary>
public class BuildingSelector
{
    private static readonly Dictionary<AccommodationTier, (int minWealth, int maxWealth, int minDensity, int maxDensity)>
        AccommodationTierRanges = new Dictionary<AccommodationTier, (int, int, int, int)>
        {
            { AccommodationTier.Free, (0, 2, 7, 10) },
            { AccommodationTier.Cheap, (0, 4, 5, 10) },
            { AccommodationTier.Expensive, (6, 10, 0, 5) },
            { AccommodationTier.Luxury, (8, 10, 0, 3) }
        };

    private static readonly Dictionary<RestaurantTier, (int minWealth, int maxWealth)> RestaurantTierRanges =
        new Dictionary<RestaurantTier, (int, int)>
        {
            { RestaurantTier.OneStar, (0, 4) },
            { RestaurantTier.TwoStar, (5, 7) },
            { RestaurantTier.ThreeStar, (8, 10) }
        };



    public BuildingData SelectLandmark(List<BuildingData> candidates, Location location)
    {
        var landmarks = GetPrioritizedLandmarks(candidates);

        if (landmarks.Count == 0)
        {
            landmarks = candidates
                .Where(x => x.uniqueness == RarityTier.Rare)
                .ToList();
        }

        return WeightedRandomSelect(landmarks, b => GetCulturalWeight(b, location));
    }

    private List<BuildingData> GetPrioritizedLandmarks(List<BuildingData> candidates)
    {
        return candidates
            .Where(x => x.buildingType == BuildingType.Landmark ||
                       x.uniqueness == RarityTier.UniqueGlobal ||
                       x.uniqueness == RarityTier.UniqueType)
            .ToList();
    }

    public BuildingData[] SelectRare(
    List<BuildingData> candidates,
    BuildingData excludedLandmark)
    {
        return candidates
            .Where(x => x.uniqueness == RarityTier.Rare &&
                        x.buildingType != BuildingType.Landmark &&
                        x != excludedLandmark)
            .OrderBy(x => UnityEngine.Random.value)
            .Take(3)
            .ToArray();
    }

    public BuildingData[] SelectAccommodation(List<BuildingData> candidates, AccommodationTier tier)
    {
        var range = AccommodationTierRanges[tier];

        return candidates
            .Where(x => x.buildingType == BuildingType.Accommodation && x.accommodationTier == tier)
            .Where(x => MatchesAccommodationTier(x, range))
            .OrderBy(x => UnityEngine.Random.value)
            .Take(GetAccommodationCount(tier))
            .ToArray();
    }

    private bool MatchesAccommodationTier(BuildingData building, (int minWealth, int maxWealth, int minDensity, int maxDensity) range)
    {
        return building.wealth >= range.minWealth &&
               building.wealth <= range.maxWealth &&
               building.density >= range.minDensity &&
               building.density <= range.maxDensity;
    }

    public BuildingData[] SelectRestaurant(List<BuildingData> candidates, RestaurantTier tier)
    {
        var range = RestaurantTierRanges[tier];

        return candidates
            .Where(x => x.buildingType == BuildingType.Restaurant && x.restaurantTier == tier)
            .Where(x => x.wealth >= range.minWealth && x.wealth <= range.maxWealth)
            .OrderBy(x => UnityEngine.Random.value)
            .Take(GetRestaurantCount(tier))
            .ToArray();
    }

    public BuildingData[] SelectByType(List<BuildingData> candidates, BuildingType type, RarityTier rarity, int count)
    {
        return candidates
            .Where(x => x.buildingType == type && x.uniqueness == rarity)
            .OrderBy(x => UnityEngine.Random.value)
            .Take(count)
            .ToArray();
    }

    public BuildingData[] SelectFillers(List<BuildingData> candidates, Location location)
    {
        var fillers = candidates
            .Where(x => x.buildingType == BuildingType.Filler)
            .ToList();

        var selected = new List<BuildingData>();

        for (int i = 0; i < 20 && fillers.Count > 0; i++)
        {
            // Create weighted items properly
            var weightedItems = new List<WeightedBuilding>();
            foreach (var filler in fillers)
            {
                weightedItems.Add(new WeightedBuilding
                {
                    Building = filler,
                    Weight = GetEnvironmentWeight(filler, location)
                });
            }

            var chosen = WeightedRandomSelect(weightedItems);
            if (chosen != null)
            {
                selected.Add(chosen);
                fillers.Remove(chosen);
            }
        }

        return selected.Distinct().ToArray();
    }

    #region Utility Methods

    private class WeightedBuilding
    {
        public BuildingData Building { get; set; }
        public float Weight { get; set; }
    }

    private BuildingData WeightedRandomSelect(List<WeightedBuilding> weightedItems)
    {
        if (weightedItems == null || weightedItems.Count == 0)
            return null;

        float totalWeight = weightedItems.Sum(w => w.Weight);
        float random = UnityEngine.Random.Range(0f, totalWeight);

        foreach (var item in weightedItems)
        {
            random -= item.Weight;
            if (random <= 0)
                return item.Building;
        }

        return weightedItems.LastOrDefault()?.Building;
    }

    private BuildingData WeightedRandomSelect(List<BuildingData> items, Func<BuildingData, float> weightSelector)
    {
        if (items == null || items.Count == 0)
            return null;

        float totalWeight = items.Sum(weightSelector);
        float random = UnityEngine.Random.Range(0f, totalWeight);

        foreach (var item in items)
        {
            random -= weightSelector(item);
            if (random <= 0)
                return item;
        }

        return items.LastOrDefault();
    }

    private float GetCulturalWeight(BuildingData building, Location location)
    {
        if (building.cultures == null || building.cultures.Count == 0)
            return 1f;

        float weight = 1f;
        Location current = location;
        int depth = 0;

        while (current != null && depth < 3)
        {
            if (building.cultures.Contains(current))
            {
                weight = depth == 0 ? 5f : depth == 1 ? 3f : 2f;
                break;
            }
            current = current.partOf;
            depth++;
        }

        return weight;
    }

    private float GetEnvironmentWeight(BuildingData building, Location location)
    {
        if (building.environmentTags == null || building.environmentTags.Count == 0)
            return 1f;

        float weight = 1f;

        // Match terrain
        var terrainTag = EnvironmentTagFromTerrain(location.terrainCity);
        if (terrainTag != EnvironmentTag.None && building.environmentTags.Contains(terrainTag))
            weight *= 3f;

        // Match climate
        var climateTag = EnvironmentTagFromClimate(location);
        if (climateTag != EnvironmentTag.None && building.environmentTags.Contains(climateTag))
            weight *= 2f;

        return weight;
    }

    private EnvironmentTag EnvironmentTagFromTerrain(Terrain terrain)
    {
        switch (terrain)
        {
            case Terrain.Urban: return EnvironmentTag.Urban;
            case Terrain.Rural:
            case Terrain.Farm: return EnvironmentTag.Rural;
            case Terrain.Forest:
            case Terrain.Plains: return EnvironmentTag.Nature;
            case Terrain.Desert: return EnvironmentTag.Desert;
            case Terrain.Swamp: return EnvironmentTag.Water;
            case Terrain.Mountain:
            case Terrain.Vulcano: return EnvironmentTag.Mountain;
            case Terrain.Snow: return EnvironmentTag.Cold;
            case Terrain.Beach: return EnvironmentTag.Coastal;
            case Terrain.Jungle: return EnvironmentTag.Tropical;
            case Terrain.Industrial:
            case Terrain.Sewer: return EnvironmentTag.Industrial;
            case Terrain.Cave: return EnvironmentTag.Nature;
            default: return EnvironmentTag.None;
        }
    }

    private EnvironmentTag EnvironmentTagFromClimate(Location location)
    {
        if (location.terrainCity == Terrain.Snow)
            return EnvironmentTag.Cold;

        if (location.terrainCity == Terrain.Jungle)
            return EnvironmentTag.Tropical;

        if (location.terrainCity == Terrain.Desert)
            return EnvironmentTag.Desert;

        if (location.terrainCity == Terrain.Beach || location.BorderingSeas?.Length > 0)
            return EnvironmentTag.Coastal;

        if (location.Conti == Continent.Africa || location.Conti == Continent.SouthAmerica)
        {
            if (location.terrainCity == Terrain.Jungle || location.terrainCity == Terrain.Forest)
                return EnvironmentTag.Tropical;
        }

        return EnvironmentTag.None;
    }

    private int GetAccommodationCount(AccommodationTier tier)
    {
        switch (tier)
        {
            case AccommodationTier.Free: return 1;
            case AccommodationTier.Cheap: return 3;
            case AccommodationTier.Expensive: return 2;
            case AccommodationTier.Luxury: return 1;
            default: return 2;
        }
    }

    private int GetRestaurantCount(RestaurantTier tier)
    {
        switch (tier)
        {
            case RestaurantTier.OneStar: return 5;
            case RestaurantTier.TwoStar: return 3;
            case RestaurantTier.ThreeStar: return 1;
            default: return 3;
        }
    }

    #endregion
}

/// <summary>
/// Manages building collection creation
/// </summary>
public class CollectionBuilder
{
    private BuildingSelector selector;

    public CollectionBuilder(BuildingSelector selector)
    {
        this.selector = selector;
    }


    public SelectionPlan PlanSelection(
        List<BuildingData> candidates,
        Location location)
    {
        BuildingData landmark =
            selector.SelectLandmark(candidates, location);

        return new SelectionPlan
        {
            Candidates = candidates,
            Location = location,

            Landmark = landmark,
            Rare = selector.SelectRare(candidates, landmark),

            AccommodationFree =
                selector.SelectAccommodation(
                    candidates, AccommodationTier.Free),

            AccommodationCheap =
                selector.SelectAccommodation(
                    candidates, AccommodationTier.Cheap),

            AccommodationExpensive =
                selector.SelectAccommodation(
                    candidates, AccommodationTier.Expensive),

            AccommodationLuxury =
                selector.SelectAccommodation(
                    candidates, AccommodationTier.Luxury),

            Restaurant1Star =
                selector.SelectRestaurant(
                    candidates, RestaurantTier.OneStar),

            Restaurant2Star =
                selector.SelectRestaurant(
                    candidates, RestaurantTier.TwoStar),

            Restaurant3Star =
                selector.SelectRestaurant(
                    candidates, RestaurantTier.ThreeStar),

            Shops = selector.SelectByType(
                candidates, BuildingType.Shop,
                RarityTier.Common, 5),

            Homes = selector.SelectByType(
                candidates, BuildingType.Home,
                RarityTier.Common, 10),

            Fillers = selector.SelectFillers(
                candidates, location)
        };
    }


    public BuildingCollectionSO BuildCollection(SelectionPlan plan)
    {
        var collection = ScriptableObject.CreateInstance<BuildingCollectionSO>();
        collection.data = new BuildingCollection
        {
            Landmark = plan.Landmark,
            Rare = plan.Rare,
            AccommodationFree = plan.AccommodationFree,
            AccommodationCheap = plan.AccommodationCheap,
            AccommodationExpensive = plan.AccommodationExpensive,
            AccommodationLuxury = plan.AccommodationLuxury,
            Restaurant1Star = plan.Restaurant1Star,
            Restaurant2Star = plan.Restaurant2Star,
            Restaurant3Star = plan.Restaurant3Star,
            Shops = plan.Shops,
            Homes = plan.Homes,
            Fillers = plan.Fillers
        };

        Debug.Log($"[CollectionBuilder] Built collection for {plan.Location.name} with {collection.GetTotalBuildingCount()} buildings");

        return collection;
    }
}

/// <summary>
/// Handles logging generation data
/// </summary>
public class GenerationLogger
{
    private GenerationContext context;
    private BuildingGenerationLog log;

    public void StartGeneration(GenerationContext context)
    {
        this.context = context;
        log = new BuildingGenerationLog
        {
            locationName = context.Location.name,
            theme = context.Theme,
            culturePath = context.CulturePath,
            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
    }

    public void LogCandidates(List<BuildingData> candidates)
    {
        log.buildingNames.AddRange(candidates.Select(b => b.name));
        Debug.Log($"Culture Hierarchy for {log.locationName}: {log.culturePath}");
        Debug.Log($"Total candidate buildings found: {candidates.Count}");
    }

    public void LogAfterFilter(List<BuildingData> candidates)
    {
        Debug.Log($"After filters: {candidates.Count} buildings");
    }

    public void LogSelection(string category, BuildingData building)
    {
        if (building != null)
        {
            Debug.Log($"[{category}] Selected: {building.name} (Type: {building.buildingType}, Rarity: {building.uniqueness}, Wealth: {building.wealth})");
        }
        else
        {
            Debug.LogWarning($"[{category}] No building selected");
        }
    }

    public void LogSelection(string category, BuildingData[] buildings)
    {
        if (buildings == null || buildings.Length == 0)
        {
            Debug.LogWarning($"[{category}] No buildings selected");
            return;
        }

        string buildingNames = string.Join(", ", buildings.Select(b => $"{b.name} (Rarity:{b.uniqueness})"));
        Debug.Log($"[{category}] Selected {buildings.Length} buildings: {buildingNames}");
    }

    public void CompleteGeneration(BuildingCollectionSO collection, SelectionPlan plan)
    {
        var data = collection.data;

        log.totalBuildings = collection.GetTotalBuildingCount();
        log.landmarkCount = data.Landmark != null ? 1 : 0;
        log.rareCount = data.Rare?.Length ?? 0;
        log.accommodationCount = (data.AccommodationFree?.Length ?? 0) +
                                (data.AccommodationCheap?.Length ?? 0) +
                                (data.AccommodationExpensive?.Length ?? 0) +
                                (data.AccommodationLuxury?.Length ?? 0);
        log.restaurantCount = (data.Restaurant1Star?.Length ?? 0) +
                             (data.Restaurant2Star?.Length ?? 0) +
                             (data.Restaurant3Star?.Length ?? 0);
        log.shopCount = data.Shops?.Length ?? 0;
        log.homeCount = data.Homes?.Length ?? 0;
        log.fillerCount = data.Fillers?.Length ?? 0;

        // Build category breakdown
        AddToCategoryLog("Landmark", data.Landmark);
        AddToCategoryLog("Rare", data.Rare);
        AddToCategoryLog("Accommodation_Free", data.AccommodationFree);
        AddToCategoryLog("Accommodation_Cheap", data.AccommodationCheap);
        AddToCategoryLog("Accommodation_Expensive", data.AccommodationExpensive);
        AddToCategoryLog("Accommodation_Luxury", data.AccommodationLuxury);
        AddToCategoryLog("Restaurant_1Star", data.Restaurant1Star);
        AddToCategoryLog("Restaurant_2Star", data.Restaurant2Star);
        AddToCategoryLog("Restaurant_3Star", data.Restaurant3Star);
        AddToCategoryLog("Shops", data.Shops);
        AddToCategoryLog("Homes", data.Homes);
        AddToCategoryLog("Fillers", data.Fillers);

        // Build type counts
        log.buildingTypeCounts.Clear();
        var allBuildings = GetAllBuildings(collection);
        foreach (var building in allBuildings)
        {
            string typeKey = building.buildingType.ToString();
            if (!log.buildingTypeCounts.ContainsKey(typeKey))
                log.buildingTypeCounts[typeKey] = 0;
            log.buildingTypeCounts[typeKey]++;
        }
    }

    private void AddToCategoryLog(string category, BuildingData[] buildings)
    {
        if (buildings == null) return;

        if (!log.buildingsByCategory.ContainsKey(category))
            log.buildingsByCategory[category] = new List<string>();

        foreach (var building in buildings)
        {
            if (building != null)
                log.buildingsByCategory[category].Add(building.name);
        }
    }

    private void AddToCategoryLog(string category, BuildingData building)
    {
        if (building == null) return;

        if (!log.buildingsByCategory.ContainsKey(category))
            log.buildingsByCategory[category] = new List<string>();

        log.buildingsByCategory[category].Add(building.name);
    }

    private List<BuildingData> GetAllBuildings(BuildingCollectionSO collection)
    {
        var all = new List<BuildingData>();
        var data = collection.data;

        if (data.Landmark != null) all.Add(data.Landmark);
        all.AddRange(data.Rare ?? new BuildingData[0]);
        all.AddRange(data.AccommodationFree ?? new BuildingData[0]);
        all.AddRange(data.AccommodationCheap ?? new BuildingData[0]);
        all.AddRange(data.AccommodationExpensive ?? new BuildingData[0]);
        all.AddRange(data.AccommodationLuxury ?? new BuildingData[0]);
        all.AddRange(data.Restaurant1Star ?? new BuildingData[0]);
        all.AddRange(data.Restaurant2Star ?? new BuildingData[0]);
        all.AddRange(data.Restaurant3Star ?? new BuildingData[0]);
        all.AddRange(data.Shops ?? new BuildingData[0]);
        all.AddRange(data.Homes ?? new BuildingData[0]);
        all.AddRange(data.Fillers ?? new BuildingData[0]);

        return all;
    }

    public void LogSummary(BuildingCollectionSO collection)
    {
        Debug.Log($@"
=== BUILDING GENERATION SUMMARY ===
Location: {log.locationName}
Theme: {log.theme}
Culture: {log.culturePath}
Timestamp: {log.timestamp}

--- Building Counts ---
Total Buildings: {log.totalBuildings}
Landmarks: {log.landmarkCount}
Rare Buildings: {log.rareCount}
Accommodations: {log.accommodationCount}
Restaurants: {log.restaurantCount}
Shops: {log.shopCount}
Homes: {log.homeCount}
Fillers: {log.fillerCount}

--- Building Type Breakdown ---
{string.Join("\n", log.buildingTypeCounts.Select(kvp => $"{kvp.Key}: {kvp.Value}"))}

--- Category Details ---
{string.Join("\n", log.buildingsByCategory.Select(kvp => $"{kvp.Key}: {string.Join(", ", kvp.Value)}"))}
===================================");
    }

    public void SaveToFile()
    {
        try
        {
            string logPath = $"{Application.dataPath}/Logs/BuildingGeneration/";
            System.IO.Directory.CreateDirectory(logPath);

            string fileName = $"{log.locationName}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
            string fullPath = System.IO.Path.Combine(logPath, fileName);

            string json = JsonUtility.ToJson(log, true);
            System.IO.File.WriteAllText(fullPath, json);

            Debug.Log($"Generation log saved to: {fullPath}");
            SaveCSVSummary(logPath);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save generation log: {e.Message}");
        }
    }

    private void SaveCSVSummary(string directory)
    {
        try
        {
            string csvPath = System.IO.Path.Combine(directory, "BuildingGeneration_Summary.csv");
            bool fileExists = System.IO.File.Exists(csvPath);

            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(csvPath, true))
            {
                if (!fileExists)
                {
                    writer.WriteLine("Timestamp,Location,Theme,Culture,TotalBuildings,Landmarks,Rare,Accommodation,Restaurants,Shops,Homes,Fillers");
                }

                writer.WriteLine($"{log.timestamp},{log.locationName},{log.theme},{log.culturePath},{log.totalBuildings}," +
                               $"{log.landmarkCount},{log.rareCount},{log.accommodationCount},{log.restaurantCount}," +
                               $"{log.shopCount},{log.homeCount},{log.fillerCount}");
            }

            Debug.Log($"CSV summary updated at: {csvPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save CSV summary: {e.Message}");
        }
    }
}

#endregion

#region Data Models

/// <summary>
/// Context for generation process
/// </summary>
public class GenerationContext
{
    public Location Location { get; set; }
    public Theme Theme { get; set; }
    public string CulturePath { get; set; }
    public List<BuildingData> Candidates { get; set; }
}

/// <summary>
/// Selection plan containing all chosen buildings
/// </summary>
public class SelectionPlan
{
    public List<BuildingData> Candidates { get; set; }
    public Location Location { get; set; }
    public BuildingData Landmark { get; set; }
    public BuildingData[] Rare { get; set; }
    public BuildingData[] AccommodationFree { get; set; }
    public BuildingData[] AccommodationCheap { get; set; }
    public BuildingData[] AccommodationExpensive { get; set; }
    public BuildingData[] AccommodationLuxury { get; set; }
    public BuildingData[] Restaurant1Star { get; set; }
    public BuildingData[] Restaurant2Star { get; set; }
    public BuildingData[] Restaurant3Star { get; set; }
    public BuildingData[] Shops { get; set; }
    public BuildingData[] Homes { get; set; }
    public BuildingData[] Fillers { get; set; }
}

[System.Serializable]
public class BuildingGenerationLog
{
    public string locationName;
    public string culturePath;
    public Theme theme;
    public int totalBuildings;
    public int landmarkCount;
    public int rareCount;
    public int accommodationCount;
    public int restaurantCount;
    public int shopCount;
    public int homeCount;
    public int fillerCount;
    public List<string> buildingNames = new List<string>();
    public Dictionary<string, int> buildingTypeCounts = new Dictionary<string, int>();
    public Dictionary<string, List<string>> buildingsByCategory = new Dictionary<string, List<string>>();
    public string timestamp;

    public BuildingGenerationLog()
    {
        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        buildingsByCategory = new Dictionary<string, List<string>>();
    }
}



// Extension method for Location to get climate
public static class LocationExtensions
{
    public static Climate GetClimate(this Location location)
    {
        if (location.terrainCity == Terrain.Snow)
            return Climate.Arctic;

        if (location.terrainCity == Terrain.Jungle)
            return Climate.tropic;

        if (location.Conti == Continent.Africa || location.Conti == Continent.Asia)
        {
            if (location.terrainCity == Terrain.Desert)
                return Climate.mediterane;
        }

        return Climate.moderate;
    }
}

#endregion