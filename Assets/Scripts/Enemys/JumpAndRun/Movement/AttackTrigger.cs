using UnityEngine;

public class AttackTrigger : MonoBehaviour
{
    private Transform player;

    [Header("Gaze Pattern")]
    public float gazeSwitchInterval = 2f;
    public bool startFacingRight = true;

    [Header("Detection - Front")]
    public float frontRange = 5f;
    public float frontAngle = 40f;

    [Header("Detection - Back")]
    public float backRange = 2f;
    public float backAngle = 120f;

    [Header("Attack Timing")]
    public int postFlipAttackDelayFrames = 8;
    public float attackCooldown = 1f;

    private Vector2 gazeDirection;
    private float gazeTimer;
    private int attackDelayFrames;
    private float cooldownTimer;

    private IAttack attack;

    private void Awake()
    {
        TryResolvePlayer();
        attack = GetComponent<IAttack>();
        gazeDirection = startFacingRight ? Vector2.right : Vector2.left;
    }

    private void Update()
    {
        if (!TryResolvePlayer())
            return;

        HandleGazePattern();
        HandleDetection();

        if (attackDelayFrames > 0)
            attackDelayFrames--;

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void HandleGazePattern()
    {
        gazeTimer += Time.deltaTime;

        if (gazeTimer >= gazeSwitchInterval)
        {
            gazeDirection *= -1;
            gazeTimer = 0f;
        }
    }

    private void HandleDetection()
    {
        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance <= 0.01f)
            return;

        float angle = Vector2.Angle(gazeDirection, toPlayer);

        bool inFront = distance <= frontRange && angle <= frontAngle * 0.5f;
        bool inBack = distance <= backRange && angle >= 180f - backAngle * 0.5f;

        if (inBack)
        {
            FlipTowardsPlayer(toPlayer);
            return;
        }

        if (inFront)
        {
            TryAttack();
        }
    }

    private void FlipTowardsPlayer(Vector2 toPlayer)
    {
        gazeDirection = toPlayer.normalized;
        attackDelayFrames = postFlipAttackDelayFrames;
    }

    private void TryAttack()
    {
        if (attack == null)
            return;

        if (attackDelayFrames > 0)
            return;

        if (cooldownTimer > 0f)
            return;

        attack.Run(transform.position, player.position);
        cooldownTimer = attackCooldown;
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
