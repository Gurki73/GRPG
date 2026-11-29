using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Resolves building requirements into actual BuildingData assets.
///
/// Responsibilities:
/// - Filter buildings by cultural location using LocationResolver.
/// - Consider the city's theme when selecting buildings.
/// - Prefer different building subtypes before repeating them.
/// - Avoid selecting the exact same asset more than once,
///   unless there are not enough alternatives.
///
/// Does NOT:
/// - Decide how many buildings a city needs.
/// - Place or spawn buildings.
/// - Handle biome fillers.
/// - Modify BuildingData or its enums.
/// </summary>
public class CultureProvider
{
    private readonly LocationResolver _locationResolver;

    /// <summary>
    /// If enabled, buildings assigned to other themes can be used
    /// when no suitable buildings for the current theme are available.
    ///
    /// Default: false.
    /// </summary>
    public bool allowThemeFallback = false;

    public CultureProvider()
    {
        _locationResolver = new LocationResolver();
    }

    public CultureProvider(LocationResolver locationResolver)
    {
        _locationResolver = locationResolver != null
            ? locationResolver
            : new LocationResolver();
    }

    /// <summary>
    /// Resolves requested building categories into actual BuildingData assets.
    /// </summary>
    public List<BuildingData> ResolveBuildings(
        Location city,
        IReadOnlyList<BuildingData> availableBuildings,
        IReadOnlyList<BuildingRequirement> requirements)
    {
        var result = new List<BuildingData>();

        if (city == null ||
            availableBuildings == null ||
            requirements == null ||
            availableBuildings.Count == 0 ||
            requirements.Count == 0)
        {
            return result;
        }

        // First resolve culturally suitable buildings.
        List<BuildingMatch> matches =
            _locationResolver.FindBuildingMatches(city, availableBuildings);

        if (matches == null || matches.Count == 0)
            return result;

        Theme cityTheme = city.theme;

        // Track selected assets across the entire roster.
        var selectedAssets = new HashSet<BuildingData>();

        // Track subtype variety separately for each building category.
        var usedSubtypes =
            new Dictionary<BuildingType, HashSet<string>>();

        foreach (BuildingRequirement requirement in requirements)
        {
            if (requirement == null || requirement.desiredCount <= 0)
                continue;

            BuildingType category = requirement.category;

            // A city roster must never receive multiple landmarks
            // from a single requirement.
            int requestedCount = requirement.desiredCount;

            if (category == BuildingType.Landmark)
                requestedCount = Mathf.Min(requestedCount, 1);

            BuildingMatch match = FindMatch(matches, category);

            if (match == null || match.buildings == null)
                continue;

            if (!usedSubtypes.ContainsKey(category))
            {
                usedSubtypes.Add(
                    category,
                    new HashSet<string>());
            }

            HashSet<string> categorySubtypes = usedSubtypes[category];

            // Build the eligible selection pool.
            List<SelectionCandidate> candidates =
                BuildSelectionPool(
                    match.buildings,
                    cityTheme,
                    requirement);

            if (candidates.Count == 0)
                continue;

            for (int i = 0; i < requestedCount; i++)
            {
                SelectionCandidate selected = PickCandidate(
                    candidates,
                    selectedAssets,
                    categorySubtypes);

                if (selected == null)
                    break;

                result.Add(selected.building);

                selectedAssets.Add(selected.building);

                categorySubtypes.Add(
                    GetSubtypeKey(selected.building));
            }
        }

        return result;
    }

    private BuildingMatch FindMatch(
        List<BuildingMatch> matches,
        BuildingType category)
    {
        foreach (BuildingMatch match in matches)
        {
            if (match != null && match.type == category)
                return match;
        }

        return null;
    }

    private List<SelectionCandidate> BuildSelectionPool(
        List<WeightedBuilding> buildings,
        Theme cityTheme,
        BuildingRequirement requirement)
    {
        var preferred = new List<SelectionCandidate>();
        var fallback = new List<SelectionCandidate>();

        foreach (WeightedBuilding weighted in buildings)
        {
            if (weighted == null ||
                weighted.building == null ||
                weighted.weight <= 0)
            {
                continue;
            }

            BuildingData building = weighted.building;

            // Optional rarity restriction.
            if (requirement.maximumRarity.HasValue &&
                (int)building.uniqueness >
                (int)requirement.maximumRarity.Value)
            {
                continue;
            }

            float themeWeight = GetThemeWeight(
                building,
                cityTheme);

            if (themeWeight <= 0f)
                continue;

            float requirementWeight =
                requirement.weight > 0f
                    ? requirement.weight
                    : 1f;

            float finalWeight =
                weighted.weight *
                themeWeight *
                requirementWeight;

            var candidate = new SelectionCandidate
            {
                building = building,
                weight = finalWeight
            };

            if (IsThemeCompatible(building, cityTheme))
                preferred.Add(candidate);
            else
                fallback.Add(candidate);
        }

        // Prefer matching-theme and universal buildings.
        if (preferred.Count > 0)
        {
            if (allowThemeFallback)
                preferred.AddRange(fallback);

            return preferred;
        }

        // Only use other-theme buildings if explicitly enabled.
        if (allowThemeFallback)
            return fallback;

        return preferred;
    }

    private bool IsThemeCompatible(
        BuildingData building,
        Theme cityTheme)
    {
        // No assigned themes means universally available.
        if (building.themes == null || building.themes.Count == 0)
            return true;

        return building.themes.Contains(cityTheme);
    }

    private float GetThemeWeight(
        BuildingData building,
        Theme cityTheme)
    {
        // Universal buildings remain available in every city.
        if (building.themes == null || building.themes.Count == 0)
            return 1f;

        // Buildings explicitly assigned to this theme get priority.
        if (building.themes.Contains(cityTheme))
            return 2f;

        // Other themes are optional fallback candidates.
        return allowThemeFallback ? 0.25f : 0f;
    }

    private SelectionCandidate PickCandidate(
        List<SelectionCandidate> candidates,
        HashSet<BuildingData> selectedAssets,
        HashSet<string> usedSubtypes)
    {
        var diversePool = new List<SelectionCandidate>();
        var unusedAssetPool = new List<SelectionCandidate>();

        foreach (SelectionCandidate candidate in candidates)
        {
            if (candidate == null || candidate.building == null)
                continue;

            bool assetAlreadyUsed =
                selectedAssets.Contains(candidate.building);

            bool subtypeAlreadyUsed =
                usedSubtypes.Contains(
                    GetSubtypeKey(candidate.building));

            if (!assetAlreadyUsed && !subtypeAlreadyUsed)
            {
                diversePool.Add(candidate);
            }
            else if (!assetAlreadyUsed)
            {
                unusedAssetPool.Add(candidate);
            }
        }

        // First priority: new subtype and new asset.
        if (diversePool.Count > 0)
            return PickWeighted(diversePool);

        // Second priority: new asset, even if its subtype repeats.
        if (unusedAssetPool.Count > 0)
            return PickWeighted(unusedAssetPool);

        // Last resort: repeat an asset if the pool is exhausted.
        return PickWeighted(candidates);
    }

    private SelectionCandidate PickWeighted(
        List<SelectionCandidate> candidates)
    {
        if (candidates == null || candidates.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (SelectionCandidate candidate in candidates)
        {
            if (candidate != null && candidate.weight > 0f)
                totalWeight += candidate.weight;
        }

        if (totalWeight <= 0f)
            return candidates[Random.Range(0, candidates.Count)];

        float randomValue = Random.Range(0f, totalWeight);

        foreach (SelectionCandidate candidate in candidates)
        {
            if (candidate == null || candidate.weight <= 0f)
                continue;

            randomValue -= candidate.weight;

            if (randomValue <= 0f)
                return candidate;
        }

        return candidates[candidates.Count - 1];
    }

    /// <summary>
    /// Identifies a functional subtype for variety selection.
    /// This is intentionally simple and can be extended when
    /// actual generation results reveal a need.
    /// </summary>
    private string GetSubtypeKey(BuildingData building)
    {
        switch (building.buildingType)
        {
            case BuildingType.Shop:
                return building.shopType != ShopType.None
                    ? "Shop:" + building.shopType
                    : GetFallbackKey(building);

            case BuildingType.Restaurant:
                return "Restaurant:" + building.restaurantTier;

            case BuildingType.Accommodation:
                return "Accommodation:" + building.accommodationTier;

            case BuildingType.Service:
                return "Service:" +
                       building.serviceType + ":" +
                       building.npcInteractionType + ":" +
                       building.visaSystemType + ":" +
                       building.gamblingType + ":" +
                       building.statsType + ":" +
                       building.appearanceType + ":" +
                       building.environmentType + ":" +
                       building.recyclingType;

            default:
                return GetFallbackKey(building);
        }
    }

    private string GetFallbackKey(BuildingData building)
    {
        if (!string.IsNullOrEmpty(building.buildingName))
            return building.buildingType + ":" + building.buildingName;

        return building.buildingType + ":" + building.GetInstanceID();
    }

    private class SelectionCandidate
    {
        public BuildingData building;
        public float weight;
    }
}