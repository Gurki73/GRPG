using UnityEngine;

public class HoverChaser : MonoBehaviour
{
    private Transform player;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float maxMoveTime = 1.2f;       // Max time to commit to a move
    public float thinkTime = 0.2f;         // Pause before recalculating
    public float returnSpeed = 2f;         // Speed when returning home (slower than chasing)
    public float turnSpeed = 5f;           // Turning speed when returning home

    [Header("Predictive Targeting")]
    public float maxPredictionDistance = 3f; // Clamp prediction to avoid overshoot
    [SerializeField] private float detectionRange = 12f;

    [Header("Leash System")]
    [SerializeField] private float leashDistance = 25f;
    private Vector2 homePosition;
    private bool isReturningHome = false;

    [Header("Axis Choice")]
    public bool dominantAxis = true;       // Move along axis with larger delta
    public bool randomAxisPriority = false; // Randomize axis selection for mechanical feel

    [Header("Collision Layers")]
    public LayerMask blockingLayer;        // Rigid / massive obstacles
    public LayerMask passThroughLayer;     // Pass-through colliders (trapdoors, etc.)

    [Header("Optional Sprite")]
    private SpriteRenderer spriteRenderer;  // Flip to face movement

    private Vector2 currentDirection;
    private float moveTimer;
    private float thinkTimer;

    private Rigidbody2D playerRb;

    private void Awake()
    {
        TryResolvePlayer();
        spriteRenderer = GetComponent<SpriteRenderer>();
        homePosition = transform.position; // Set home position on start
    }

    private void Update()
    {
        if (!TryResolvePlayer()) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        float distanceFromHome = Vector2.Distance(transform.position, homePosition);

        // Check if we're outside leash range
        bool isOutsideLeash = distanceFromHome > leashDistance;

        // Check if player is within detection range AND we're not outside leash (or we're returning)
        bool canDetectPlayer = distanceToPlayer <= detectionRange && !isOutsideLeash;

        // Handle returning home behavior
        if (isOutsideLeash)
        {
            // Force return home if outside leash, regardless of player detection
            ReturnToHome();
            return;
        }

        // If we were returning but now within leash, resume normal behavior
        if (isReturningHome && !isOutsideLeash)
        {
            isReturningHome = false;
            // Reset timers to immediately start chasing if player is in range
            thinkTimer = 0f;
            moveTimer = 0f;
        }

        // Normal chasing behavior (only if within leash range)
        if (!canDetectPlayer)
        {
            currentDirection = Vector2.zero;   // stop movement when player not detected
            return;
        }

        // Update timers
        moveTimer -= Time.deltaTime;
        thinkTimer -= Time.deltaTime;

        if (thinkTimer > 0f) return;

        if (moveTimer <= 0f || IsBlocked(currentDirection))
        {
            RecalculateDirection();
        }

        // Apply movement
        transform.position += (Vector3)(currentDirection * moveSpeed * Time.deltaTime);

        // Optional: flip sprite based on horizontal movement
        if (spriteRenderer != null && Mathf.Abs(currentDirection.x) > 0.01f)
            spriteRenderer.flipX = currentDirection.x > 0f;
    }

    private void RecalculateDirection()
    {
        thinkTimer = thinkTime;      // brief pause to feel mechanical
        moveTimer = maxMoveTime;     // commit to next move

        Vector2 predictedPlayerPos = (Vector2)player.position;

        // Predictive targeting if player has Rigidbody2D
        if (playerRb != null)
        {
            predictedPlayerPos += Vector2.ClampMagnitude(playerRb.velocity * maxMoveTime, maxPredictionDistance);
        }

        Vector2 delta = predictedPlayerPos - (Vector2)transform.position;

        if (delta.magnitude < 0.01f)
        {
            currentDirection = Vector2.zero;
            return;
        }

        // Decide which axis to move along
        Vector2 newDirection = delta.normalized;

        // Check if blocked diagonally
        if (IsBlocked(newDirection))
        {
            // fallback: move along individual axes
            Vector2 xDir = new Vector2(newDirection.x, 0f).normalized;
            Vector2 yDir = new Vector2(0f, newDirection.y).normalized;

            if (!IsBlocked(xDir))
                newDirection = xDir;
            else if (!IsBlocked(yDir))
                newDirection = yDir;
            else
                newDirection = Vector2.zero; // fully blocked
        }

        currentDirection = newDirection;
    }

    // Checks for obstacles considering pass-through priority
    private bool IsBlocked(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return false;

        float checkDistance = 0.6f;

        RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, direction, checkDistance);

        foreach (var hit in hits)
        {
            if (hit.collider == null)
                continue;

            int layer = hit.collider.gameObject.layer;

            if (((1 << layer) & passThroughLayer) != 0)
                continue;   // ignore pass-through

            if (((1 << layer) & blockingLayer) != 0)
                return true; // blocked by solid
        }

        return false;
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

        // Check if path home is blocked
        if (IsBlocked(desiredDirection))
        {
            // Try alternative directions (prefer horizontal/vertical)
            Vector2 xDir = new Vector2(Mathf.Sign(toHome.x), 0f).normalized;
            Vector2 yDir = new Vector2(0f, Mathf.Sign(toHome.y)).normalized;

            if (!IsBlocked(xDir))
                desiredDirection = xDir;
            else if (!IsBlocked(yDir))
                desiredDirection = yDir;
            else
                desiredDirection = Vector2.zero;
        }

        // Smooth turning towards home
        if (desiredDirection != Vector2.zero)
            currentDirection = Vector2.Lerp(currentDirection, desiredDirection, turnSpeed * Time.deltaTime);

        // Apply return movement (slower than chasing)
        transform.position += (Vector3)(currentDirection * returnSpeed * Time.deltaTime);

        // Optional: flip sprite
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
        playerRb = player.GetComponent<Rigidbody2D>();
        return true;
    }

    // Optional: Visualize leash range in editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(homePosition, leashDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}