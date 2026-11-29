using UnityEngine;
using UnityEditor;

public class ClothingEditor : EditorWindow
{
    private ClothItem[] allClothes; // Array to hold all clothing items
    private int currentClothingIndex = 0; // Index of the currently selected clothing item
    private GameObject playerCharacter; // Reference to the player character in the scene

    [MenuItem("Tools/Items/Clothing")]
    public static void ShowWindow()
    {
        ClothingEditor window = GetWindow<ClothingEditor>(false, "Clothing Editor");
        window.PopulateClothingArray();
        window.playerCharacter = GameObject.FindGameObjectWithTag("Player"); // Assuming player character has "Player" tag
    }

    void OnGUI()
    {
        ShowNavigation();
        ShowPreview();
    }

    private void ShowNavigation()
    {
        GUILayout.Label("Clothing Editor", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();

        // Previous button
        if (GUILayout.Button("Previous", GUILayout.Width(80)))
        {
            currentClothingIndex = (currentClothingIndex - 1 + allClothes.Length) % allClothes.Length;
        }

        // Next button
        if (GUILayout.Button("Next", GUILayout.Width(80)))
        {
            currentClothingIndex = (currentClothingIndex + 1) % allClothes.Length;
        }

        EditorGUILayout.EndHorizontal();
    }

    private void ShowPreview()
    {
        if (allClothes.Length > 0)
        {
            GUILayout.Label("Preview", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();

            // Display clothing item name
            GUILayout.Label("Current Clothing: " + allClothes[currentClothingIndex].name);

            // Apply button
            if (GUILayout.Button("Apply", GUILayout.Width(80)))
            {
                ApplyClothingToCharacter(allClothes[currentClothingIndex]);
            }

            EditorGUILayout.EndHorizontal();

            // Display preview of clothing item (you can use a sprite or any other visual representation)
            // GUILayout.Box(allClothes[currentClothingIndex].img, GUILayout.Width(200), GUILayout.Height(200));
        }
        else
        {
            GUILayout.Label("No clothing items found.", EditorStyles.boldLabel);
        }
    }

    private void PopulateClothingArray()
    {
        allClothes = Resources.LoadAll<ClothItem>("Clothing");
    }

    private void ApplyClothingToCharacter(ClothItem clothing)
    {
        // Apply the selected clothing item to the player character
        // You need to implement the logic to attach the clothing item to the correct body part of the player character
        // For example, you can use SkinnedMeshRenderer and swap the clothing mesh for the corresponding body part
        // Ensure the player character has the necessary components and setup for clothing attachment
        // This part heavily depends on how your player character and clothing items are structured
    }
}
