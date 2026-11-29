using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AnimateButton : MonoBehaviour
{
    public Animations selectedAnimation;
    public float DefaultDuration = 0.5f;
    public enum Animations
    {
        None,
        Shift,
        Shake,
        Blur,
        Mirror,
        MirrorHorz,
        Lift,
        Pump

    }

    private Transform image;

    public void PlayAnimation()
    {
        image = transform.Find("Image");

        switch (selectedAnimation)
        {
            case Animations.Shift:
                StartCoroutine(PlayShiftAnimation());
                break;
            case Animations.Shake:
                StartCoroutine(PlayShakeAnimation());
                break;
            case Animations.Blur:
                StartCoroutine(PlayBlurAnimation());
                break;
            case Animations.Mirror:
                StartCoroutine(PlayMirrorAnimation());
                break;
            case Animations.MirrorHorz:
                StartCoroutine(PlayMirror2Animation());
                break;
            case Animations.Lift:
                StartCoroutine(PlayLiftAndDropAnimation());
                break;
            case Animations.Pump:
                StartCoroutine(PlayPumpAnimation());
                break;
        }
    }

    private IEnumerator PlayMirrorAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalScale = image.localScale;

        while (elapsedTime < duration)
        {
            float xShift = Mathf.Round(Mathf.Sin(elapsedTime / duration * Mathf.PI * 2f)) * originalScale.x;
            image.localScale = new Vector3(xShift, 1f, 1f);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.localScale = originalScale;
    }
    private IEnumerator PlayMirror2Animation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalScale = image.localScale;

        while (elapsedTime < duration)
        {
            float xShift = Mathf.Round(Mathf.Sin(elapsedTime / duration * Mathf.PI * 2f)) * originalScale.x;
            image.localScale = new Vector3(1f, xShift, 1f);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.localScale = originalScale;
    }
    private IEnumerator PlayLiftAndDropAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalPosition = image.position;

        while (elapsedTime < duration)
        {
            float yShift = Mathf.Sin(elapsedTime / duration * Mathf.PI * 2f) * 10f;
            image.position = originalPosition + new Vector3(0f, yShift, 0f);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.position = originalPosition;
    }
    private IEnumerator PlayShiftAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalPosition = image.position;

        while (elapsedTime < duration)
        {
            float xShift = Mathf.Sin(elapsedTime / duration * Mathf.PI * 2f) * 10f;
            image.position = originalPosition + new Vector3(xShift, 0f, 0f);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.position = originalPosition;
    }

    private IEnumerator PlayShakeAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalRotation = image.eulerAngles;

        while (elapsedTime < duration)
        {
            float xShift = Mathf.Sin(elapsedTime / duration * Mathf.PI * 2f) * 20f;
            image.eulerAngles = originalRotation + new Vector3(0f, 0f, xShift);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        image.eulerAngles = originalRotation;
    }

    private IEnumerator PlayBlurAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;

        Image imageComponent = image.GetComponent<Image>();

        while (elapsedTime < duration)
        {
            float alphaShift = Mathf.SmoothStep(1f, 0f, elapsedTime / duration);
            imageComponent.color = new Color(1f, 1f, 1f, alphaShift);
            image.localScale = Vector3.Lerp(Vector3.one, new Vector3(1.2f, 1.2f, 1f), elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        imageComponent.color = new Color(1f, 1f, 1f, 1f);
        image.localScale = Vector3.one;
    }
    private IEnumerator PlayPumpAnimation()
    {
        float duration = DefaultDuration;
        float elapsedTime = 0f;
        Vector3 originalScale = image.localScale; // Store the original scale
        Vector3 targetScale = originalScale * 1.2f; // Target scale is 1.2 times the original scale

        while (elapsedTime < duration)
        {
            image.localScale = Vector3.Lerp(originalScale, targetScale, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        image.localScale = originalScale; // Reset to the original scale
    }

}
