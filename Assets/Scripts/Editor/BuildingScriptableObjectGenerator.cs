using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

public class BuildingScriptableObjectGenerator : EditorWindow
{
    private string spriteFolderPath = "Assets/Sprites/Buildings";
    private string scriptableObjectFolderPath = "Assets/ScriptableObjects/Buildings";

    [MenuItem("Tools/AutoBuilder/Building")]
    public static void ShowWindow()
    {
        GetWindow<BuildingScriptableObjectGenerator>("Building ScriptableObject Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Generate Building ScriptableObjects", EditorStyles.boldLabel);
        spriteFolderPath = EditorGUILayout.TextField("Sprite Folder Path:", spriteFolderPath);
        scriptableObjectFolderPath = EditorGUILayout.TextField("ScriptableObject Folder Path:", scriptableObjectFolderPath);

        if (GUILayout.Button("Generate/Update ScriptableObjects"))
        {
            GenerateScriptableObjects();
        }
    }

    void GenerateScriptableObjects()
    {
        string locationAssetPath = "Assets/Scripts/UI/Locations/Continent/World.asset";
        Location worldLocation = AssetDatabase.LoadAssetAtPath<Location>(locationAssetPath);
        if (worldLocation == null)
        {
            Debug.LogError("World Location asset not found at path: " + locationAssetPath);
            return;
        }
        string[] spriteFiles = Directory.GetFiles(spriteFolderPath, "*.png", SearchOption.AllDirectories);

        foreach (string spriteFile in spriteFiles)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(spriteFile).OfType<Sprite>().ToArray();

            foreach (Sprite sprite in sprites)
            {
                string assetName = sprite.name;
                string assetPath = $"{scriptableObjectFolderPath}/{assetName}.asset";

                Building existingSO = AssetDatabase.LoadAssetAtPath<Building>(assetPath);

                if (existingSO == null)
                {
                    Building newSO = ScriptableObject.CreateInstance<Building>();
                    newSO.img = sprite;  // Set the sprite reference

                    InitializeSizeOptions(newSO);
                    FilterSizeOptionsBySprite(newSO);

                    newSO.mainType = Building.BuildingType.none;

                    AssetDatabase.CreateAsset(newSO, assetPath);
                    Debug.Log("Created ScriptableObject: " + assetName);
                }
                else
                {
                    existingSO.img = sprite;  // Update sprite reference
                    FilterSizeOptionsBySprite(existingSO);
                    Debug.Log("Updated ScriptableObject: " + assetName);
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
    }

    private void InitializeSizeOptions(Building building)
    {
        // Define size options for the building instance
        building.sizes = new Vector2Int[]
        {
            new Vector2Int(1, 1),
            new Vector2Int(1, 2),
            new Vector2Int(1, 3),
            new Vector2Int(2, 2),
            new Vector2Int(2, 4),
            new Vector2Int(3, 2),
            new Vector2Int(3, 3),
            new Vector2Int(4, 3),
            new Vector2Int(4, 4),
            new Vector2Int(4, 5),
            new Vector2Int(8, 3)
        };
    }

    private void FilterSizeOptionsBySprite(Building building)
    {
        if (building.img == null)
        {
            Debug.LogWarning("No sprite assigned!");
            return;
        }
        float x = building.img.bounds.size.x;
        float y = building.img.bounds.size.y;

        var filteredSizes = building.sizes.Where(size => 
            (size.x <= 128 && size.y <= 128 && x <= 128 && y <= 128) ||   // Example condition
            (size.x <= 256 && size.y <= 256 && x <= 256 && y <= 256)      // Add more conditions as needed
        ).ToArray();

        building.sizes = filteredSizes;
        if (building.sizes.Length == 1)
        {
            building.actualSize = building.sizes[0];
        }
    }
}
