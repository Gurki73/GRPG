using UnityEngine;
using UnityEditor;

public class SeaMapEditorWindow : EditorWindow
{
    private SeaMapData grid;
    private GameObject selectedOcean;
    private float mapZoom = 1.0f; // Default zoom

    private int rows = 40;
    private int cols = 30;
    private int[,] SeaGrid;
    private Location[,] LocationGrid;

    private Color[] seaColors = new Color[] { Color.green, Color.cyan, Color.blue, Color.blue, Color.yellow, Color.magenta }; // Colors for SeaGrid values


    [MenuItem("Tools/Enviroment/Ocean Editor")]
    public static void ShowWindow()
    {
        GetWindow<SeaMapEditorWindow>("Sea Map Editor");
    }

    void OnGUI()
    {
        GUILayout.BeginHorizontal();
        grid = (SeaMapData)EditorGUILayout.ObjectField("Grid Target", grid, typeof(SeaMapData), true);

        if (grid != null)
        {
            selectedOcean = grid.gameObject;
            ShowNavigationbar();
        }
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        ShowInformation();
        ShowInteractiveMap();
        GUILayout.EndHorizontal();
    }

    private void ShowNavigationbar()
    {
        if (GUILayout.Button("Save"))
        {
            SaveOceanChanges();
        }

        if (GUILayout.Button("Update"))
        {
            UpdateMapData();
        }

        if (GUILayout.Button("Check Integrity"))
        {
            CheckMapDataIntegrity();
        }
    }

    private void SaveOceanChanges()
    {
        if (grid != null)
        {
            EditorUtility.SetDirty(grid);
            AssetDatabase.SaveAssets();
            Debug.Log("Changes saved to SeaMapData.");
        }
        else
        {
            Debug.LogWarning("No SeaMapData selected to save.");
        }
    }

    private void UpdateMapData()
    {
        Debug.Log("Map data updated for: ");
    }

    private void CheckMapDataIntegrity()
    {
        if (grid != null)
        {
            Debug.Log("Performing integrity test on: " + grid.name);
        }
        else
        {
            Debug.LogWarning("No SeaMapData selected for integrity check.");
        }
    }

    // Show information (left panel)
    private void ShowInformation()
    {
        GUILayout.BeginVertical("Box", GUILayout.Width(300));  // Adjust width of the info panel

        EditorGUILayout.LabelField("Location Information", EditorStyles.boldLabel);

        if (grid == null)
        {
            GUILayout.Label("No SeaMapData selected.");
        }
        else
        {
            if (grid.Sea != null && grid.Sea.Neigbohrs != null)
            {
                EditorGUILayout.LabelField("Neigbohrs:");
                for (int i = 0; i < grid.Sea.Neigbohrs.Length; i++)
                {
                    Location neighbor = grid.Sea.Neigbohrs[i];
                    EditorGUILayout.LabelField(i + "- " + neighbor?.name ?? "Unknown (null)");
                }
            }

            if (grid.Sea != null && grid.Sea.BorderingSeas != null)
            {
                EditorGUILayout.LabelField("Bordering Seas:");
                for (int i = 0; i < grid.Sea.BorderingSeas.Length; i++)
                {
                    Location ocean = grid.Sea.BorderingSeas[i];
                    EditorGUILayout.LabelField(i + "- " + ocean?.name ?? "Unknown (null)");
                }
            }
        }

        // Add zoom slider
        GUILayout.Space(10); // Add space between info and slider
        mapZoom = EditorGUILayout.Slider("Map Zoom", mapZoom, 0.5f, 3.0f); // Zoom slider with min 0.5 and max 3.0

        GUILayout.EndVertical();
    }

    private void ShowInteractiveMap()
    {
        GUILayout.BeginVertical("Box", GUILayout.ExpandWidth(true));

        if (grid == null)
        {
            GUILayout.Label("No SeaMapData selected.");
            GUILayout.EndVertical();
            return;
        }

        if (selectedOcean == null)
        {
            GUILayout.Label("No Ocean GameObject selected.");
            GUILayout.EndVertical();
            return;
        }

        // Fetch the SpriteRenderer from the selectedOcean
        SpriteRenderer spriteRenderer = selectedOcean.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            // Convert Sprite to Texture2D
            Texture2D texture = SpriteToTexture(spriteRenderer.sprite);
            if (texture != null)
            {
                GUILayout.Label("Interactive Map:");

                // Resize the texture according to the zoom factor
                Texture2D resizedTexture = ResizeTexture(texture, mapZoom);

                // Display the resized texture
                GUILayout.Box(resizedTexture, GUILayout.Width(resizedTexture.width), GUILayout.Height(resizedTexture.height));

                // Now overlay the grid and buttons on top of the map
                DrawGridOverlay(resizedTexture.width, resizedTexture.height);
            }
            else
            {
                GUILayout.Label("Failed to convert sprite to texture.");
            }
        }
        else
        {
            GUILayout.Label("No SpriteRenderer or sprite found on GameObject.");
        }

        GUILayout.EndVertical();
    }

    private void DrawGridOverlay(int textureWidth, int textureHeight)
    {
        // Calculate the size of each grid cell based on texture size and grid dimensions
        float cellWidth = (float)textureWidth / cols;
        float cellHeight = (float)textureHeight / rows;

        // Loop through each cell in the grid
        for (int row = 0; row < rows; row++)
        {
            GUILayout.BeginHorizontal();

            for (int col = 0; col < cols; col++)
            {
                // Get SeaGrid value for this cell
                int seaValue = SeaGrid[row, col];

                // Draw the button overlay with color for this SeaGrid value
                GUI.backgroundColor = seaColors[seaValue];

                if (GUILayout.Button("", GUILayout.Width(cellWidth * mapZoom * 0.8f), GUILayout.Height(cellHeight * mapZoom * 0.8f)))
                {
                    // Left-click: Cycle through SeaGrid values
                    if (Event.current.button == 0)
                    {
                        SeaGrid[row, col] = (SeaGrid[row, col] + 1) % seaColors.Length;
                    }
                    // Right-click: Assign a location to the LocationGrid
                    else if (Event.current.button == 1)
                    {
                        // Open a dropdown or dialog to assign a location to LocationGrid[row, col]
                        Debug.Log($"Assign location to cell ({row}, {col})");
                    }
                }
            }

            GUILayout.EndHorizontal();
        }
    }

    // Convert sprite to texture
    public Texture2D SpriteToTexture(Sprite sprite)
    {
        if (sprite == null)
            return null;

        if (!sprite.texture.isReadable)
        {
            Debug.LogError("SPRITE TO TEXTURE Texture is not readable: " + sprite.name);
            return null;
        }

        Texture2D texture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);
        try
        {
            texture.SetPixels(sprite.texture.GetPixels(
                (int)sprite.rect.x,
                (int)sprite.rect.y,
                (int)sprite.rect.width,
                (int)sprite.rect.height));
            texture.Apply();
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error converting Sprite to Texture2D: " + e.Message);
            return null;
        }

        return texture;
    }

    // Resize texture based on zoom factor
    public Texture2D ResizeTexture(Texture2D originalTexture, float scaleFactor)
    {
        int newWidth = Mathf.RoundToInt(originalTexture.width * scaleFactor);
        int newHeight = Mathf.RoundToInt(originalTexture.height * scaleFactor);

        Texture2D newTexture = new Texture2D(newWidth, newHeight, originalTexture.format, false);
        newTexture.filterMode = FilterMode.Bilinear;

        Color[] pixels = originalTexture.GetPixels();
        Color[] newPixels = new Color[newWidth * newHeight];

        for (int y = 0; y < newHeight; y++)
        {
            for (int x = 0; x < newWidth; x++)
            {
                float u = (float)x / newWidth;
                float v = (float)y / newHeight;
                newPixels[x + y * newWidth] = originalTexture.GetPixelBilinear(u, v);
            }
        }

        newTexture.SetPixels(newPixels);
        newTexture.Apply();

        return newTexture;
    }
}