using UnityEngine;

public class FleeingEnemy : MonoBehaviour
{
    [Header("Player")]
    private Transform player;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float detectionRange = 12f;

    [Header("Panic Dash Settings")]
    [SerializeField] private bool usePanicDash = true;
    [SerializeField] private float panicDistance = 2f;          // Distance at which panic triggers
    [SerializeField] private float dashSpeedMultiplier = 2f;
    [SerializeField] private float dashLockTime = 0.4f;

    [Header("Direction Change Delay")]
    [SerializeField] private float turnDelay = 0.2f;

    [Header("Optional Despawn")]
    [SerializeField] private float despawnDistance = 15f;

    [Header("Collision With Player")]
    [SerializeField] private bool destroyOnPlayerHit = false;

    private SpriteRenderer spriteRenderer;

    private float currentSpeed;
    private float dashTimer;
    private float turnTimer;

    private int currentDirection = 1;
    private int desiredDirection = 1;

    private bool isDashing;
    private bool moveTowardsPlayer;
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
        HandleDespawn();
    }

    private void HandleMovement()
    {
        float distance = Mathf.Abs(player.position.x - transform.position.x);

        if (distance > detectionRange) return;

        desiredDirection = (player.position.x > transform.position.x)
            ? (moveTowardsPlayer ? 1 : -1)
            : (moveTowardsPlayer ? -1 : 1);

        // Panic dash if player is close
        if (usePanicDash && distance <= panicDistance && !isDashing)
        {
            StartDash();
        }

        // Lock direction during dash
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

        currentSpeed = (isDashing)
            ? moveSpeed * dashSpeedMultiplier
            : moveSpeed;

        transform.position += Vector3.right * currentDirection * currentSpeed * Time.deltaTime;

        spriteRenderer.flipX = currentDirection < 0;
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimer = dashLockTime;
        currentDirection = desiredDirection; // lock flee direction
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

    private void HandleDespawn()
    {
        if (Mathf.Abs(player.position.x - transform.position.x) > despawnDistance)
        {
            if (poolItem != null)
                poolItem.ReturnToPool();
            else
                Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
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
        Debug.Log("Fleeing enemy touched player!");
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

    public void ConfigureSpawnBehavior(bool shouldMoveTowardsPlayer, bool shouldMoveRight)
    {
        moveTowardsPlayer = shouldMoveTowardsPlayer;
        currentDirection = shouldMoveRight ? 1 : -1;
        desiredDirection = currentDirection;
        isDashing = false;
        dashTimer = 0f;
        turnTimer = 0f;
    }
}
