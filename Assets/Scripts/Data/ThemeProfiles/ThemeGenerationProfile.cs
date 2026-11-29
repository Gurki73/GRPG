
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(
    fileName = "ThemeProfile",
    menuName = "CityBuilder/Theme Generation Profile")]
public class ThemeGenerationProfile : ScriptableObject
{
    [Header("Theme")]
    [Tooltip("The existing theme this profile configures.")]
    public Theme theme;

    [Header("Building Category Weights")]
    [Tooltip("Relative preferences for building categories. A weight of 0 excludes that category.")]
    public List<BuildingTypeWeight> buildingTypeWeights = new();

    [Tooltip("Building categories that are completely forbidden.")]
    public BuildingType[] forbiddenBuildingTypes;

    [Header("Residential Price Weights")]
    [Tooltip("Uses the existing BuildingPriceTier. A weight of 0 excludes that tier.")]
    public List<ResidentialTierWeight> residentialTierWeights = new();

    [Header("Accommodation Tier Weights")]
    [Tooltip("A weight of 0 excludes that accommodation tier.")]
    public List<AccommodationTierWeight> accommodationTierWeights = new();

    [Header("Restaurant Tier Weights")]
    [Tooltip("A weight of 0 excludes that restaurant tier.")]
    public List<RestaurantTierWeight> restaurantTierWeights = new();

    [Header("Shop Type Weights")]
    [Tooltip("Relative preferences for existing ShopType values. A weight of 0 excludes that type.")]
    public List<ShopTypeWeight> shopTypeWeights = new();

    [Header("Service Type Weights")]
    [Tooltip("Relative preferences for existing ServiceTypes values. A weight of 0 excludes that type.")]
    public List<ServiceTypeWeight> serviceTypeWeights = new();

    [Header("City Density")]
    [FormerlySerializedAs("buildingDensity")]
    [Range(0f, 1f)]
    [Tooltip("Overall target density, separate from the spatial DensityMap.")]
    public float targetDensity = 0.5f;
}

[Serializable]
public class ResidentialTierWeight
{
    public BuildingPriceTier tier;
    [Min(0f)] public float weight = 1f;
}

[Serializable]
public class AccommodationTierWeight
{
    public AccommodationTier tier;
    [Min(0f)] public float weight = 1f;
}

[Serializable]
public class RestaurantTierWeight
{
    public RestaurantTier tier;
    [Min(0f)] public float weight = 1f;
}

[Serializable]
public class ShopTypeWeight
{
    public ShopType shopType;
    [Min(0f)] public float weight = 1f;
}

[Serializable]
public class ServiceTypeWeight
{
    public ServiceTypes serviceType;
    [Min(0f)] public float weight = 1f;
}
