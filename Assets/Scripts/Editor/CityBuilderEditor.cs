using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CityBuilder))]
public class CityBuilderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CityBuilder cityBuilder = (CityBuilder)target;

        if (cityBuilder.buildingCollection == null)
        {
            EditorGUILayout.HelpBox(
                "Building Collection is not assigned! Create one via Assets/Create/CityBuilder/Building Collection",
                MessageType.Error
            );

            if (GUILayout.Button("Create New Building Collection"))
            {
                BuildingCollectionSO asset = ScriptableObject.CreateInstance<BuildingCollectionSO>();
                asset.data = new BuildingCollection();

                string path = EditorUtility.SaveFilePanelInProject(
                    "Save Building Collection",
                    "BuildingCollection",
                    "asset",
                    "Please enter a file name to save the building collection"
                );

                if (!string.IsNullOrEmpty(path))
                {
                    AssetDatabase.CreateAsset(asset, path);
                    AssetDatabase.SaveAssets();
                    cityBuilder.buildingCollection = asset;
                    EditorUtility.SetDirty(cityBuilder);
                }
            }
        }
        else if (cityBuilder.buildingCollection.data == null)
        {
            EditorGUILayout.HelpBox(
                "BuildingCollection.data is null! Recreate the asset.",
                MessageType.Error
            );
        }
        else
        {
            int totalBuildings = cityBuilder.buildingCollection.GetTotalBuildingCount();
            EditorGUILayout.HelpBox(
                $"Total buildings in collection: {totalBuildings}",
                MessageType.Info
            );
        }
    }
}