using UnityEngine;

public class FollowerEnemy : MonoBehaviour
{
    private Transform player;
    private CavePoolItem poolItem;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Dash Settings")]
    [SerializeField] private bool useDash = true;
    [SerializeField] private float dashDistance = 2f;
    [SerializeField] private float dashSpeedMultiplier = 2f;
    [SerializeField] private float dashLockTime = 0.3f;   // Time direction is locked during dash

    [Header("Direction Change Delay")]
    [SerializeField] private float turnDelay = 0.2f;      // Delay before changing direction

    [Header("Despawn Settings")]
    [SerializeField] private LayerMask edgeCoverLayer;

    [Header("Collision With Player")]
    [SerializeField] private bool destroyOnPlayerHit = false;

    [SerializeField] private float detectionRange = 12f;

    private SpriteRenderer spriteRenderer;

    private float currentSpeed;
    private float dashTimer;
    private float turnTimer;

    private int currentDirection = 1;
    private int desiredDirection = 1;

    private bool isDashing;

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
        currentSpeed = moveSpeed;
        dashTimer = 0f;
        turnTimer = 0f;
        isDashing = false;
    }

    private void Update()
    {
        if (!TryResolvePlayer())
            return;

        HandleMovement();
    }

    private void HandleMovement()
    {
        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (distance > detectionRange) return;

        desiredDirection = (player.position.x > transform.position.x) ? 1 : -1;

        // DASH LOGIC
        if (useDash && distance <= dashDistance && !isDashing)
        {
            StartDash();
        }

        // Lock direction while dashing
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
                isDashing = false;
        }
        else
        {
            HandleDirectionChange();
        }

        // Apply movement
        currentSpeed = (isDashing)
            ? moveSpeed * dashSpeedMultiplier
            : moveSpeed;

        transform.position += Vector3.right * currentDirection * currentSpeed * Time.deltaTime;

        // Flip sprite
        spriteRenderer.flipX = currentDirection > 0;
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashLockTime;
        currentDirection = desiredDirection; // lock direction at dash start
    }

    private void HandleDirectionChange()
    {
        if (desiredDirection != currentDirection)
        {
            turnTimer += Time.deltaTime;

            if (turnTimer >= turnDelay)
            {
                currentDirection = desiredDirection;
                turnTimer = 0f;
            }
        }
        else
        {
            turnTimer = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & edgeCoverLayer) != 0)
        {
            if (poolItem != null)
                poolItem.ReturnToPool();
            else
                Destroy(gameObject);
            return;
        }

        if (player != null && other.transform == player)
        {
            OnPlayerHit();

            if (destroyOnPlayerHit)
            {
                if (poolItem != null)
                    poolItem.ReturnToPool();
                else
                    Destroy(gameObject);
            }
        }
    }

    private void OnPlayerHit()
    {
        Debug.Log("Enemy hit player!");
        // player.GetComponent<PlayerHealth>()?.TakeDamage(1);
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

    public void ConfigureSpawnDirection(bool shouldMoveRight)
    {
        currentDirection = shouldMoveRight ? 1 : -1;
        desiredDirection = currentDirection;
        isDashing = false;
        dashTimer = 0f;
        turnTimer = 0f;
    }
}
