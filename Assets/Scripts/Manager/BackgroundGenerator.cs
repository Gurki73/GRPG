using System.Collections.Generic;
using UnityEngine;

public class BackgroundGenerator : MonoBehaviour
{
    public Material BackgroundMaterial;
    public Material MiddlegroundMaterial;

    public Material edgeCoverMaterial;
    private static BackgroundGenerator _instance;

    public static BackgroundGenerator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<BackgroundGenerator>();

                if (_instance == null)
                {
                    Debug.LogError("BackgroundGenerator instance not found. Make sure it exists in the scene.");
                }
            }
            return _instance;
        }
    }
    public bool isTinted = false;
    public bool verticalSplit = false;
    // public Transform Sky;
    public Transform Background;
    public Transform Foreground;

    public Transform MultiScreen;
    public Transform Wall;

    [Range(0, 1)]
    public float SkySize = 0.5f;
    [Range(0, 1)]
    public float verticalSize = 0.5f;

    private float screenWidth;
    private float screenHeight;

    private SpriteRenderer skyRenderer;
    private SpriteRenderer backgroundRenderer;
    private SpriteRenderer foregroundRenderer;
    private SpriteRenderer wallRenderer;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        if (transform.parent != null)
        {
            transform.SetParent(null);
        }

        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        // skyRenderer = Sky.GetComponent<SpriteRenderer>();
        backgroundRenderer = Background.GetComponent<SpriteRenderer>();
        foregroundRenderer = Foreground.GetComponent<SpriteRenderer>();
        // wallRenderer = Wall.GetComponent<SpriteRenderer>();

        ResizeAllSprites();
    }

    private void HideSingleScreen()
    {
        // Sky.gameObject.SetActive(false);
        Background.gameObject.SetActive(false);
        Foreground.gameObject.SetActive(false);
        MultiScreen.gameObject.SetActive(false);
        // Wall.gameObject.SetActive(false);
    }

    private Vector3 GetImgSize(SpriteRenderer img)
    {
        float imgX = img.bounds.size.x;
        float imgY = img.bounds.size.y;
        return new Vector3(imgX, imgY, 0f);
    }
    void build()
    {
        // if (Sky.gameObject.activeSelf)
        // {
        //     Vector3 imgVec = GetImgSize(skyRenderer);
        //     imgVec.x = screenWidth / imgVec.x;
        //     imgVec.y = screenHeight * SkySize / imgVec.y;
        //     // Sky.localScale = imgVec;
        //     // Sky.localPosition = new Vector3(0f, screenHeight / 2, 0f);
        // }
        Vector3 backgroundVec = GetImgSize(backgroundRenderer);
        backgroundVec.x = screenWidth / backgroundVec.x;
        backgroundVec.y = screenHeight / backgroundVec.y;

        Background.localPosition = new Vector3(0f, 0f, 0f);
        Background.localScale = backgroundVec;

        if (Foreground.gameObject.activeSelf)
        {
            Vector3 foregroundVec = GetImgSize(foregroundRenderer);
            foregroundVec.x = screenWidth / foregroundVec.x;
            foregroundVec.y = screenHeight / foregroundVec.y;

            Foreground.localPosition = new Vector3(0f, 0f, 0f);
            Foreground.localScale = foregroundVec;
        }
        //         Vector3 wallVec = GetImgSize(wallRenderer);
        //         wallVec.x = screenWidth / wallVec.x;
        //         wallVec.y = screenHeight / wallVec.y;
        // 
        //         Wall.localScale = wallVec;
        //         Wall.localPosition = new Vector3(0f, 0f, 0f);
    }

    #region Multi-Screen Background Drawing
    public void DrawMultiScreens(LevelGenerator.LevelScreen[] level)
    {
        HideSingleScreen();
        // Sky.gameObject.SetActive(true);
        // Sky.GetComponent<FitSkyToScreen>().FitToScreen();
        MultiScreen.gameObject.SetActive(true);
        bool isPreviousFullScreen = !level[0].isFullScreen; // bool was wrongfully inverted someware :-(

        if (isPreviousFullScreen)
        {
            DrawFullScreen(0);
        }
        else
        {
            DrawHalfScreen(0);
        }

        for (int i = 1; i < level.Length; i++)
        {
            if (!level[i].isFullScreen) // bool was wrongfully inverted someware :-(
            {
                DrawFullScreen(i);
                DrawFullEdgeCover(i, MultiScreen);
            }
            else
            {
                DrawHalfScreen(i);
                if (isPreviousFullScreen)
                {
                    DrawFullEdgeCover(i, MultiScreen);
                }
                else
                {
                    DrawHalfEdgeCover(i, MultiScreen);
                }
            }
            isPreviousFullScreen = level[i].isFullScreen;
        }
    }

    private void DrawFullScreen(int index)
    {
        float ratio = 0.95f;
        float screenWidth = 2 * SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        Vector3 position = new Vector3(index * screenWidth, (1 - ratio) * screenHeight, -9.0f);
        GameObject newFullScreen = SpriteManager.GetRandomBackgroundSprite();
        newFullScreen.name = "screen full:" + index.ToString();
        SpriteManager.FitSpriteToScreen(newFullScreen);
        SpriteManager.ResizeSpriteToHeightFractionAndRatio(newFullScreen, ratio, true, 0.0f);
        newFullScreen.GetComponent<SpriteRenderer>().material = BackgroundMaterial;
        newFullScreen.transform.localPosition = position;
        newFullScreen.transform.SetParent(MultiScreen);
    }

    private void DrawHalfScreen(int index)
    {
        float ratio = 0.5f;
        float screenWidth = 2 * SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;
        GameObject newHalfScreen = SpriteManager.GetRandomBackgroundSprite();
        newHalfScreen.name = "screen half:" + index.ToString();
        Vector3 position = new Vector3(index * screenWidth, (1 - ratio) * screenHeight, -9.0f);
        SpriteManager.FitSpriteToScreen(newHalfScreen);
        SpriteManager.ResizeSpriteToHeightFractionAndRatio(newHalfScreen, ratio, true, 0.0f);
        newHalfScreen.GetComponent<SpriteRenderer>().material = BackgroundMaterial;
        newHalfScreen.transform.localPosition = position;
        newHalfScreen.transform.SetParent(MultiScreen);
    }

    private void DrawFullEdgeCover(int index, Transform parent)
    {
        float ratio = 1.00f;
        float widthMultiplier = 5.0f;
        float screenWidth = 2 * SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;

        GameObject gO_EdgeCover = GetRandomEdgeCover("Prefabs/Edgecovers", ratio, "EdgeCovers");

        if (gO_EdgeCover == null)
        {
            Debug.LogError("No Game Object for half EdgeCover ");
            return;
        }
        SpriteRenderer spriteRenderer = gO_EdgeCover.GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer attached to half Edge Cover :-( ");
        }

        spriteRenderer.material = edgeCoverMaterial;

        Vector2 pivot = spriteRenderer.sprite.pivot / spriteRenderer.sprite.rect.size;

        float spriteWidth = spriteRenderer.bounds.size.x;
        float spriteHeight = spriteRenderer.bounds.size.y;

        Vector3 adjustedPosition = new Vector3(
            index * screenWidth - screenWidth / 2 - (spriteWidth * (pivot.x - 0.5f)),
            screenHeight - (spriteHeight * 0.5f),
            -9.0f
        );

        gO_EdgeCover.transform.position = adjustedPosition;

        gO_EdgeCover.name = "EdgeCoverFull_" + index.ToString();
        gO_EdgeCover.SetActive(true);

        Vector3 originalScale = gO_EdgeCover.transform.localScale;
        gO_EdgeCover.transform.localScale = new Vector3(widthMultiplier * originalScale.x, originalScale.y, -9.00f);
        AddOrUpdateBoxCollider2D(spriteRenderer.gameObject);
        gO_EdgeCover.transform.GetChild(0).localPosition = new Vector3(0f, 0f, -9f);
        gO_EdgeCover.transform.SetParent(parent);
    }

    private void DrawHalfEdgeCover(int index, Transform parent)
    {
        float ratio = 0.5f;
        float widthMultiplier = 5.0f;
        float screenWidth = 2 * SpriteManager.GetScreenSize().x;
        float screenHeight = SpriteManager.GetScreenSize().y;

        GameObject gO_EdgeCover = GetRandomEdgeCover("Prefabs/Edgecovers", ratio, "EdgeCovers");

        if (gO_EdgeCover == null)
        {
            Debug.LogError("No Game Object for half EdgeCover ");
            return;
        }
        SpriteRenderer spriteRenderer = gO_EdgeCover.GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("No SpriteRenderer attached to half Edge Cover :-( ");
        }

        Vector2 pivot = spriteRenderer.sprite.pivot / spriteRenderer.sprite.rect.size;

        float spriteWidth = spriteRenderer.bounds.size.x;
        float spriteHeight = spriteRenderer.bounds.size.y;

        Vector3 adjustedPosition = new Vector3(
            index * screenWidth - screenWidth / 2 - (spriteWidth * (pivot.x - 0.5f)),
            screenHeight - (spriteHeight * 0.5f),
        -9.0f
        );

        gO_EdgeCover.transform.position = adjustedPosition;

        gO_EdgeCover.name = "EdgeCoverHalf_" + index.ToString();
        gO_EdgeCover.SetActive(true);

        Vector3 originalScale = gO_EdgeCover.transform.localScale;
        gO_EdgeCover.transform.localScale = new Vector3(widthMultiplier * originalScale.x, originalScale.y, 1.00f);
        gO_EdgeCover.transform.GetChild(0).localPosition = new Vector3(0f, 0f, -9f);
        gO_EdgeCover.transform.SetParent(parent);

        // gO_EdgeCover.layer = LayerMask.NameToLayer("EdgeCoverLayer"); // Replace "EdgeCoverLayer" with your actual layer name

        spriteRenderer.sortingLayerName = "Landscape_Midground";
        spriteRenderer.sortingOrder = 55;

    }



    public GameObject GetRandomEdgeCover(string prefabFolderName, float height, string sortingLayer)
    {
        GameObject[] allEdgeCoverPrefabs = Resources.LoadAll<GameObject>(prefabFolderName);

        if (allEdgeCoverPrefabs.Length == 0)
        {
            Debug.LogError("No Edge Cover prefabs found in the specified folder: " + prefabFolderName);
            return null;
        }
        int randomIndex = SeededRandom.GetRandomIntInRange(0, allEdgeCoverPrefabs.Length);
        GameObject selectedEdgeCoverPrefab = Instantiate(allEdgeCoverPrefabs[randomIndex]);
        GameObject gO_EdgeCoverSprite = selectedEdgeCoverPrefab.transform.GetChild(0).gameObject;
        gO_EdgeCoverSprite.transform.GetComponent<Collider2D>().isTrigger = true;
        gO_EdgeCoverSprite.transform.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayer;
        SpriteManager.ResizeSpriteToHeightFractionAndRatio(gO_EdgeCoverSprite, height, true, 0.00f);
        gO_EdgeCoverSprite.transform.position = new Vector3(gO_EdgeCoverSprite.transform.position.x, 0.00f, 0.00f);

        return selectedEdgeCoverPrefab;
    }

    #endregion

    public void showScene(Sprite sky, Sprite background, Sprite foreground)
    {
        skyRenderer.sprite = sky;
        backgroundRenderer.sprite = background;
        foregroundRenderer.sprite = foreground;

        // Sky.gameObject.SetActive(true);
        Foreground.gameObject.SetActive(true);

        build();
    }

    public void showScene(Sprite background, Sprite foreground)
    {
        // Sky.gameObject.SetActive(false);

        backgroundRenderer.sprite = background;
        foregroundRenderer.sprite = foreground;
        Foreground.gameObject.SetActive(true);

        build();
    }
    public void showScene(Sprite background)
    {
        // Sky.gameObject.SetActive(false);
        Foreground.gameObject.SetActive(false);

        backgroundRenderer.sprite = background;

        build();
    }
    public void showMultiScreenScene(List<Sprite> screens)
    {
        // Logic to handle multi-screen scenes (for more complex layouts)
        // Future implementation
    }
    private Vector2 GetScreenSize()
    {
        Vector2 topRightCorner = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));
        float screenWidth = topRightCorner.x * 2;
        float screenHeight = topRightCorner.y * 2;
        return new Vector2(screenWidth, screenHeight);
    }
    private void ResizeAllSprites()
    {
        Vector2 screenSize = GetScreenSize();

        // if (Sky.gameObject.activeSelf)
        // {
        //     SpriteManager.ResizeSprite(skyRenderer, screenSize.x, screenSize.y * SkySize);
        // }

        SpriteManager.ResizeSprite(backgroundRenderer, screenSize.x, screenSize.y);
        SpriteManager.ResizeSprite(foregroundRenderer, screenSize.x, screenSize.y);
        // SpriteManager.ResizeSprite(wallRenderer, screenSize.x, screenSize.y);
    }
    public void ShowScene(Sprite sky, Sprite background, Sprite foreground)
    {
        skyRenderer.sprite = sky;
        backgroundRenderer.sprite = background;
        foregroundRenderer.sprite = foreground;
        // Sky.gameObject.SetActive(true);
        Foreground.gameObject.SetActive(true);
        ResizeAllSprites();
    }

    private void AddOrUpdateBoxCollider2D(GameObject target)
    {
        SpriteRenderer sr = target.GetComponent<SpriteRenderer>();
        if (sr == null)
            return;

        BoxCollider2D box = target.GetComponent<BoxCollider2D>();
        if (box == null)
            box = target.AddComponent<BoxCollider2D>();

        box.isTrigger = true;

        // Reset collider before recalculating
        box.offset = Vector2.zero;
        box.size = Vector2.zero;

        // Match collider size to sprite bounds (local space)
        Vector2 spriteSize = sr.sprite.bounds.size;
        box.size = spriteSize;

        // Important: reset scale effect compensation
        box.offset = sr.sprite.bounds.center;
    }
}