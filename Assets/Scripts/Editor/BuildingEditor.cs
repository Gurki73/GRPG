using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.AI;
using System.Collections.Generic;

[CustomEditor(typeof(Building))]
public class BuildingEditor : Editor
{
    private string[] publicServiceTypes = { "police", "firestation", "hospital", "school", "recycle" };
    private string[] trafficTypes = { "harbor", "airport", "bridge", "station" };
    private string[] industrialTypes = { "factory", "warehouse", "powerPlant", "infrastructure" };
    private string[] residentialTypes = { "home", "apartment", "condo", "mansion", "ruin", "trailer", "tent" };
    private string[] commercialTypes = { "restaurant", "shop", "farm", "office", "bank" };
    private string[] leisureTypes = { "park", "playground", "cinema", "sport", "funfair" };
    private string[] specialTypes = { "monument", "landmark", "uniqueStructure", "portal" };

    private int selectedIndex; // Tracks the current index for dropdowns
    private int selectedContinentIndex; // Tracks continent selection
    private int[] selectedRegionIndexes = new int[7]; // Tracks region selection for each continent

    private Location[] conti;
    private Location[] contiNorth;
    private Location[] contiSouth;
    private Location[] contiEurope;
    private Location[] contiAfrica;
    private Location[] contiAsia;
    private Location[] contiOceania;

    private string[] contiNames;
    private string[] northNames;
    private string[] southNames;
    private string[] europeNames;
    private string[] africaNames;
    private string[] asiaNames;
    private string[] oceaniaNames;

    public void OnEnable()
    {
        conti = new Location[7];
        conti[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/World.asset");
        conti[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/NorthAmerica.asset");
        conti[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/SouthAmerica.asset");
        conti[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Europe.asset");
        conti[4] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Africa.asset");
        conti[5] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Asia.asset");
        conti[6] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Continent/Oceania.asset");
        contiNames = new string[] { "world", "northamerica", "southamerica", "europe", "africa", "asia", "oceania" };

        contiNorth = new Location[4];
        contiNorth[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/NorthAmerica/Region_Carebean.asset");
        contiNorth[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/NorthAmerica/Region_Greenland.asset");
        contiNorth[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/NorthAmerica/Region_USA.asset");
        contiNorth[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/NorthAmerica/Region_MiddleAmerica.asset");
        northNames = new string[] { "carebean", "greenland", "usa", "middleamerica" };

        contiSouth = new Location[4];
        contiSouth[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/SouthAmerica/Region_Amazonia.asset");
        contiSouth[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/SouthAmerica/Region_Anden.asset");
        contiSouth[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/SouthAmerica/Region_Orrinoco.asset");
        contiSouth[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/SouthAmerica/Region_Patagonia.asset");
        southNames = new string[] { "amazonia", "anden", "orrinoco", "patagonia" };

        contiEurope = new Location[7];
        contiEurope[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_Caspian.asset");
        contiEurope[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_CentralEurope.asset");
        contiEurope[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_EastEurope.asset");
        contiEurope[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_GreatBritain.asset");
        contiEurope[4] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_Scandinavia.asset");
        contiEurope[5] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_SouthEurope.asset");
        contiEurope[6] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Europe/Region_WestEurope.asset");
        europeNames = new string[] { "caspian", "central", "east", "uk", "scandinavia", "south", "west" };

        contiAfrica = new Location[6];
        contiAfrica[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_CentralAfrica.asset");
        contiAfrica[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_EastAfrica.asset");
        contiAfrica[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_Madagascar.asset");
        contiAfrica[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_NorthAfrica.asset");
        contiAfrica[4] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_SouthAfrica.asset");
        contiAfrica[5] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Africa/Region_WestAfrica.asset");
        africaNames = new string[] { "central", "east", "madagascar", "north", "south", "west" };

        contiAsia = new Location[5];
        contiAsia[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Asia/Region_Caucasus.asset");
        contiAsia[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Asia/Region_EastAsia.asset");
        contiAsia[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Asia/Region_IndianPeninsula.asset");
        contiAsia[3] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Asia/Region_IndoChina.asset");
        contiAsia[4] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Asia/Region_NearEast.asset");
        asiaNames = new string[] { "caucasus", "east", "indian", "indochina", "near east" };

        contiOceania = new Location[3];
        contiOceania[0] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Oceania/Region_Australia.asset");
        contiOceania[1] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Oceania/Region_Melanesia.asset");
        contiOceania[2] = AssetDatabase.LoadAssetAtPath<Location>("Assets/Scripts/UI/Locations/Region/Oceania/Region_TropicalIslands.asset");
        oceaniaNames = new string[] { "australia", "melanesia", "tropical islands" };
    }

    public override void OnInspectorGUI()
    {
        Building building = (Building)target;

        building.img = (Sprite)EditorGUILayout.ObjectField("Building Sprite", building.img, typeof(Sprite), false);
        building.isInWork = EditorGUILayout.Toggle("Is In Work", building.isInWork);
        GUILayout.Space(20);
        if (building.isInWork)
        {
            building.mainType = (Building.BuildingType)EditorGUILayout.EnumPopup("Main Type", building.mainType);

            switch (building.mainType)
            {
                case Building.BuildingType.commercial:
                    selectedIndex = GetSelectedIndex(building.subType, commercialTypes);
                    selectedIndex = EditorGUILayout.Popup("Commercial Type", selectedIndex, commercialTypes);
                    building.subType = commercialTypes[selectedIndex];
                    break;
                case Building.BuildingType.industrial:
                    selectedIndex = GetSelectedIndex(building.subType, industrialTypes);
                    selectedIndex = EditorGUILayout.Popup("Industrial Type", selectedIndex, industrialTypes);
                    building.subType = industrialTypes[selectedIndex];
                    break;
                case Building.BuildingType.publicService:
                    selectedIndex = GetSelectedIndex(building.subType, publicServiceTypes);
                    selectedIndex = EditorGUILayout.Popup("Public Service Type", selectedIndex, publicServiceTypes);
                    building.subType = publicServiceTypes[selectedIndex];
                    break;
                case Building.BuildingType.residential:
                    selectedIndex = GetSelectedIndex(building.subType, residentialTypes);
                    selectedIndex = EditorGUILayout.Popup("Residential Type", selectedIndex, residentialTypes);
                    building.subType = residentialTypes[selectedIndex];
                    break;
                case Building.BuildingType.special:
                    selectedIndex = GetSelectedIndex(building.subType, specialTypes);
                    selectedIndex = EditorGUILayout.Popup("Special Type", selectedIndex, specialTypes);
                    building.subType = specialTypes[selectedIndex];
                    break;
                case Building.BuildingType.traffic:
                    selectedIndex = GetSelectedIndex(building.subType, trafficTypes);
                    selectedIndex = EditorGUILayout.Popup("Traffic Type", selectedIndex, trafficTypes);
                    building.subType = trafficTypes[selectedIndex];
                    break;
            }
            if (building.mainType == Building.BuildingType.commercial)
            {
                if (building.subType == "restaurant")
                {
                    DrawEnumArray<Building.RestaurantType>("Restaurant Types", ref building.restaurantTypes);
                }
                else if (building.subType == "shop")
                {
                    DrawEnumArray<Building.ShopType>("Shop Types", ref building.shopTypes);
                }
            }
            GUILayout.Space(20);
            selectedContinentIndex = EditorGUILayout.Popup("Continent", selectedContinentIndex, contiNames);
            building.location = conti[selectedContinentIndex];

            // Display region options based on the continent selected
            switch (selectedContinentIndex)
            {
                case 1: // North America
                    selectedRegionIndexes[1] = EditorGUILayout.Popup("Region", selectedRegionIndexes[1], northNames);
                    building.location = contiNorth[selectedRegionIndexes[1]];
                    break;
                case 2: // South America
                    selectedRegionIndexes[2] = EditorGUILayout.Popup("Region", selectedRegionIndexes[2], southNames);
                    building.location = contiSouth[selectedRegionIndexes[2]];
                    break;
                case 3: // Europe
                    selectedRegionIndexes[3] = EditorGUILayout.Popup("Region", selectedRegionIndexes[3], europeNames);
                    building.location = contiEurope[selectedRegionIndexes[3]];
                    break;
                case 4: // Africa
                    selectedRegionIndexes[4] = EditorGUILayout.Popup("Region", selectedRegionIndexes[4], africaNames);
                    building.location = contiAfrica[selectedRegionIndexes[4]];
                    break;
                case 5: // Asia
                    selectedRegionIndexes[5] = EditorGUILayout.Popup("Region", selectedRegionIndexes[5], asiaNames);
                    building.location = contiAsia[selectedRegionIndexes[5]];
                    break;
                case 6: // Oceania
                    selectedRegionIndexes[6] = EditorGUILayout.Popup("Region", selectedRegionIndexes[6], oceaniaNames);
                    building.location = contiOceania[selectedRegionIndexes[6]];
                    break;
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(building);
            }
        }
    }

    // Helper function to get the index of the currently selected subType string
    private int GetSelectedIndex(string subType, string[] types)
    {
        for (int i = 0; i < types.Length; i++)
        {
            if (types[i] == subType)
                return i;
        }
        return 0; // Default to the first item if no match is found
    }
    // Generic method to draw an array of enums in the inspector
    private void DrawEnumArray<T>(string label, ref T[] array) where T : System.Enum
    {
        // Display the size of the array
        int size = array != null ? array.Length : 0;
        size = EditorGUILayout.IntField(label + " Count", size);

        // Resize array if needed
        if (array == null || array.Length != size)
        {
            System.Array.Resize(ref array, size);
        }

        // Draw each enum popup in the array
        for (int i = 0; i < size; i++)
        {
            array[i] = (T)EditorGUILayout.EnumPopup($"{label} {i + 1}", array[i]);
        }
    }

    // Add to BuildingDataEditor.cs
    // Bulk preview data generator

    private void GeneratePreviewDataForAllBuildings()
    {
        int updatedCount = 0;

        // Find and load all BuildingData assets in the project
        List<BuildingData> allBuildings = new List<BuildingData>();
        string[] guids = AssetDatabase.FindAssets("t:BuildingData");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            BuildingData bd = AssetDatabase.LoadAssetAtPath<BuildingData>(path);
            if (bd != null)
                allBuildings.Add(bd);
        }

        if (allBuildings.Count == 0)
        {
            Debug.Log("No BuildingData assets found in the project.");
            return;
        }

        foreach (BuildingData building in allBuildings)
        {
            bool needsUpdate = false;

            // Generate preview actions based on building type
            if (building.previewActions == null || building.previewActions.Count == 0)
            {
                building.previewActions = GetDefaultPreviewActions(building);
                needsUpdate = true;
            }

            // Generate preview requirements based on building type and properties
            if (building.previewRequirements == null || building.previewRequirements.Count == 0)
            {
                building.previewRequirements = GetDefaultPreviewRequirements(building);
                needsUpdate = true;
            }

            if (needsUpdate)
            {
                EditorUtility.SetDirty(building);
                updatedCount++;
            }
        }

        if (updatedCount > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log($"Generated preview data for {updatedCount} buildings");
        }
        else
        {
            Debug.Log("All buildings already have preview data");
        }
    }

    private List<PreviewAction> GetDefaultPreviewActions(BuildingData building)
    {
        List<PreviewAction> actions = new List<PreviewAction>();

        switch (building.buildingType)
        {
            case BuildingType.Home:
                actions.Add(new PreviewAction { actionName = "Rest", actionDescription = "Recover health", timeRequired = 8f });
                actions.Add(new PreviewAction { actionName = "Cook", actionDescription = "Prepare a meal", timeRequired = 1f });
                break;

            case BuildingType.Accommodation:
                switch (building.accommodationTier)
                {
                    case AccommodationTier.Free:
                        actions.Add(new PreviewAction { actionName = "Shelter", actionDescription = "Basic shelter", timeRequired = 8f });
                        break;
                    case AccommodationTier.Cheap:
                        actions.Add(new PreviewAction { actionName = "Sleep", actionDescription = "Rest and recover", timeRequired = 8f });
                        break;
                    case AccommodationTier.Expensive:
                        actions.Add(new PreviewAction { actionName = "Luxury Stay", actionDescription = "Full recovery + buff", timeRequired = 8f });
                        break;
                    case AccommodationTier.Luxury:
                        actions.Add(new PreviewAction { actionName = "Royal Treatment", actionDescription = "Max recovery + permanent buff", timeRequired = 8f });
                        break;
                }
                break;

            case BuildingType.Restaurant:
                actions.Add(new PreviewAction { actionName = "Dine", actionDescription = "Enjoy a meal", timeRequired = 1f });
                if (building.restaurantTier >= RestaurantTier.TwoStar)
                {
                    actions.Add(new PreviewAction { actionName = "Chef's Table", actionDescription = "Learn cooking secrets", timeRequired = 2f });
                }
                break;

            case BuildingType.Shop:
                actions.Add(new PreviewAction { actionName = "Shop", actionDescription = "Browse goods", timeRequired = 0.5f });
                break;

            case BuildingType.Landmark:
                actions.Add(new PreviewAction { actionName = "Visit", actionDescription = "Explore landmark", timeRequired = 1f });
                actions.Add(new PreviewAction { actionName = "Photograph", actionDescription = "Take a photo", timeRequired = 0.5f });
                break;

            case BuildingType.Service:
                actions.Add(new PreviewAction { actionName = "Use Service", actionDescription = "Access building services", timeRequired = 0.5f });
                break;

            case BuildingType.Exit:
                actions.Add(new PreviewAction { actionName = "Travel", actionDescription = "Travel to new location", timeRequired = 0f });
                break;
        }

        return actions;
    }

    private List<PreviewRequirement> GetDefaultPreviewRequirements(BuildingData building)
    {
        List<PreviewRequirement> requirements = new List<PreviewRequirement>();

        // Add requirements based on building type and properties
        switch (building.buildingType)
        {
            case BuildingType.Accommodation:
                if (building.accommodationTier == AccommodationTier.Luxury)
                {
                    requirements.Add(new PreviewRequirement
                    {
                        type = PreviewRequirement.RequirementType.Charm,
                        description = "Need high charm for luxury accommodation",
                        minimumCharm = 7
                    });
                }
                break;

            case BuildingType.Restaurant:
                if (building.restaurantTier == RestaurantTier.ThreeStar)
                {
                    requirements.Add(new PreviewRequirement
                    {
                        type = PreviewRequirement.RequirementType.Clothing,
                        description = "Formal attire required",
                        requiresFullOutfit = true,
                        mustBeFormal = true
                    });
                }
                break;

            case BuildingType.Landmark:
                requirements.Add(new PreviewRequirement
                {
                    type = PreviewRequirement.RequirementType.TimeOfDay,
                    description = "Open during daylight hours",
                    availableStart = DayTime.Morning,
                    availableEnd = DayTime.Evening
                });
                break;
        }

        // Add visa requirements based on cultures
        foreach (var culture in building.cultures)
        {
            if (culture != null)
            {
                // If building is in a different region, requires visa
                requirements.Add(new PreviewRequirement
                {
                    type = PreviewRequirement.RequirementType.Visa,
                    description = $"Valid {culture.name} visa required",
                    requiresVisa = true,
                    regionCode = culture.name
                });
            }
        }

        return requirements;
    }

}
