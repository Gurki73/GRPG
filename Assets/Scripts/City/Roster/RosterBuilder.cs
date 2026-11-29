using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public class BuildingRosterEntry
{
    public BuildingData building;
    public BuildingType buildingType;
}

[Serializable]
public class FillerRosterEntry
{
    public BiomFillerDefinition filler;
}

[Serializable]
public class EyeCandyRosterEntry
{
    // Theme-specific decorative objects.
    // We will add the actual EyeCandy asset reference
    // once we confirm its definition class.
}

[Serializable]
public class BuildingRoster
{
    public Vector2Int citySize;
    public Location location;

    // Functional buildings
    public List<BuildingRosterEntry> buildings =
        new List<BuildingRosterEntry>();

    // Theme-specific decorations
    public List<EyeCandyRosterEntry> eyeCandy =
        new List<EyeCandyRosterEntry>();

    // Biome-specific environmental fillers
    public List<FillerRosterEntry> biomeFillers =
        new List<FillerRosterEntry>();
}

public class RosterBuilder
{
    // Experimental tuning value.
    // Adjust after testing actual generated cities.
    public const float DefaultDensityMultiplier = 0.1f;

    private readonly ThemeProvider themeProvider;
    private readonly LocationResolver locationResolver;

    private readonly float densityMultiplier;

    public RosterBuilder(
        ThemeProvider themeProvider,
        LocationResolver locationResolver,
        float densityMultiplier = DefaultDensityMultiplier)
    {
        this.themeProvider = themeProvider;
        this.locationResolver = locationResolver;
        this.densityMultiplier = Mathf.Max(0f, densityMultiplier);
    }

    public BuildingRoster BuildRoster(
        Vector2Int citySize,
        Location location,
        Terrain biome,
        float treeRatio,
        int fillerCount,
        IReadOnlyList<BuildingData> candidates,
        IReadOnlyCollection<BuildingType> excludedTypes = null)
    {
        BuildingRoster roster = new BuildingRoster
        {
            citySize = citySize,
            location = location
        };

        // --------------------------------------------------
        // 1. Calculate target building count
        // --------------------------------------------------

        float targetDensity = themeProvider.GetTargetDensity(location);
        Theme cityTheme = themeProvider.GetTheme(location);

        int targetCount = Mathf.RoundToInt(
            citySize.x *
            citySize.y *
            targetDensity *
            densityMultiplier);

        // --------------------------------------------------
        // 2. Select at most one culturally and thematically suitable landmark.
        // --------------------------------------------------

        List<BuildingTypeWeight> weights =
            themeProvider.GetBuildingTypeWeights(
                location);

        var selectedAssets = new HashSet<BuildingData>();
        List<BuildingMatch> matches = null;
        if (candidates != null &&
            candidates.Count > 0 &&
            locationResolver != null &&
            weights.Count > 0)
        {
            matches = locationResolver.FindBuildingMatches(location, candidates);

            BuildingMatch landmarkMatch = matches.Find(
                match => match != null && match.type == BuildingType.Landmark);
            BuildingData landmark = SelectWeightedBuilding(
                landmarkMatch,
                cityTheme,
                selectedAssets);

            if (landmark != null)
            {
                selectedAssets.Add(landmark);
                roster.buildings.Add(new BuildingRosterEntry
                {
                    building = landmark,
                    buildingType = landmark.buildingType
                });
            }

            int remainingCount = Mathf.Max(
                0,
                targetCount - roster.buildings.Count);

            AddBuildings(
                roster,
                matches,
                weights,
                remainingCount,
                excludedTypes,
                cityTheme,
                selectedAssets);
        }

        // --------------------------------------------------
        // 4. Add biome-specific fillers (trees and rocks)
        // --------------------------------------------------

        List<BiomFillerDefinition> selectedFillers =
            BiomFillerProvider.GetFillers(
                biome,
                fillerCount,
                treeRatio);

        foreach (BiomFillerDefinition filler in selectedFillers)
        {
            if (filler == null)
                continue;

            roster.biomeFillers.Add(new FillerRosterEntry
            {
                filler = filler
            });
        }

        LogThemeSelection(
            location,
            cityTheme,
            biome,
            targetCount,
            candidates,
            matches,
            roster,
            selectedAssets);

        // --------------------------------------------------
        // 5. EyeCandy will be populated separately.
        //    It depends on the city's Theme, not its Biome.
        // --------------------------------------------------

        return roster;
    }

    private void AddBuildings(
        BuildingRoster roster,
        List<BuildingMatch> matches,
        List<BuildingTypeWeight> weights,
        int totalCount,
        IReadOnlyCollection<BuildingType> excludedTypes,
        Theme theme,
        HashSet<BuildingData> selectedAssets)
    {
        if (totalCount <= 0 || matches == null)
            return;

        var allocations = new List<CategoryAllocation>();
        float totalWeight = 0f;

        foreach (BuildingTypeWeight rule in weights)
        {
            if (rule == null || rule.weight <= 0f)
                continue;

            // Landmark is handled separately.
            if (rule.buildingType == BuildingType.Landmark)
                continue;

            if (IsExcluded(rule.buildingType, excludedTypes))
                continue;

            BuildingMatch match = matches.Find(
                m => m.type == rule.buildingType);

            if (match == null ||
                match.buildings == null ||
                !HasThemeCandidate(match, theme))
                continue;

            allocations.Add(new CategoryAllocation
            {
                buildingType = rule.buildingType,
                match = match,
                weight = rule.weight
            });
            totalWeight += rule.weight;
        }

        if (totalWeight <= 0f || allocations.Count == 0)
            return;

        int allocated = 0;
        foreach (CategoryAllocation allocation in allocations)
        {
            float exactCount = totalCount * (allocation.weight / totalWeight);
            allocation.count = Mathf.FloorToInt(exactCount);
            allocation.remainder = exactCount - allocation.count;
            allocated += allocation.count;
        }

        int remaining = totalCount - allocated;
        allocations.Sort(
            (a, b) => b.remainder.CompareTo(a.remainder));

        for (int i = 0; i < remaining && i < allocations.Count; i++)
            allocations[i].count++;

        EnsureThemedShopSlot(allocations, totalCount, theme);

        foreach (CategoryAllocation allocation in allocations)
        {
            for (int i = 0; i < allocation.count; i++)
            {
                bool requireThemeSpecificShop =
                    allocation.buildingType == BuildingType.Shop &&
                    i == 0 &&
                    HasThemeSpecificShopCandidate(allocation.match, theme);

                BuildingData selected =
                    SelectWeightedBuilding(
                        allocation.match,
                        theme,
                        selectedAssets,
                        requireThemeSpecificShop);

                if (selected == null)
                    continue;

                selectedAssets.Add(selected);
                roster.buildings.Add(new BuildingRosterEntry
                {
                    building = selected,
                    buildingType = selected.buildingType
                });
            }
        }
    }

    private static BuildingData SelectWeightedBuilding(
        BuildingMatch match,
        Theme theme,
        HashSet<BuildingData> selectedAssets,
        bool requireThemeSpecific = false)
    {
        if (match == null || match.buildings == null || match.buildings.Count == 0)
            return null;

        bool hasUnselectedCandidate = false;
        foreach (WeightedBuilding item in match.buildings)
        {
            if (IsEligibleForTheme(item, theme, requireThemeSpecific) &&
                !selectedAssets.Contains(item.building))
            {
                hasUnselectedCandidate = true;
                break;
            }
        }

        int totalWeight = 0;
        foreach (WeightedBuilding item in match.buildings)
        {
            if (!IsEligibleForTheme(item, theme, requireThemeSpecific))
                continue;
            if (hasUnselectedCandidate && selectedAssets.Contains(item.building))
                continue;

            totalWeight += item.weight;
        }

        if (totalWeight <= 0)
            return null;

        int roll = UnityEngine.Random.Range(0, totalWeight);
        foreach (WeightedBuilding item in match.buildings)
        {
            if (!IsEligibleForTheme(item, theme, requireThemeSpecific))
                continue;
            if (hasUnselectedCandidate && selectedAssets.Contains(item.building))
                continue;

            roll -= item.weight;

            if (roll < 0)
                return item.building;
        }

        return null;
    }

    private static bool IsEligibleForTheme(
        WeightedBuilding item,
        Theme theme,
        bool requireThemeSpecific = false)
    {
        if (item == null || item.building == null || item.weight <= 0)
            return false;

        if (requireThemeSpecific)
            return item.building.themes != null &&
                   item.building.themes.Contains(theme);

        if (item.building.themes != null && item.building.themes.Count > 0)
            return item.building.themes.Contains(theme);

        if (item.building.buildingType == BuildingType.Shop)
            return IsUniversalFoodShop(item.building.shopType);

        if (item.building.buildingType == BuildingType.Service)
            return false;

        return true;
    }

    private static bool IsUniversalFoodShop(ShopType shopType)
    {
        switch (shopType)
        {
            case ShopType.Bakery:
            case ShopType.Butcher:
            case ShopType.Fishmonger:
            case ShopType.fruitsMarket:
            case ShopType.Grocery:
            case ShopType.MarketFish:
            case ShopType.MarketGroccery:
            case ShopType.MarketMeat:
            case ShopType.marketFruits:
            case ShopType.supermarket:
            case ShopType.sweets:
                return true;
            default:
                return false;
        }
    }

    private static bool HasThemeSpecificShopCandidate(BuildingMatch match, Theme theme)
    {
        if (match == null || match.buildings == null)
            return false;

        foreach (WeightedBuilding item in match.buildings)
        {
            if (item != null && item.building != null && item.weight > 0 &&
                item.building.buildingType == BuildingType.Shop &&
                item.building.themes != null &&
                item.building.themes.Contains(theme))
            {
                return true;
            }
        }

        return false;
    }

    private static void EnsureThemedShopSlot(
        List<CategoryAllocation> allocations,
        int totalCount,
        Theme theme)
    {
        if (totalCount <= 0)
            return;

        CategoryAllocation shop = allocations.Find(
            allocation => allocation.buildingType == BuildingType.Shop &&
                          HasThemeSpecificShopCandidate(allocation.match, theme));
        if (shop == null || shop.count > 0)
            return;

        CategoryAllocation donor = null;
        foreach (CategoryAllocation allocation in allocations)
        {
            if (allocation == shop || allocation.count <= 0)
                continue;

            if (donor == null || allocation.count > donor.count)
                donor = allocation;
        }

        if (donor != null)
        {
            donor.count--;
            shop.count++;
        }
    }

    private static void LogThemeSelection(
        Location location,
        Theme theme,
        Terrain biome,
        int targetCount,
        IReadOnlyList<BuildingData> candidates,
        List<BuildingMatch> matches,
        BuildingRoster roster,
        HashSet<BuildingData> selectedAssets)
    {
        StringBuilder log = new StringBuilder();
        int candidateCount = candidates != null ? candidates.Count : 0;
        int cultureMatchCount = 0;
        int themeEligibleCount = 0;
        int selectedThemedShopCount = 0;

        if (roster != null && roster.buildings != null)
        {
            foreach (BuildingRosterEntry entry in roster.buildings)
            {
                if (entry?.building != null &&
                    entry.building.buildingType == BuildingType.Shop &&
                    entry.building.themes != null &&
                    entry.building.themes.Contains(theme))
                {
                    selectedThemedShopCount++;
                }
            }
        }

        log.AppendLine(
            $"[roster-theme] city={location?.name ?? "<null>"} theme={theme} biome={biome} " +
            $"targetBuildings={targetCount} candidates={candidateCount} " +
            $"selected={selectedAssets?.Count ?? 0} themedShopsSelected={selectedThemedShopCount}");

        if (candidates != null)
        {
            foreach (BuildingData building in candidates)
            {
                if (building == null)
                {
                    log.AppendLine("  candidate=<null> result=invalid-data");
                    continue;
                }

                bool selected = selectedAssets != null && selectedAssets.Contains(building);
                bool hasThemeTags = building.themes != null && building.themes.Count > 0;
                bool relevant = selected ||
                                hasThemeTags ||
                                building.buildingType == BuildingType.Shop ||
                                building.buildingType == BuildingType.Service;
                if (!relevant)
                    continue;

                int cultureWeight = GetCultureMatchWeight(matches, building);
                bool cultureMatched = cultureWeight > 0;
                if (cultureMatched) cultureMatchCount++;

                bool themeEligible = IsEligibleForTheme(
                    new WeightedBuilding { building = building, weight = cultureWeight },
                    theme);
                if (cultureMatched && themeEligible) themeEligibleCount++;

                string result;
                if (!cultureMatched)
                    result = "excluded:no-location-match";
                else if (!themeEligible)
                    result = "excluded:" + GetThemeExclusionReason(building, theme);
                else if (selected)
                    result = "selected";
                else
                    result = "eligible:not-selected-by-category-allocation";

                log.AppendLine(
                    $"  asset={building.name} buildingName={building.buildingName} " +
                    $"type={building.buildingType} " +
                    $"shopType={building.shopType} serviceType={building.serviceType} " +
                    $"serviceSubtype={building.GetServiceSubtypeDisplayString()} " +
                    $"themeTagged={hasThemeTags} " +
                    $"themes=[{FormatThemes(building.themes)}] cultureWeight={cultureWeight} " +
                    $"result={result}");
            }
        }

        log.Append($"[roster-theme] relevantCultureMatches={cultureMatchCount} " +
                   $"themeEligibleRelevant={themeEligibleCount}");
        Debug.Log(log.ToString());
    }

    private static int GetCultureMatchWeight(
        List<BuildingMatch> matches,
        BuildingData building)
    {
        if (matches == null || building == null)
            return 0;

        foreach (BuildingMatch match in matches)
        {
            if (match?.buildings == null)
                continue;

            foreach (WeightedBuilding item in match.buildings)
            {
                if (item != null && item.building == building)
                    return item.weight;
            }
        }

        return 0;
    }

    private static string GetThemeExclusionReason(BuildingData building, Theme theme)
    {
        if (building.themes != null && building.themes.Count > 0)
            return "theme-mismatch";

        if (building.buildingType == BuildingType.Shop)
            return $"untagged-nonfood-shop:{building.shopType}";

        if (building.buildingType == BuildingType.Service)
            return $"untagged-service:{building.GetServiceSubtypeDisplayString()}";

        return $"not-eligible-for-theme:{theme}";
    }

    private static string FormatThemes(List<Theme> themes)
    {
        if (themes == null || themes.Count == 0)
            return "<none>";

        StringBuilder result = new StringBuilder();
        for (int i = 0; i < themes.Count; i++)
        {
            if (i > 0) result.Append(",");
            result.Append(themes[i]);
        }
        return result.ToString();
    }

    private static bool HasThemeCandidate(BuildingMatch match, Theme theme)
    {
        foreach (WeightedBuilding item in match.buildings)
        {
            if (IsEligibleForTheme(item, theme))
                return true;
        }

        return false;
    }

    private static bool IsExcluded(
        BuildingType type,
        IReadOnlyCollection<BuildingType> excludedTypes)
    {
        if (excludedTypes == null)
            return false;

        foreach (BuildingType excludedType in excludedTypes)
        {
            if (excludedType == type)
                return true;
        }

        return false;
    }

    private class CategoryAllocation
    {
        public BuildingType buildingType;
        public BuildingMatch match;
        public float weight;
        public int count;
        public float remainder;
    }
}
