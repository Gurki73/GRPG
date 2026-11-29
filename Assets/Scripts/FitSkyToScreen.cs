using UnityEngine;

public class FitSkyToScreen : MonoBehaviour
{
    void OnEnable()
    {
        FitToScreen();
    }

    public void FitToScreen()
    {
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogWarning("Fit Sprite to Screen -" + gameObject.name + "- SpriteRenderer or Sprite is missing!");
            return;
        }

        Sprite sprite = spriteRenderer.sprite;
        Bounds spriteBounds = sprite.bounds;
        Vector3 screenSize = SpriteManager.GetScreenSize();

        float scaleX = 2 * (screenSize.x / spriteBounds.size.x);
        float scaleY = 2 * (screenSize.y / spriteBounds.size.y);

        gameObject.transform.localScale = new Vector3(scaleX, scaleY, 5f);
    }

}
