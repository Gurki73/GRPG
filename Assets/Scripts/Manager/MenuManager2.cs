
using UnityEngine;
using UnityEngine.UI;

public class MenuManager2 : MonoBehaviour
{
    public MenuConfiguration menuConfiguration;
    public GameObject milkyObject;
    public GameObject frameObject;
    public GameObject gridObject;

    public Sprite testGridSprite;

    private static MenuManager2 _instance;
    public static MenuManager2 Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<MenuManager2>();

                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject("UI_MenuManager");
                    _instance = singletonObject.AddComponent<MenuManager2>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        SpriteManager.FitSpriteToScreen(milkyObject);
        fitFrameToScreen();

        if (menuConfiguration.showGridInTestMode) { DrawGrid(); }
    }
    public void fitFrameToScreen()
    {
        SpriteManager.FitSpriteToScreen(frameObject);

        if (menuConfiguration.isFrameFullscreen)
        {
            milkyObject.SetActive(false);
        }
        else
        {
            Vector3 screenSize = SpriteManager.GetScreenSize();

            float leftPadding = screenSize.x * menuConfiguration.leftPaddingPercentage;
            float rightPadding = screenSize.x * menuConfiguration.rightPaddingPercentage;
            float topPadding = screenSize.y * menuConfiguration.topPaddingPercentage;
            float bottomPadding = screenSize.y * menuConfiguration.bottomPaddingPercentage;

            float frameWidth = screenSize.x - leftPadding - rightPadding;
            float frameHeight = screenSize.y - topPadding - bottomPadding;

            float scaleX = (screenSize.x - leftPadding - rightPadding) / frameObject.GetComponent<SpriteRenderer>().sprite.bounds.size.x;
            float scaleY = (screenSize.y - topPadding - bottomPadding) / frameObject.GetComponent<SpriteRenderer>().sprite.bounds.size.y;

            frameObject.transform.localScale = new Vector3(2 * scaleX, 2 * scaleY, 1f);

            float horizontalOffset = (rightPadding - leftPadding) / 2f;
            float verticalOffset = (bottomPadding - topPadding) / 2f;

            frameObject.transform.position += new Vector3(horizontalOffset, verticalOffset, 0f);
        }
    }

    private void DrawGrid()
    {
        if (gridObject == null)
        {
            Debug.LogWarning("Grid object reference is not set.");
            return;
        }

        foreach (Transform child in gridObject.transform)
        {
            Destroy(child.gameObject);
        }

        Vector3 screenSize = SpriteManager.GetScreenSize() * 2;

        float cellWidth = screenSize.x / menuConfiguration.numColumns;
        float cellHeight = screenSize.y / menuConfiguration.numRows;

        // Get the sprite bounds
        Bounds spriteBounds = gridObject.GetComponent<SpriteRenderer>().bounds;

        // Calculate the scale based on sprite bounds
        float scaleX = cellWidth / spriteBounds.size.x;
        float scaleY = cellHeight / spriteBounds.size.y;

        for (int row = 0; row < menuConfiguration.numRows; row++)
        {
            for (int col = 0; col < menuConfiguration.numColumns; col++)
            {
                GameObject gridSquare = new GameObject("GridSquare_" + row + "/" + col);
                gridSquare.transform.parent = gridObject.transform;

                float xPos = -screenSize.x / 2f + cellWidth * (col + 0.5f);
                float yPos = -screenSize.y / 2f + cellHeight * (row + 0.5f);

                gridSquare.transform.localPosition = new Vector3(xPos, yPos, 0f);

                // Apply the scale to the grid square
                gridSquare.transform.localScale = new Vector3(scaleX, scaleY, 1f);

                // Optionally, you can adjust the position based on the pivot point of the sprite
                // gridSquare.transform.localPosition += new Vector3(spriteBounds.center.x * scaleX, spriteBounds.center.y * scaleY, 0f);

                SpriteRenderer spriteRenderer = gridSquare.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = frameObject.GetComponent<SpriteRenderer>().sprite;

                // Set sorting layer and order
                spriteRenderer.sortingLayerName = "Default"; // Change "Default" to your desired sorting layer name
                spriteRenderer.sortingOrder = 1010; // Set sorting order
            }
        }
    }

}
