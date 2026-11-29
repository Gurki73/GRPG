using UnityEngine;

public class PhaseChaser : MonoBehaviour
{
    public enum SpiralMode
    {
        AlwaysClockwise,
        AlwaysCounterClockwise,
        RandomOnSpawn,
        RandomInterval
    }
    [SerializeField] private float detectionRange = 12f;

    private Transform player;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 3f;
    [SerializeField] private float returnSpeed = 2f;  // Slower when returning home

    [Header("Spiral")]
    [SerializeField] private SpiralMode spiralMode = SpiralMode.RandomOnSpawn;
    [SerializeField] private float maxSpiralDistance = 8f;
    [SerializeField] private float spiralStrength = 1.5f;

    [Header("Random Interval")]
    [SerializeField] private float directionChangeInterval = 2f;

    [Header("Leash System")]
    [SerializeField] private float leashDistance = 25f;
    private Vector2 homePosition;
    private bool isReturningHome = false;

    private Vector2 currentDirection;
    private int spiralSign = 1;
    private float intervalTimer;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        ChooseSpiralDirection();
        currentDirection = Vector2.right; // initial fallback
        spriteRenderer = GetComponent<SpriteRenderer>();
        homePosition = transform.position; // Set home position on start
    }

    private void Awake()
    {
        TryResolvePlayer();
    }

    private void Update()
    {
        if (!TryResolvePlayer())
            return;

        float distanceFromHome = Vector2.Distance(transform.position, homePosition);
        bool isOutsideLeash = distanceFromHome > leashDistance;

        // Handle returning home behavior (highest priority)
        if (isOutsideLeash)
        {
            ReturnToHome();
            return;
        }

        // If we were returning but now within leash, resume normal behavior
        if (isReturningHome && !isOutsideLeash)
        {
            isReturningHome = false;
            // Reset spiral direction to avoid weird behavior
            ChooseSpiralDirection();
        }

        // Normal chasing behavior (only if within leash range)
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > detectionRange)
        {
            // No player in range, slowly drift or stop
            currentDirection = Vector2.Lerp(currentDirection, Vector2.zero, turnSpeed * Time.deltaTime);
            transform.position += (Vector3)(currentDirection * moveSpeed * Time.deltaTime);
            return;
        }

        HandleSpiralDirectionMode();
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance < 0.01f)
            return;

        // Flip sprite based on movement direction
        if (Mathf.Abs(currentDirection.x) > 0.01f)
        {
            spriteRenderer.flipX = currentDirection.x > 0f;
        }

        Vector2 forward = toPlayer.normalized;

        // Perpendicular vector for spiral motion
        Vector2 perpendicular = new Vector2(-forward.y, forward.x) * spiralSign;

        // Spiral influence based on distance
        float spiralFactor = Mathf.Clamp01(distance / maxSpiralDistance);
        Vector2 desiredDirection = forward + perpendicular * spiralStrength * spiralFactor;
        desiredDirection.Normalize();

        // Smooth turning
        currentDirection = Vector2.Lerp(currentDirection, desiredDirection, turnSpeed * Time.deltaTime);
        currentDirection.Normalize();

        transform.position += (Vector3)(currentDirection * moveSpeed * Time.deltaTime);
    }

    private void HandleSpiralDirectionMode()
    {
        if (spiralMode != SpiralMode.RandomInterval)
            return;

        intervalTimer += Time.deltaTime;

        if (intervalTimer >= directionChangeInterval)
        {
            spiralSign *= -1;
            intervalTimer = 0f;
        }
    }

    private void ChooseSpiralDirection()
    {
        switch (spiralMode)
        {
            case SpiralMode.AlwaysClockwise:
                spiralSign = 1;
                break;

            case SpiralMode.AlwaysCounterClockwise:
                spiralSign = -1;
                break;

            case SpiralMode.RandomOnSpawn:
                spiralSign = Random.value > 0.5f ? 1 : -1;
                break;

            case SpiralMode.RandomInterval:
                spiralSign = Random.value > 0.5f ? 1 : -1;
                break;
        }
    }

    private void ReturnToHome()
    {
        isReturningHome = true;

        Vector2 toHome = homePosition - (Vector2)transform.position;

        if (toHome.magnitude < 0.1f)
        {
            currentDirection = Vector2.zero; // stop when home
            isReturningHome = false;
            return;
        }

        Vector2 desiredDirection = toHome.normalized;

        // Add a gentle spiral effect when returning (optional, makes it more floaty)
        if (isReturningHome && Random.value < 0.05f) // Occasionally add a wobble
        {
            Vector2 perpendicular = new Vector2(-desiredDirection.y, desiredDirection.x);
            float wobbleStrength = 0.3f;
            desiredDirection = (desiredDirection + perpendicular * wobbleStrength).normalized;
        }

        // Smooth turning towards home
        currentDirection = Vector2.Lerp(currentDirection, desiredDirection, turnSpeed * Time.deltaTime);
        currentDirection.Normalize();

        // Apply return movement (slower than chasing)
        transform.position += (Vector3)(currentDirection * returnSpeed * Time.deltaTime);

        // Flip sprite based on movement direction
        if (spriteRenderer != null && Mathf.Abs(currentDirection.x) > 0.01f)
            spriteRenderer.flipX = currentDirection.x > 0f;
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

    // Optional: Visualize ranges in editor
    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(homePosition, leashDistance);
        }
        else
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, leashDistance);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}