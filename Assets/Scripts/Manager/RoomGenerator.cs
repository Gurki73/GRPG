using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    public Alignment alignment = Alignment.Center;
    public GameObject sky;
    public GameObject background;
    public GameObject foreground;
    private bool test;
    private static RoomGenerator Instance;
    public GameObject wall;

    public Rect[] windowRects;

    public Color wallColor;

    private Texture2D wallTexture;
    
    void Awake()
    {
        if ( Instance == null ) 
        {
           Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        test = GameManager.Instance.GetTest();
    }

    void Update()
    {
        
    }
      private void HandleWalls()
    {
        if (wall == null)
        {
            Debug.LogError("Wall GameObject is not assigned!");
            return;
        }

        SpriteRenderer wallRenderer = wall.GetComponent<SpriteRenderer>();
        if (wallRenderer == null || wallRenderer.sprite == null)
        {
            Debug.LogError("Wall SpriteRenderer or Sprite is missing!");
            return;
        }

        wallTexture = wallRenderer.sprite.texture;

        if (test)
        {
            windowRects = new Rect[]
            {
                new Rect(50, 300, 250, 180), // x,y w,h
                new Rect(400,320, 100, 160)
            };
        }

        SpriteManager.ApplyTransparency(wallTexture, windowRects, wall);

        SpriteManager.TintSprite(wallRenderer, wallColor);
    }

    void AlignForeground()
    {
        if (foreground == null)
        {
            Debug.LogError("Foreground object is not assigned.");
            return;
        }
        SpriteRenderer spriteRenderer = foreground.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("SpriteRenderer or Sprite is missing.");
            return;
        }

        float spriteWidthHalf = spriteRenderer.sprite.bounds.size.x * 0.5f * foreground.transform.localScale.x;
        float spriteHeightHalf = spriteRenderer.sprite.bounds.size.y * 0.5f * foreground.transform.localScale.y;

        Vector3 newPosition = Vector3.zero;

        switch (alignment)
        {
            case Alignment.TopLeft:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0f, 1f, Camera.main.nearClipPlane + 1f));
                newPosition.x += spriteWidthHalf;
                newPosition.y -= spriteHeightHalf;
                break;
            case Alignment.TopRight:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(1f, 1f, Camera.main.nearClipPlane + 1f));
                newPosition.x -= spriteWidthHalf;
                newPosition.y -= spriteHeightHalf;
                break;
            case Alignment.Top:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1f, Camera.main.nearClipPlane + 1f));
                newPosition.y -= spriteHeightHalf;
                break;
            case Alignment.BottomLeft:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0f, Camera.main.nearClipPlane + 1f));
                newPosition.x += spriteWidthHalf;
                newPosition.y += spriteHeightHalf;
                break;
            case Alignment.BottomRight:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0f, Camera.main.nearClipPlane + 1f));
                newPosition.x -= spriteWidthHalf;
                newPosition.y += spriteHeightHalf;
                break;
            case Alignment.Bottom:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, Camera.main.nearClipPlane + 1f));
                newPosition.y += spriteHeightHalf;
                break;
            case Alignment.Right:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0.5f, Camera.main.nearClipPlane + 1f));
                newPosition.x -= spriteWidthHalf;
                break;
            case Alignment.Left:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0.5f, Camera.main.nearClipPlane + 1f));
                newPosition.x += spriteWidthHalf;
                break;
            case Alignment.Center:
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, Camera.main.nearClipPlane + 1f));
                break;
            case Alignment.FullScreen:
                SpriteManager.FitSpriteToScreen(foreground);
                newPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, Camera.main.nearClipPlane + 1f));
                break;
            default:
                Debug.LogError("Unknown alignment option.");
                break;
        }

        foreground.transform.position = newPosition;
    }
}
