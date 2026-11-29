using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class BuildingInstance
{
    // === TYPE ID (which building template) ===
    public string CollectionArrayName;  // "Homes", "Restaurant1Star", etc.
    public int ArrayIndex;              // Position in that array

    // === INSTANCE ID (which specific building in the city) ===
    public int InstanceNumber;          // 0, 1, 2... per city

    // === Composite Key ===
    public string FullInstanceID => $"{CityID}_{CollectionArrayName}_{ArrayIndex}_{InstanceNumber}";
    public string TypeID => $"{CollectionArrayName}_{ArrayIndex}";

    // === City Ownership ===
    public string CityID;

    // === Runtime State ===
    public Vector3Int OriginTile;
    public Vector2Int FootprintSize;
    public GameObject SpawnedGameObject;
    public bool IsDamaged;
    public bool IsOccupiedByEvent;
    public string CurrentEventOccupantID;
    public List<string> RuntimeInteractions;
    public List<Vector3Int> DoorTiles;

    // === Cached Reference to Template ===
    [NonSerialized] public BuildingData Data;  // Loaded at runtime

    public BuildingInstance(BuildingData data, string cityID, int instanceNumber, Vector3Int origin, Vector2Int size)
    {
        // Store type identification
        CollectionArrayName = data.collectionArrayName;
        ArrayIndex = data.arrayIndex;
        Data = data;

        // Store instance identification
        InstanceNumber = instanceNumber;
        CityID = cityID;

        // Store placement
        OriginTile = origin;
        FootprintSize = size;

        // Initialize state
        IsDamaged = false;
        IsOccupiedByEvent = false;
        RuntimeInteractions = new List<string>();
        DoorTiles = new List<Vector3Int>();
    }

    // Helper to get the template back (useful after load)
    public BuildingData GetTemplate(BuildingCollectionSO collectionSO)
    {
        if (Data != null) return Data;

        // Load from collection at runtime
        BuildingData[] array = GetArrayByTypeName(collectionSO);
        if (array != null && ArrayIndex >= 0 && ArrayIndex < array.Length)
        {
            Data = array[ArrayIndex];
        }

        return Data;
    }

    private BuildingData[] GetArrayByTypeName(BuildingCollectionSO collectionSO)
    {
        var data = collectionSO.data;
        switch (CollectionArrayName)
        {
            case "Landmark": return new[] { data.Landmark };
            case "Rare": return data.Rare;
            case "AccommodationFree": return data.AccommodationFree;
            case "AccommodationCheap": return data.AccommodationCheap;
            case "AccommodationExpensive": return data.AccommodationExpensive;
            case "AccommodationLuxury": return data.AccommodationLuxury;
            case "Restaurant1Star": return data.Restaurant1Star;
            case "Restaurant2Star": return data.Restaurant2Star;
            case "Restaurant3Star": return data.Restaurant3Star;
            case "Shops": return data.Shops;
            case "Services": return data.Services;
            case "Entertainment": return data.Entertainment;
            case "Homes": return data.Homes;
            case "Apartments": return data.Apartments;
            case "Industrial": return data.Industrial;
            case "Government": return data.Government;
            case "Educational": return data.Educational;
            case "Medical": return data.Medical;
            case "Fillers": return data.Fillers;
            case "Parks": return data.Parks;
            case "Transport": return data.Transport;
            default: return null;
        }
    }

    public List<string> GetPossibleInteractions()
    {
        if (RuntimeInteractions.Count > 0)
            return RuntimeInteractions;

        if (Data == null) return new List<string>();

        // Use Data's buildingType to determine default interactions
        return GetDefaultInteractionsFromType(Data.buildingType);
    }

    private List<string> GetDefaultInteractionsFromType(BuildingType type)
    {
        List<string> interactions = new List<string>();

        switch (type)
        {
            case BuildingType.Home:
                interactions.Add("Sleeping");
                interactions.Add("Cooking");
                break;
            case BuildingType.Accommodation:
                interactions.Add("Sleeping");
                interactions.Add("Rest");
                break;
            case BuildingType.Restaurant:
                interactions.Add("Eat");
                interactions.Add("Cooking");
                break;
            case BuildingType.Shop:
                interactions.Add("Shopping");
                break;
            case BuildingType.Landmark:
                interactions.Add("Watch");
                interactions.Add("Enter");
                break;
            default:
                if (Data != null && Data.hasInterior)
                    interactions.Add("Enter");
                break;
        }

        return interactions;
    }
}
