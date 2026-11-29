using UnityEngine;

public class EqualTimeFlickerbook : MonoBehaviour
{
    public Sprite[] sprites;       // Array of sprites to animate
    public float frameDuration = 0.5f; // Time to show each sprite

    private SpriteRenderer spriteRenderer;
    private float timer;
    private int currentIndex;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (sprites.Length == 0)
        {
            Debug.LogError("No sprites assigned!");
            return;
        }
        timer = frameDuration;
        currentIndex = 0;
        spriteRenderer.sprite = sprites[currentIndex];
    }

    void Update()
    {
        if (sprites.Length == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            currentIndex = (currentIndex + 1) % sprites.Length;
            spriteRenderer.sprite = sprites[currentIndex];
            timer = frameDuration;
        }
    }
}

public class IndividualTimeFlickerbook : MonoBehaviour
{
    public Sprite[] sprites;          // Array of sprites to animate
    public float[] frameDurations;    // Array of frame durations

    private SpriteRenderer spriteRenderer;
    private float timer;
    private int currentIndex;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (sprites.Length == 0)
        {
            Debug.LogError("No sprites assigned!");
            return;
        }
        if (sprites.Length != frameDurations.Length)
        {
            Debug.LogError("Sprites and durations array lengths must be the same!");
            return;
        }
        timer = frameDurations[0];
        currentIndex = 0;
        spriteRenderer.sprite = sprites[currentIndex];
    }

    void Update()
    {
        if (sprites.Length == 0 || frameDurations.Length == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            currentIndex = (currentIndex + 1) % sprites.Length;
            spriteRenderer.sprite = sprites[currentIndex];
            timer = frameDurations[currentIndex];
        }
    }
}

