using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class BouncingEnemy : MonoBehaviour
{
    [Header("References")]
    private Transform player;
    private Collider2D enemyCollider;

    [Header("Horizontal Movement")]
    public float moveSpeed = 2f;
    public Vector2 moveDirection = Vector2.left;

    [Header("Bounce Settings")]
    public float bounceDuration = 0.8f;
    public float[] jumpHeights = new float[] { 1f, 1f, 2f };

    [Header("Squash & Stretch (from config)")]
    private float squashAmount;
    private float stretchAmount;
    private float squashSpeed;

    private float bounceTimer;
    private int currentJumpIndex;
    private float baseY;
    private Vector3 originalScale;

    void Start()
    {
        TryResolvePlayer();
        enemyCollider = GetComponent<Collider2D>();
        baseY = transform.position.y;
        originalScale = transform.localScale;
    }

    public void Configure(MovementConfig config)
    {
        var bounce = config as BounceMovementConfig;
        if (bounce == null)
            return;

        // Movement
        moveSpeed = bounce.moveSpeed;
        bounceDuration = bounce.bounceDuration;
        jumpHeights = bounce.jumpHeights;

        // Squash/stretch
        squashAmount = bounce.squashPercent;
        stretchAmount = bounce.stretchPercent;
        squashSpeed = bounce.squashSpeed;
    }

    void Update()
    {
        TryResolvePlayer();
        HandleBounce();
        HandleHorizontalMovement();
        CheckPlayerCollision();
    }

    void HandleHorizontalMovement()
    {
        transform.position += (Vector3)(moveDirection.normalized * moveSpeed * Time.deltaTime);
    }

    void HandleBounce()
    {
        if (jumpHeights.Length == 0) return;

        bounceTimer += Time.deltaTime;
        float normalizedTime = bounceTimer / bounceDuration;
        float height = jumpHeights[currentJumpIndex];

        // Smooth sine arc bounce
        float yOffset = Mathf.Sin(normalizedTime * Mathf.PI) * height;
        transform.position = new Vector3(transform.position.x, baseY + yOffset, transform.position.z);

        // Squash & stretch relative to original size
        ApplySquashStretch(normalizedTime);

        if (bounceTimer >= bounceDuration)
        {
            bounceTimer = 0f;
            currentJumpIndex = (currentJumpIndex + 1) % jumpHeights.Length;
        }
    }

    void ApplySquashStretch(float normalizedTime)
    {
        float stretchFactor = Mathf.Sin(normalizedTime * Mathf.PI);

        float xScale = originalScale.x * (1f + stretchFactor * stretchAmount);
        float yScale = originalScale.y * (1f - stretchFactor * stretchAmount);

        // Extra squash near ground
        if (normalizedTime < 0.1f || normalizedTime > 0.9f)
        {
            xScale = originalScale.x * (1f + squashAmount);
            yScale = originalScale.y * (1f - squashAmount);
        }

        Vector3 targetScale = new Vector3(xScale, yScale, 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * squashSpeed);
    }

    void CheckPlayerCollision()
    {
        if (player == null) return;

        Collider2D playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider == null) return;

        if (enemyCollider.bounds.Intersects(playerCollider.bounds))
        {
            Debug.Log("Player Hit!");
            // Call player damage / friend event here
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
}
