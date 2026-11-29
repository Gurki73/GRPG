using System.Collections;
using UnityEngine;

public class Quicksand : MonoBehaviour
{
    public enum QuicksandType { Oily, Sandy, Swampy }
    public QuicksandType type = QuicksandType.Sandy;
    public float shrinkSpeed = 1.0f;
    public float enlargeSpeed = 1.0f;
    public float pauseWhileTiny = 1.0f;
    public float pauseWhileLarge = 1.0f;
    public float minimalSize = 0.35f;
    public float minimalOpacity = 0.65f;

    public AudioClip slurpSound;
    public AudioClip bubbleSound;
    public AnimationCurve shrinkCurve;
    public AnimationCurve enlargeCurve;

    private float defaultHeight = 1.5f;
    private float defaultWidth = 6.5f;
    private SpriteRenderer spriteRenderer;
    public int screenIndex = 0;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        ApplyQuicksandType(type);

        shrinkSpeed = Random.Range(0.75f, 2.5f);
        enlargeSpeed = Random.Range(0.75f, 2.5f);
        pauseWhileLarge = Random.Range(0.75f, 2.5f);
        pauseWhileTiny = Random.Range(0.75f, 2.5f);

        minimalSize = DynamicRandom.GetRandomFloatInRange(0.25f, 0.4f);

        StartCoroutine(AnimateSize());

    }



    public void ApplyQuicksandType(QuicksandType newType)
    {
        type = newType;
        switch (type)
        {
            case QuicksandType.Oily:
                spriteRenderer.color = new Color(0.1f, 0.1f, 0.3f, 1f);
                break;
            case QuicksandType.Sandy:
                spriteRenderer.color = new Color(0.8f, 0.5f, 0.2f, 1f);
                break;
            case QuicksandType.Swampy:
                spriteRenderer.color = new Color(0.1f, 0.3f, 0.2f, 1f);
                break;
        }
    }

    private IEnumerator AnimateSize()
    {
        Vector3 originalSize = new Vector3(defaultWidth, defaultHeight, 1.0f);
        Vector3 minimalScale = new Vector3(defaultWidth * minimalSize, defaultHeight * 0.85f, 1.0f);

        while (true)
        {
            AudioManager.Instance?.PlaySFX(slurpSound);
            yield return StartCoroutine(AnimateWithCurveAndOpacity(originalSize, minimalScale, shrinkSpeed, shrinkCurve, minimalOpacity));
            yield return new WaitForSeconds(pauseWhileTiny);

            AudioManager.Instance?.PlaySFX(bubbleSound);
            yield return StartCoroutine(AnimateWithCurveAndOpacity(minimalScale, originalSize, enlargeSpeed, enlargeCurve, 1f));
            yield return new WaitForSeconds(pauseWhileLarge);
        }
    }

    private IEnumerator AnimateWithCurveAndOpacity(Vector3 startSize, Vector3 endSize, float duration, AnimationCurve curve, float targetOpacity)
    {
        float elapsedTime = 0;
        Color originalColor = spriteRenderer.color;
        float startOpacity = originalColor.a;

        while (elapsedTime < duration)
        {
            float curveValue = curve.Evaluate(elapsedTime / duration);
            transform.localScale = Vector3.Lerp(startSize, endSize, curveValue);
            float currentOpacity = Mathf.Lerp(startOpacity, targetOpacity, curveValue);
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, currentOpacity);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = endSize;
        spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, targetOpacity);
    }
}
