#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class BuildingDataIndexer : EditorWindow
{
    [MenuItem("Tools/Building System/Refresh All Building Indexes")]
    public static void RefreshAllIndexes()
    {
        string[] guids = AssetDatabase.FindAssets("t:BuildingCollection");
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            BuildingCollectionSO collectionSO = AssetDatabase.LoadAssetAtPath<BuildingCollectionSO>(path);
            if (collectionSO != null && collectionSO.data != null)
            {
                IndexBuildingCollection(collectionSO.data);
                EditorUtility.SetDirty(collectionSO);
            }
        }
        
        AssetDatabase.SaveAssets();
        Debug.Log("All building indexes refreshed");
    }
    
    private static void IndexBuildingCollection(BuildingCollection collection)
    {
        // Helper to index an array
        void IndexArray(BuildingData[] array, string arrayName)
        {
            if (array == null) return;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] != null)
                {
                    array[i].collectionArrayName = arrayName;
                    array[i].arrayIndex = i;
                    EditorUtility.SetDirty(array[i]);
                }
            }
        }
        
        // Index all arrays
        IndexArray(new[] { collection.Landmark }, "Landmark");
        IndexArray(collection.Rare, "Rare");
        IndexArray(collection.AccommodationFree, "AccommodationFree");
        IndexArray(collection.AccommodationCheap, "AccommodationCheap");
        IndexArray(collection.AccommodationExpensive, "AccommodationExpensive");
        IndexArray(collection.AccommodationLuxury, "AccommodationLuxury");
        IndexArray(collection.Restaurant1Star, "Restaurant1Star");
        IndexArray(collection.Restaurant2Star, "Restaurant2Star");
        IndexArray(collection.Restaurant3Star, "Restaurant3Star");
        IndexArray(collection.Shops, "Shops");
        IndexArray(collection.Services, "Services");
        IndexArray(collection.Entertainment, "Entertainment");
        IndexArray(collection.Homes, "Homes");
        IndexArray(collection.Apartments, "Apartments");
        IndexArray(collection.Industrial, "Industrial");
        IndexArray(collection.Government, "Government");
        IndexArray(collection.Educational, "Educational");
        IndexArray(collection.Medical, "Medical");
        IndexArray(collection.Fillers, "Fillers");
        IndexArray(collection.Parks, "Parks");
        IndexArray(collection.Transport, "Transport");
    }
}
#endif