using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



public class BuildingRequirement
{
    public BuildingType category;
    public int desiredCount;

    // Optional gameplay constraints:
    public float weight;
    public RarityTier? maximumRarity;
}
public enum EnvironmentTag
{
    None = 0,
    Urban = 1 << 0,
    Rural = 1 << 1,
    Coastal = 1 << 2,
    Desert = 1 << 3,
    Cold = 1 << 4,
    Tropical = 1 << 5,
    Mountain = 1 << 6,
    Industrial = 1 << 7,
    Tourist = 1 << 8,
    Water = 1 << 9,
    Center = 1 << 10,
    Suburb = 1 << 11,
    Decko = 1 << 12,
    Nature = 1 << 13,
}

public enum RarityTier
{
    Filler = 1,
    Common = 2,
    Rare = 3,
    UniqueType = 4,
    UniqueGlobal = 5
}

public enum AccommodationTier
{
    Free,      // Couchsurfing, hostels, very cheap
    Cheap,     // Budget hotels, motels
    Expensive, // Mid to high-end hotels
    Luxury     // 5-star, resorts, exclusive
}

public enum RestaurantTier
{
    OneStar,   // Fast food, street food, cheap eats
    TwoStar,   // Casual dining, family restaurants
    ThreeStar  // Fine dining, gourmet, celebrity chef
}


public enum BuildingType
{
    Home,           // Residential housing
    Shop,           // General merchandise stores
    Restaurant,     // Food service establishments
    Accommodation,  // Hotels, hostels, places to sleep
    Filler,         // Decorative elements (trees, rocks, benches)
    Landmark,       // Unique city-defining structures
    Service,        // Banks, post offices, clinics (non-shop services)
    EyeCandy,     // Factories, warehouses
    Exit       // Bus stops, train stations, parking
}

// Assets/Scripts/Data/BuildingData/ShopType.cs
public enum ShopType
{
    None = 0,

    artGallery,
    Bakery,
    blackMarkert,
    Bookstore,
    Butcher,
    Clothing,
    drugstore,
    Fishmonger,
    FlowerShop,
    fruitsMarket,
    Gadjets,
    Grocery,
    Hardware,
    jewelry,
    liquorStore,
    MarketFish,
    MarketGroccery,
    MarketMeat,
    marketFruits,
    outdoorGear,
    petShop,
    Pharmacy,
    Souvenirs,
    supermarket,
    sweets,
    thriftStore,
    esotericShop,
    waterSupply,
    mall,
    weapon
}

public enum ServiceTypes
{
    None = 0,
    npcInteraction,
    visaSystem,
    gambling,
    stats,
    apearance,
    enviroment,
    recycling,
}
public enum RecyclingType
{
    None = 0,
    recyclingCenter,
    trashBin,
    compostBin,
    paperBin,
    glassBin,
    plasticBin,
}
public enum EnvironmentType
{
    None = 0,
    recordshop,
    radioStation,
    observatory,
}

public enum AppearanceType
{
    None = 0,
    hairdresser,
    opticker,
    tattooParlor,
    tanSalon,
    genderSwap,
    beautiyClinic,
}

public enum StatsType
{
    None = 0,
    hospital,
    gym,
    school,
    library,
}
public enum GamblingType
{
    None = 0,
    casino,
    illegalCasino,
    moneyExchange,
    fishing,
    arcade,
}

public enum NpcInteractionType
{
    None = 0,
    club,
    spa,
    bar,
    museum,
    moneyTransfer,
    itemTransfer,
    combat

}

public enum VisaSystemType
{
    None = 0,
    embassy,
    cityGate,
    airport,
    internationalAirport,
    harbor,
    travelAgency,
}



[CreateAssetMenu(fileName = "Building", menuName = "CityBuilder/Building")]
public partial class BuildingData : ScriptableObject
{
    [Header("Basic Info")]
    public string buildingName;
    public string description;

    [Header("Visuals")]
    public Sprite sprite;

    [Header("Size & Placement")]
    public Vector2Int tileSize;
    public bool requiresRoadAccess;
    public bool cornerOnly;
    public bool edgeOnly;
    public bool nearWater;

    [Header("Economic Stats")]
    [Range(1, 10)] public int wealth;
    [Range(1, 10)] public int density;

    [Header("Physical")]
    public int floors = 1;

    [Header("Categorization")]
    public BuildingType buildingType;

    // Only relevant if buildingType == Accommodation
    public AccommodationTier accommodationTier;

    // Only relevant if buildingType == Restaurant
    public RestaurantTier restaurantTier;

    // Only relevant if buildingType == Shop
    public ShopType shopType;

    // Only relevant if buildingType == Service
    public ServiceTypes serviceType;

    // Specific service subtypes (only relevant if serviceType matches)
    public NpcInteractionType npcInteractionType;
    public VisaSystemType visaSystemType;
    public GamblingType gamblingType;
    public StatsType statsType;
    public AppearanceType appearanceType;
    public EnvironmentType environmentType;
    public RecyclingType recyclingType;

    [Header("Cultural & Theme Binding")]
    public List<Location> cultures;      // This is fine - Location is a class
    public List<Theme> themes;           // Theme is enum - this is fine

    // Add this to your BuildingData class
    [System.NonSerialized]
    public bool showExtendedEditor = false;

    [Header("Environmental")]
    public List<EnvironmentTag> environmentTags;  // Biome/terrain suitability

    [Header("Rarity")]
    public RarityTier uniqueness;

    [Header("Gameplay Properties")]
    public bool hasInterior;             // Can player enter?
    public bool hasNPC;                  // Contains NPCs?
    public int maxOccupancy;             // How many NPCs can be inside?
    [Range(0, 3)] public int rank = 0;
    public BuildingPriceTier priceTier = BuildingPriceTier.Normal;
    [Range(0, 3)] public int duration;

    [Header("Photography (Postponed)")]
    public bool isPhotographable;
    public int photoValue;

    [Header("Event Space Integration")]
    public bool canHostEventSpace;       // Can this building be replaced by an event space?
    public bool isEventSpaceOnly;        // Is this only an event space (not permanent)?

    [Header("Collection Indexing (Auto-filled by editor)")]
    [Tooltip("Which BuildingCollection array this belongs to")]
    public string collectionArrayName;  // e.g., "Homes", "Restaurant1Star"

    [Tooltip("Index within that array (0-based)")]
    public int arrayIndex = -1;

    // Helper to get unique type ID
    public string GetTypeID() => $"{collectionArrayName}_{arrayIndex}";

    // Helper method to validate tier settings

    // ============================================================
    // Preview category derivation
    // ============================================================
    //
    // Three tiers of truth, in priority order:
    //   1. previewCategoryOverride (per-asset, explicit)
    //   2. previewActions (per-asset, authored verbs)
    //   3. type/subtype mapping (mechanical fallback, based on
    //      which GAMEPLAY SYSTEM the enums unlock — not on names)
    //
    // Returns an empty array if the building has no previewable
    // gameplay (Filler, EyeCandy, Exit with no services, etc.).

    public PreviewCategory[] GetPreviewCategories()
    {
        // Tier 1: explicit override.
        if (previewCategoryOverride != null && previewCategoryOverride.Length > 0)
            return previewCategoryOverride;

        var result = new HashSet<PreviewCategory>();

        // Tier 2: authored preview actions.
        if (previewActions != null)
        {
            foreach (var action in previewActions)
            {
                if (action == null) continue;
                result.Add(action.category);
            }
        }

        // Tier 3: type/subtype defaults.
        foreach (var cat in CategoriesForType())
            result.Add(cat);

        return result.Count == 0 ? System.Array.Empty<PreviewCategory>() : result.ToArray();
    }

    // Small helper — avoids returning the HashSet directly.
    private static PreviewCategory[] ConvertToArray(HashSet<PreviewCategory> set)
    {
        var arr = new PreviewCategory[set.Count];
        set.CopyTo(arr);
        return arr;
    }

    private IEnumerable<PreviewCategory> CategoriesForType()
    {
        switch (buildingType)
        {
            case BuildingType.Home:
                yield return PreviewCategory.Rest;
                break;

            case BuildingType.Restaurant:
                // A restaurant lets you eat. Whether it also lights
                // "Cooking" is a design call — uncomment if the
                // player can cook there.
                yield return PreviewCategory.Eating;
                // yield return PreviewCategory.Cooking;
                break;

            case BuildingType.Accommodation:
                yield return PreviewCategory.Rest;
                // Tiered accommodations usually have a restaurant.
                if (accommodationTier != AccommodationTier.Free)
                    yield return PreviewCategory.Eating;
                break;

            case BuildingType.Shop:
                yield return PreviewCategory.Shopping;
                if (IsFoodShop(shopType))
                    yield return PreviewCategory.Eating;
                if (IsLoreShop(shopType))
                    yield return PreviewCategory.Lore;
                break;

            case BuildingType.Landmark:
                yield return PreviewCategory.Lore;
                break;

            case BuildingType.Service:
                foreach (var cat in CategoriesForService())
                    yield return cat;
                break;

                // Filler, EyeCandy, Exit: no badges.
        }
    }

    private IEnumerable<PreviewCategory> CategoriesForService()
    {
        switch (serviceType)
        {
            case ServiceTypes.visaSystem:
                yield return PreviewCategory.Visa;
                break;

            case ServiceTypes.recycling:
                yield return PreviewCategory.Recycling;
                break;

            case ServiceTypes.enviroment:
                // radio station, record shop, observatory — all are
                // mechanical "environment" effectors regardless of name.
                yield return PreviewCategory.Environment;
                break;

            case ServiceTypes.apearance:
                yield return PreviewCategory.Appearance;
                break;

            case ServiceTypes.gambling:
                yield return PreviewCategory.Gambling;
                break;

            case ServiceTypes.stats:
                if (statsType == StatsType.hospital) yield return PreviewCategory.Healthcare;
                if (statsType == StatsType.gym) yield return PreviewCategory.Healthcare;
                if (statsType == StatsType.library) yield return PreviewCategory.Lore;
                if (statsType == StatsType.school) yield return PreviewCategory.Lore;
                break;

            case ServiceTypes.npcInteraction:
                switch (npcInteractionType)
                {
                    case NpcInteractionType.museum:
                        yield return PreviewCategory.Lore;
                        yield return PreviewCategory.Social;
                        break;
                    case NpcInteractionType.club:
                    case NpcInteractionType.spa:
                    case NpcInteractionType.bar:
                        yield return PreviewCategory.Social;
                        break;
                        // moneyTransfer, itemTransfer, combat → no badge.
                }
                break;
        }
    }

    private static bool IsFoodShop(ShopType shop) => shop switch
    {
        ShopType.Bakery => true,
        ShopType.Butcher => true,
        ShopType.Fishmonger => true,
        ShopType.fruitsMarket => true,
        ShopType.Grocery => true,
        ShopType.MarketFish => true,
        ShopType.MarketGroccery => true,
        ShopType.MarketMeat => true,
        ShopType.marketFruits => true,
        ShopType.supermarket => true,
        ShopType.sweets => true,
        _ => false
    };

    private static bool IsLoreShop(ShopType shop) => shop switch
    {
        ShopType.Bookstore => true,
        ShopType.artGallery => true,
        ShopType.esotericShop => true,   // design call — remove if not lore
        _ => false
    };

    private void OnValidate()
    {
        rank = Mathf.Clamp(rank, 0, 3);

        // Ensure accommodation tier is only set for accommodation buildings
        if (buildingType != BuildingType.Accommodation && accommodationTier != AccommodationTier.Free)
        {
            Debug.LogWarning($"Building {name} has accommodationTier set but is not an Accommodation type. Resetting to Free.");
            accommodationTier = AccommodationTier.Free;
        }

        // Ensure restaurant tier is only set for restaurant buildings
        if (buildingType != BuildingType.Restaurant && restaurantTier != RestaurantTier.OneStar)
        {
            Debug.LogWarning($"Building {name} has restaurantTier set but is not a Restaurant type. Resetting to OneStar.");
            restaurantTier = RestaurantTier.OneStar;
        }

        // Validate shop type
        if (buildingType != BuildingType.Shop && shopType != ShopType.None)
        {
            Debug.LogWarning($"Building {name} has shopType set but is not a Shop type. Resetting to None.");
            shopType = ShopType.None;
        }

        // Validate service type and subtypes
        if (buildingType != BuildingType.Service)
        {
            if (serviceType != ServiceTypes.None)
            {
                Debug.LogWarning($"Building {name} has serviceType set but is not a Service type. Resetting to None.");
                serviceType = ServiceTypes.None;
            }
            // Reset all service subtypes if not a service
            npcInteractionType = NpcInteractionType.None;
            visaSystemType = VisaSystemType.None;
            gamblingType = GamblingType.None;
            statsType = StatsType.None;
            appearanceType = AppearanceType.None;
            environmentType = EnvironmentType.None;
            recyclingType = RecyclingType.None;
        }
        else
        {
            // Validate service subtypes based on service type
            if (serviceType != ServiceTypes.npcInteraction && npcInteractionType != NpcInteractionType.None)
            {
                Debug.LogWarning($"Building {name} has npcInteractionType set but serviceType is {serviceType}. Resetting to None.");
                npcInteractionType = NpcInteractionType.None;
            }
            if (serviceType != ServiceTypes.visaSystem && visaSystemType != VisaSystemType.None)
            {
                Debug.LogWarning($"Building {name} has visaSystemType set but serviceType is {serviceType}. Resetting to None.");
                visaSystemType = VisaSystemType.None;
            }
            if (serviceType != ServiceTypes.gambling && gamblingType != GamblingType.None)
            {
                Debug.LogWarning($"Building {name} has gamblingType set but serviceType is {serviceType}. Resetting to None.");
                gamblingType = GamblingType.None;
            }
            if (serviceType != ServiceTypes.stats && statsType != StatsType.None)
            {
                Debug.LogWarning($"Building {name} has statsType set but serviceType is {serviceType}. Resetting to None.");
                statsType = StatsType.None;
            }
            if (serviceType != ServiceTypes.apearance && appearanceType != AppearanceType.None)
            {
                Debug.LogWarning($"Building {name} has appearanceType set but serviceType is {serviceType}. Resetting to None.");
                appearanceType = AppearanceType.None;
            }
            if (serviceType != ServiceTypes.enviroment && environmentType != EnvironmentType.None)
            {
                Debug.LogWarning($"Building {name} has environmentType set but serviceType is {serviceType}. Resetting to None.");
                environmentType = EnvironmentType.None;
            }
            if (serviceType != ServiceTypes.recycling && recyclingType != RecyclingType.None)
            {
                Debug.LogWarning($"Building {name} has recyclingType set but serviceType is {serviceType}. Resetting to None.");
                recyclingType = RecyclingType.None;
            }
        }

        // Validate tile size
        if (tileSize.x < 1) tileSize.x = 1;
        if (tileSize.y < 1) tileSize.y = 1;

        // Validate uniqueness tiers
        if (uniqueness == RarityTier.UniqueGlobal && buildingType != BuildingType.Landmark)
        {
            Debug.LogWarning($"Building {name} is UniqueGlobal but not a Landmark. Consider changing type or rarity.");
        }
    }

    // Helper to get appropriate tier string for display
    public string GetTierDisplayString()
    {
        switch (buildingType)
        {
            case BuildingType.Accommodation:
                return accommodationTier.ToString();
            case BuildingType.Restaurant:
                return restaurantTier.ToString();
            case BuildingType.Shop:
                return shopType.ToString();
            case BuildingType.Service:
                return serviceType.ToString();
            default:
                return "";
        }
    }

    // Helper to get specific subtype display string
    public string GetServiceSubtypeDisplayString()
    {
        if (buildingType != BuildingType.Service) return "";

        switch (serviceType)
        {
            case ServiceTypes.npcInteraction:
                return npcInteractionType.ToString();
            case ServiceTypes.visaSystem:
                return visaSystemType.ToString();
            case ServiceTypes.gambling:
                return gamblingType.ToString();
            case ServiceTypes.stats:
                return statsType.ToString();
            case ServiceTypes.apearance:
                return appearanceType.ToString();
            case ServiceTypes.enviroment:
                return environmentType.ToString();
            case ServiceTypes.recycling:
                return recyclingType.ToString();
            default:
                return "";
        }
    }

    // Helper to check if building fits a specific accommodation need
    public bool FitsAccommodationBudget(int playerWealth)
    {
        switch (accommodationTier)
        {
            case AccommodationTier.Free:
                return true;
            case AccommodationTier.Cheap:
                return playerWealth >= 2;
            case AccommodationTier.Expensive:
                return playerWealth >= 6;
            case AccommodationTier.Luxury:
                return playerWealth >= 8;
            default:
                return true;
        }
    }

    // Helper to check if restaurant matches player's culinary interest
    public bool FitsCulinaryPreference(int playerCookingSkill)
    {
        switch (restaurantTier)
        {
            case RestaurantTier.OneStar:
                return true;
            case RestaurantTier.TwoStar:
                return playerCookingSkill >= 3;
            case RestaurantTier.ThreeStar:
                return playerCookingSkill >= 6;
            default:
                return true;
        }
    }

    // Helper to check if service matches player's needs
    public bool IsMatchingService(ServiceTypes desiredService)
    {
        return buildingType == BuildingType.Service && serviceType == desiredService;
    }

    // Helper to check if service subtype matches
    public bool IsMatchingSubtype<T>(T desiredSubtype) where T : System.Enum
    {
        if (buildingType != BuildingType.Service) return false;

        return serviceType switch
        {
            ServiceTypes.npcInteraction when desiredSubtype is NpcInteractionType =>
                npcInteractionType.Equals(desiredSubtype),
            ServiceTypes.visaSystem when desiredSubtype is VisaSystemType =>
                visaSystemType.Equals(desiredSubtype),
            ServiceTypes.gambling when desiredSubtype is GamblingType =>
                gamblingType.Equals(desiredSubtype),
            ServiceTypes.stats when desiredSubtype is StatsType =>
                statsType.Equals(desiredSubtype),
            ServiceTypes.apearance when desiredSubtype is AppearanceType =>
                appearanceType.Equals(desiredSubtype),
            ServiceTypes.enviroment when desiredSubtype is EnvironmentType =>
                environmentType.Equals(desiredSubtype),
            ServiceTypes.recycling when desiredSubtype is RecyclingType =>
                recyclingType.Equals(desiredSubtype),
            _ => false
        };
    }
}

public partial class BuildingData
{
    [Header("Preview System")]
    [Tooltip("Preview interaction options for this building")]
    public List<PreviewAction> previewActions = new List<PreviewAction>();

    [Tooltip("Access requirements for this building")]
    public List<PreviewRequirement> previewRequirements = new List<PreviewRequirement>();

    [Tooltip("Time schedule for this building")]
    public PreviewSchedule previewSchedule;

    [Tooltip("Preview visual settings")]
    public PreviewVisuals previewVisuals;

    [Tooltip("If non-empty, overrides the derived category badges entirely. " +
             "Use for oddballs: a pharmacy with a reading corner, a fountain that sells water, etc.")]
    public PreviewCategory[] previewCategoryOverride;
}

[System.Serializable]
public class PreviewAction
{
    public string actionName;
    public string actionDescription;
    public Sprite actionIcon;

    [Tooltip("Which badge row slot this action lights up.")]
    public PreviewCategory category;
    public float timeRequired = 0f;
    public bool requiresItem;
    public UnityEngine.ScriptableObject requiredItem;
    public int requiredQuantity = 1;
    public bool requiresSkill;
    public Skill requiredSkill;
    public int requiredSkillLevel;
    public BodyPart.PartType requiredBodyPart;
    public bool bodyPartMustBeHealthy = true;
    public string executionMessage;
    public System.Action OnExecute; // Runtime delegate
}


[System.Serializable]
public class PreviewRequirement
{
    public enum RequirementType
    {
        Item,
        Skill,
        Charm,
        Clothing,
        BodyPart,
        Karma,
        Visa,
        TimeOfDay,
        DayIndexWeek,
        Season,
        Weather,
        Rank
    }

    public RequirementType type;
    public string description;
    public bool isOptional = false;

    // Item requirement (use ScriptableObject for all item types)
    public UnityEngine.ScriptableObject requiredItem;
    public int quantity = 1;

    // Skill requirement
    public Skill requiredSkill;
    public int minimumSkillLevel = 0;

    // Charm requirement
    public int minimumCharm = 0;
    public int maximumCharm = 999;

    // Clothing requirement
    public bool requiresAnyCloth = false;
    public bool requiresFullOutfit = false;
    public bool requiresClothingCategory = false;
    public ClothItem.ClothingType requiredClothingCategory = ClothItem.ClothingType.UpperBody;
    public bool mustBeFormal = false;

    // Body part requirement
    public BodyPart.PartType requiredBodyPart;

    // Karma requirement
    public int minimumKarma = -100;
    public int maximumKarma = 100;

    // Time requirements
    public DayTime availableStart;
    public DayTime availableEnd;
    public int[] availableDays;
    public Season[] availableSeasons;

    // Weather requirements
    public WeatherCondition[] allowedWeather;

    // Visa requirement
    public bool requiresVisa = false;
    public string regionCode;

    // Rank requirement (for restaurant tiers, accommodation tiers, etc.)
    public int minimumRank = 0;
}


[System.Serializable]
public class PreviewVisuals
{
    public Color previewColor = Color.white;
    public string previewTitleColor = "#FFFFFF";
    public bool showRankStars = true;
    public bool showTierBadge = true;
    public bool showEnvironmentTags = true;
    public bool showThemes = true;
}
