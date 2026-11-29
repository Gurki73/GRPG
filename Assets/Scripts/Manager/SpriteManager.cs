using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SpriteManager
{
    private static BackgroundSprite[] cachedBackgroundSprites;

    public static SpriteRenderer ResizeSprite(SpriteRenderer spriteRenderer, float targetWidth, float targetHeight)
    {
        Vector3 imgSize = GetSpriteSize(spriteRenderer);
        imgSize.x = targetWidth / imgSize.x;
        imgSize.y = targetHeight / imgSize.y;

        spriteRenderer.transform.localScale = imgSize;
        return spriteRenderer;
    }
    public static void FitSpriteToScreenWidth(GameObject gameObject)
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("SpriteRenderer or Sprite is missing!");
            return;
        }

        Sprite sprite = spriteRenderer.sprite;
        Bounds spriteBounds = sprite.bounds;
        Vector3 screenSize = GetScreenSize();

        float scaleX = 2 * (screenSize.x / spriteBounds.size.x);

        gameObject.transform.localScale = new Vector3(scaleX, gameObject.transform.localScale.y, 1.00f);

        Vector3 screenCenter = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2.00f, Screen.height / 2.00f, Camera.main.nearClipPlane + 1.00f));
        gameObject.transform.position = screenCenter;
    }
    public static void TintSprite(SpriteRenderer spriteRenderer, Color color)
    {
        spriteRenderer.color = color;
    }

    public static Vector3 GetSpriteSize(SpriteRenderer spriteRenderer)
    {
        float width = spriteRenderer.bounds.size.x;
        float height = spriteRenderer.bounds.size.y;
        return new Vector3(width, height, 0f);
    }
    public static void RotateSprite(SpriteRenderer spriteRenderer, float angle)
    {
        spriteRenderer.transform.Rotate(0, 0, angle);
    }
    public static void ResizeSpriteToHeightFractionOfScreen(GameObject gameObject, float heightFraction, bool alignToTop, float padding)
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("Resize Sprite to Width Fraction of Screen - SpriteRenderer or Sprite is missing!");
            return;
        }

        Sprite sprite = spriteRenderer.sprite;
        Bounds spriteBounds = sprite.bounds;

        Vector3 screenSize = GetScreenSize();
        float targetHeight = (screenSize.y * heightFraction);

        float scaleX = 2 * (screenSize.x / spriteBounds.size.x);
        float scaleY = targetHeight * 2 / spriteBounds.size.y;

        gameObject.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        float compensation_Y = screenSize.y * (1.00f - heightFraction);

        float posY = (alignToTop) ? compensation_Y - padding : padding - compensation_Y;
        gameObject.transform.position = new Vector3(0.00f, posY, -9.00f);
    }

    public static void ResizeSpriteToHeightFractionAndRatio(GameObject gameObjectWithSprite, float heightFraction, bool alignToTop, float padding)
    {
        SpriteRenderer spriteRenderer = gameObjectWithSprite.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogWarning("Resize Sprite to Width Fraction of Screen - SpriteRenderer or Sprite is missing!");
            return;
        }

        Sprite sprite = spriteRenderer.sprite;
        Bounds spriteBounds = sprite.bounds;

        Vector3 screenSize = GetScreenSize();
        float targetHeight = (screenSize.y * heightFraction);

        float scaleY = 2 * targetHeight / spriteBounds.size.y;
        float scaleX = gameObjectWithSprite.transform.localScale.x;

        gameObjectWithSprite.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        float compensation_Y = screenSize.y * (1.00f - heightFraction);

        float posY = (alignToTop) ? compensation_Y - padding : padding - compensation_Y;
        gameObjectWithSprite.transform.position = new Vector3(0.00f, posY, -9.00f);
    }

    public static Vector3 GetScreenSize()
    {
        if (Camera.main == null)
        {
            Debug.LogError("Main Camera is missing!");
            return Vector3.zero;
        }

        return Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 1));
    }

    public static void ApplyTransparency(Texture wallTexture, Rect[] windowRects, GameObject wall)
    {
        // Texture2D copiedTexture = new Texture2D(wallTexture.width, wallTexture.height);
        // copiedTexture.SetPixels(wallTexture.GetPixels());
        //copiedTexture.Apply();

        // Color32[] pixels = copiedTexture.GetPixels32();
        foreach (Rect windowRect in windowRects)
        {
            for (int y = (int)windowRect.yMin; y < windowRect.yMax; y++)
            {
                for (int x = (int)windowRect.xMin; x < windowRect.xMax; x++)
                {
                    //int pixelIndex = y * copiedTexture.width + x;
                    // pixels[pixelIndex].a = 0;
                }
            }
        }

        // copiedTexture.SetPixels32(pixels);
        // copiedTexture.Apply();

        Vector2 pivot = new Vector2(0f, 0f);

        // Sprite newSprite = Sprite.Create(copiedTexture, new Rect(0, 0, copiedTexture.width, copiedTexture.height), pivot);
        // wall.GetComponent<SpriteRenderer>().sprite = newSprite;

        if (Camera.main != null)
        {
            Vector3 screenCenter = Camera.main.ScreenToWorldPoint(new Vector3(-Screen.width / 2f, -Screen.height / 2f, Camera.main.nearClipPlane + 1f));
            wall.transform.position = new Vector3(screenCenter.x / 2f, screenCenter.y / 2f, screenCenter.z);
        }

    }
    private static void CreateBackground(GameObject gO_screens, float PATH_HEIGHT, float TASKMENU_PADDING, Material BackgroundMaterial)
    {
        int screensInLevel = LevelGenerator.Instance.GetLevelLength();
        for (int i = 0; i < screensInLevel; i++)
        {
            GameObject gO_SpriteBackground = GetRandomBackgroundSprite();
            gO_SpriteBackground.transform.SetParent(gO_screens.transform);
            AddMaterialToSprite(gO_SpriteBackground, BackgroundMaterial);
            SpriteManager.ResizeSpriteToHeightFractionOfScreen(gO_SpriteBackground, 1.00f - PATH_HEIGHT, false, 2 * TASKMENU_PADDING);
            PlaceBackgroundSprite(gO_SpriteBackground, i);

            // DrawEdgeCover(i);
        }
    }

    public static void PlaceBackgroundSprite(GameObject sprite, float index)
    {
        Vector3 screenSize = SpriteManager.GetScreenSize();
        float xPos = 2 * screenSize.x * index;
        Vector3 position = new Vector3(xPos, sprite.transform.position.y, sprite.transform.position.z);
        sprite.transform.position = position;
    }

    public static GameObject GetRandomBackgroundSprite()
    {
        if (cachedBackgroundSprites == null || cachedBackgroundSprites.Length < 1)
        {
            cachedBackgroundSprites = Resources.LoadAll<BackgroundSprite>("BackGroundData");
        }
        if (cachedBackgroundSprites.Length == 0)
        {
            Debug.LogError("No background sprites found in the 'BackgroundData' folder.");
            return null;
        }

        int randomIndex = Random.Range(0, cachedBackgroundSprites.Length);

        BackgroundSprite selectedBackgroundSprite = cachedBackgroundSprites[randomIndex];
        GameObject backgroundObject = new GameObject();
        SpriteRenderer spriteRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = selectedBackgroundSprite.sprite;
        spriteRenderer.sortingLayerName = "Landscape_Midground";

        return backgroundObject;
    }
    public static void FitSpriteToScreen(GameObject gameObject)
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogWarning("Fit Sprite to Screen -" + gameObject.name + "- SpriteRenderer or Sprite is missing!");
            return;
        }

        Sprite sprite = spriteRenderer.sprite;
        Bounds spriteBounds = sprite.bounds;
        Vector3 screenSize = GetScreenSize();

        float scaleX = 2 * (screenSize.x / spriteBounds.size.x);
        float scaleY = 2 * (screenSize.y / spriteBounds.size.y);

        gameObject.transform.localScale = new Vector3(scaleX, scaleY, 1f);

        Vector3 screenCenter = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, Screen.height / 2f, Camera.main.nearClipPlane + 1f));
        gameObject.transform.position = screenCenter;
    }

    public static void AddMaterialToSprite(GameObject sprite, Material material)
    {
        SpriteRenderer renderer = sprite.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            Debug.LogError("No SpriteRenderer attached to " + sprite.name);
            return;
        }
        renderer.material = material;
    }
}

