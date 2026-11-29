using UnityEngine;
using System.Collections;

public class FlyingEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float amplitude = 1f;
    [SerializeField] private float frequency = 2f;
    [SerializeField] private bool moveRight = true;
    [SerializeField] private float detectionRange = 12f;

    [SerializeField] private float maxTravelDistance = 50f;

    private Transform player;
    private Vector3 startPosition;
    private float timeCounter;
    private SpriteRenderer spriteRenderer;
    private bool isRespawning = false;
    private CavePoolItem poolItem;

    private void Awake()
    {
        TryResolvePlayer();
        spriteRenderer = GetComponent<SpriteRenderer>();
        poolItem = GetComponent<CavePoolItem>();
    }

    private void OnEnable()
    {
        TryResolvePlayer();
        if (poolItem == null)
            poolItem = GetComponent<CavePoolItem>();

        // Reset state when respawned
        startPosition = transform.position;
        timeCounter = 0f;
        isRespawning = false;

        // Reset scale and visibility
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        scale.y = Mathf.Abs(scale.y);
        scale.z = Mathf.Abs(scale.z);
        transform.localScale = scale;

        // Flip sprite automatically if needed
        if (!moveRight)
        {
            scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }
        spriteRenderer.flipX = moveRight;
    }

    private void Update()
    {
        if (isRespawning) return;

        float traveled = Mathf.Abs(transform.position.x - startPosition.x);

        if (traveled >= maxTravelDistance)
        {
            StartCoroutine(DespawnRoutine());
            return;
        }

        timeCounter += Time.deltaTime;

        float horizontalDirection = moveRight ? 1f : -1f;

        float x = transform.position.x + horizontalDirection * speed * Time.deltaTime;
        float y = startPosition.y + Mathf.Sin(timeCounter * frequency) * amplitude;

        transform.position = new Vector3(x, y, transform.position.z);
        spriteRenderer.flipX = horizontalDirection < 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Despawn on seam cover
        if (player != null && other.transform == player)
        {
            StartCoroutine(DespawnRoutine());
        }
    }

    private bool TryResolvePlayer()
    {
        if (player != null)
            return true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("GameState_Player");
        if (playerObject == null)
            return false;

        player = playerObject.transform;
        return true;
    }

    public void SetMoveDirection(bool shouldMoveRight)
    {
        moveRight = shouldMoveRight;
    }

    private IEnumerator DespawnRoutine()
    {
        if (isRespawning) yield break;
        isRespawning = true;

        float duration = 0.2f;
        float timer = 0f;
        Vector3 originalScale = transform.localScale;

        // Despawn (shrink to nothing)
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
            yield return null;
        }

        transform.localScale = Vector3.zero;

        if (poolItem != null)
        {
            poolItem.ReturnToPool();
            yield break;
        }

        gameObject.SetActive(false);
    }
}
