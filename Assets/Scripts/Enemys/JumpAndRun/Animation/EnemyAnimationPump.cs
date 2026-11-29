using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SimpleEnemyAnimation", menuName = "Animation/SimpleEnemyAnimation", order = 1)]
public class SimpleEnemyAnimation : ScriptableObject
{
    public SimpleAnimationType type;
    public float speed;
    public Sprite img;
    public float maxX;
    public float minX;
    public float maxY;
    public float minY;
}

public class EnemyAnimationPump : MonoBehaviour
{
    public Vector3 minScale = new Vector3(1, 1, 1);
    public Vector3 maxScale = new Vector3(1.5f, 1.5f, 1);
    public float speed = 1f;

    public void Initialize(float speed)
    {
        this.speed = speed;
    }
    private void OnEnable() => StartCoroutine(AnimateScale());

    private IEnumerator AnimateScale()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            transform.localScale = Vector3.Lerp(minScale, maxScale, t);
            yield return null;
        }
    }
}

public class EnemyAnimationSquish : MonoBehaviour
{
    public Vector3 minScale = new Vector3(1, 1, 1);
    public Vector3 maxScale = new Vector3(0.5f, 0.5f, 1);
    public float speed = 1f;

    private void OnEnable() => StartCoroutine(AnimateScale());

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator AnimateScale()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            transform.localScale = Vector3.Lerp(minScale, maxScale, t);
            yield return null;
        }
    }
}

public class EnemyAnimationFlicker : MonoBehaviour
{
    public float minAlpha = 0.5f;
    public float maxAlpha = 1f;
    public float speed = 1f;

    private SpriteRenderer spriteRenderer;

    private void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(AnimateAlpha());
    }

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator AnimateAlpha()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            Color color = spriteRenderer.color;
            color.a = Mathf.Lerp(minAlpha, maxAlpha, t);
            spriteRenderer.color = color;
            yield return null;
        }
    }
}

public class EnemyAnimationHop : MonoBehaviour
{
    public float minY = 0;
    public float maxY = 1;
    public float speed = 1f;

    private Vector3 startPosition;

    private void OnEnable()
    {
        startPosition = transform.localPosition;
        StartCoroutine(AnimatePosition());
    }

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator AnimatePosition()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            transform.localPosition = new Vector3(startPosition.x, Mathf.Lerp(minY, maxY, t), startPosition.z);
            yield return null;
        }
    }
}

public class EnemyAnimationShiver : MonoBehaviour
{
    public float minX = -1;
    public float maxX = 1;
    public float speed = 1f;

    private Vector3 startPosition;

    private void OnEnable()
    {
        startPosition = transform.localPosition;
        StartCoroutine(AnimatePosition());
    }

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator AnimatePosition()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            transform.localPosition = new Vector3(Mathf.Lerp(minX, maxX, t), startPosition.y, startPosition.z);
            yield return null;
        }
    }
}

public class EnemyAnimationRoll : MonoBehaviour
{
    public float rotationSpeed = 30f;

    private void OnEnable() => StartCoroutine(AnimateRotation());

    public void Initialize(float speed)
    {
        this.rotationSpeed = speed;
    }

    private IEnumerator AnimateRotation()
    {
        while (true)
        {
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
            yield return null;
        }
    }
}

public class EnemyAnimationRock : MonoBehaviour
{
    public float minRotation = -10f;
    public float maxRotation = 10f;
    public float speed = 1f;

    private void OnEnable() => StartCoroutine(AnimateRotation());

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator AnimateRotation()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.time * speed, 1);
            float angle = Mathf.Lerp(minRotation, maxRotation, t);
            transform.localRotation = Quaternion.Euler(0, 0, angle);
            yield return null;
        }
    }
}

public class EnemyAnimationShake : MonoBehaviour
{
    public float speed = 1f;
    public float shakeAmount = 0.1f;
    public float shakeDuration = 1f;

    private Vector3 originalPosition;

    private void OnEnable()
    {
        originalPosition = transform.localPosition;
        StartCoroutine(Shake());
    }

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            float xShake = Random.Range(-shakeAmount, shakeAmount);
            float yShake = Random.Range(-shakeAmount, shakeAmount);
            transform.localPosition = originalPosition + new Vector3(xShake, yShake, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}

public class EnemyAnimationFlipLoop : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public float flipDuration = 0.5f;

    public float speed = 1f;
    private void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(FlipLoop());
    }

    public void Initialize(float speed)
    {
        this.speed = speed;
    }

    private IEnumerator FlipLoop()
    {
        while (true)
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
            spriteRenderer.flipY = !spriteRenderer.flipY;
            yield return new WaitForSeconds(flipDuration);

            spriteRenderer.flipX = !spriteRenderer.flipX;
            spriteRenderer.flipY = !spriteRenderer.flipY;
            yield return new WaitForSeconds(flipDuration);
        }
    }
}

public class EnemyAnimationHideShow : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public string hideLayer = "Path_Main_Vegetation_Back";
    public string showLayer = "Enemy_Front";
    public float changeInterval = 1f;

    private void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(HideShowLoop());
    }

    public void Initialize(float speed)
    {

    }

    private IEnumerator HideShowLoop()
    {
        while (true)
        {
            // Show
            spriteRenderer.sortingLayerName = showLayer;
            spriteRenderer.sortingOrder = 0; // Set to appropriate order
            yield return new WaitForSeconds(changeInterval);

            // Hide
            spriteRenderer.sortingLayerName = hideLayer;
            spriteRenderer.sortingOrder = -200; // Set to appropriate order for hiding
            yield return new WaitForSeconds(changeInterval);
        }
    }
}



