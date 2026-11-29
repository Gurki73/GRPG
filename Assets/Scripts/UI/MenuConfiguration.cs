using UnityEngine;

[CreateAssetMenu(fileName = "MenuConfiguration", menuName = "Menu/Menu Configuration")]
public class MenuConfiguration : ScriptableObject
{
    [Range(0f, 0.4f)]
    public float leftPaddingPercentage = 0.1f; // Default left padding percentage
    [Range(0f, 0.4f)]
    public float rightPaddingPercentage = 0.1f; // Default right padding percentage
    [Range(0f, 0.4f)]
    public float topPaddingPercentage = 0.1f; // Default top padding percentage
    [Range(0f, 0.4f)]
    public float bottomPaddingPercentage = 0.1f; // Default bottom padding percentage

    public int numColumns = 3;   // Number of columns in the grid
    public int numRows = 2;      // Number of rows in the grid

    public bool isFrameFullscreen = false;


    [Header("Debug Settings")]
    public bool showGridInTestMode = true; // Whether to show the grid in test mode

}

