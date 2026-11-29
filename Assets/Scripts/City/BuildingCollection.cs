using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Unity.VisualScripting;
using System;




[CreateAssetMenu(menuName = "CityBuilder/Building Collection", fileName = "BuildingCollection")]
public class BuildingCollectionSO : ScriptableObject
{
    public BuildingCollection data;

    // Optional: Add validation to ensure data is never null
    private void OnEnable()
    {
        if (data == null)
        {
            data = new BuildingCollection();
        }
    }

    // Helper method to get all buildings for debugging
    public int GetTotalBuildingCount()
    {
        int count = 0;
        if (data.Landmark != null) count++;
        if (data.Rare != null) count += data.Rare.Length;
        if (data.AccommodationFree != null) count += data.AccommodationFree.Length;
        if (data.AccommodationCheap != null) count += data.AccommodationCheap.Length;
        if (data.AccommodationExpensive != null) count += data.AccommodationExpensive.Length;
        if (data.AccommodationLuxury != null) count += data.AccommodationLuxury.Length;
        if (data.Restaurant1Star != null) count += data.Restaurant1Star.Length;
        if (data.Restaurant2Star != null) count += data.Restaurant2Star.Length;
        if (data.Restaurant3Star != null) count += data.Restaurant3Star.Length;
        if (data.Shops != null) count += data.Shops.Length;
        if (data.Homes != null) count += data.Homes.Length;
        if (data.Fillers != null) count += data.Fillers.Length;
        return count;
    }
}

[System.Serializable]
public class BuildingCollection
{
    [Header("Exit Building Prefabs")]
    public GameObject BorderControlNorthPrefab;
    public GameObject BorderControlSouthPrefab;
    public GameObject BorderControlEastPrefab;
    public GameObject BorderControlWestPrefab;

    [Header("Harbour Prefabs (Random Selection)")]
    public GameObject[] HarbourPrefabs;

    [Header("Airport Prefabs")]
    public GameObject AirportPrefab;

    [Header("Special Buildings")]
    public BuildingData Landmark;
    public BuildingData[] Rare;

    [Header("Accommodations")]
    public BuildingData[] AccommodationFree;
    public BuildingData[] AccommodationCheap;
    public BuildingData[] AccommodationExpensive;
    public BuildingData[] AccommodationLuxury;

    [Header("Restaurants")]
    public BuildingData[] Restaurant1Star;
    public BuildingData[] Restaurant2Star;
    public BuildingData[] Restaurant3Star;

    [Header("Commerce")]
    public BuildingData[] Shops;
    public BuildingData[] Services;      // Banks, post offices, etc.
    public BuildingData[] Entertainment; // Theaters, arcades

    [Header("Residential")]
    public BuildingData[] Homes;
    public BuildingData[] Apartments;    // Higher density housing

    [Header("Industrial")]
    public BuildingData[] Industrial;    // Factories, warehouses

    [Header("Civic")]
    public BuildingData[] Government;    // City hall, police
    public BuildingData[] Educational;   // Schools, libraries
    public BuildingData[] Medical;       // Hospitals, clinics

    [Header("Decorative")]
    public BuildingData[] Fillers;       // Trees, rocks, deco
    public BuildingData[] Parks;         // Plazas, gardens

    [Header("Transport")]
    public BuildingData[] Transport;     // Parking, bus stops

    public bool hasCharmRequirement = false;
    public int minimumCharm = 0;
    public int maximumCharm = 0;

}

