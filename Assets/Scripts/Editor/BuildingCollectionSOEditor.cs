using UnityEngine;
using UnityEditor;

public class BuildingCollectionSOEditor
{
    [MenuItem("Assets/Create/CityBuilder/Building Collection Asset")]
    public static void CreateBuildingCollectionAsset()
    {
        BuildingCollectionSO asset = ScriptableObject.CreateInstance<BuildingCollectionSO>();

        // Initialize with empty data
        asset.data = new BuildingCollection();

        string path = AssetDatabase.GenerateUniqueAssetPath("Assets/BuildingCollection.asset");
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;

        Debug.Log($"Created BuildingCollectionSO at {path}");
    }
}