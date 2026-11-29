using UnityEngine;
using System.Collections;

public class DropperHazard : MonoBehaviour
{
    public enum DropMode
    {
        SpawnPrefab,
        DropSelf
    }

    private Transform player;

    [Header("Detection (Downward Cone)")]
    public float detectionRange = 5f;
    [Range(0f, 180f)]
    public float detectionAngle = 45f;

    [Header("Drop Settings")]
    public DropMode dropMode = DropMode.SpawnPrefab;

    [Range(0f, 1f)]
    public float dropChance = 1f;

    public GameObject dropPrefab;
    public Vector2 initialForce = Vector2.zero;
    public float cooldown = 2f;

    [Header("Anticipation")]
    public int wiggleCount = 2;
    public float wiggleDuration = 0.15f;
    public float wiggleMagnitude = 0.1f;

    [Header("Self Drop Lifetime")]
    public float selfLifetime = 1.2f;

    private bool isBusy;
    private float cooldownTimer;
    private Vector3 originalPosition;
    private Rigidbody2D selfRb;

    private void Start()
    {
        originalPosition = transform.localPosition;
        selfRb = GetComponent<Rigidbody2D>();

        if (dropMode == DropMode.DropSelf && selfRb != null)
        {
            selfRb.bodyType = RigidbodyType2D.Kinematic; // prevent falling immediately
        }
    }

    private void Awake()
    {
        TryResolvePlayer();
    }

    private void Update()
    {
        if (!TryResolvePlayer())
            return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            return;
        }

        if (!isBusy && PlayerInCone())
        {
            StartCoroutine(DropSequence());
        }
    }

    private bool PlayerInCone()
    {
        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance > detectionRange)
            return false;

        float angle = Vector2.Angle(Vector2.down, toPlayer);
        return angle <= detectionAngle * 0.5f;
    }

    private IEnumerator DropSequence()
    {
        isBusy = true;

        for (int i = 0; i < wiggleCount; i++)
            yield return StartCoroutine(Wiggle());

        if (Random.value <= dropChance)
        {
            ExecuteDrop();
        }

        cooldownTimer = cooldown;
        isBusy = false;
    }

    private IEnumerator Wiggle()
    {
        float elapsed = 0f;

        while (elapsed < wiggleDuration)
        {
            float offset = Mathf.Sin(elapsed * 50f) * wiggleMagnitude;
            transform.localPosition = originalPosition + new Vector3(offset, 0f, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
    }

    private void ExecuteDrop()
    {
        if (dropMode == DropMode.SpawnPrefab)
        {
            if (dropPrefab == null)
                return;

            GameObject drop = Instantiate(dropPrefab, transform.position, Quaternion.identity);
            Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
            drop.SetActive(true);

            if (rb != null)
                rb.AddForce(initialForce, ForceMode2D.Impulse);
        }
        else if (dropMode == DropMode.DropSelf)
        {
            if (selfRb == null)
            {
                Debug.LogWarning("DropSelf mode requires a Rigidbody2D on this object.");
                return;
            }

            selfRb.bodyType = RigidbodyType2D.Dynamic;
            selfRb.AddForce(initialForce, ForceMode2D.Impulse);

            StartCoroutine(SelfDestructAfterTime());

            enabled = false; // disable dropper logic
        }

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Vector3 origin = transform.position;
        Quaternion leftRot = Quaternion.Euler(0, 0, detectionAngle * 0.5f);
        Quaternion rightRot = Quaternion.Euler(0, 0, -detectionAngle * 0.5f);

        Vector3 leftDir = leftRot * Vector3.down;
        Vector3 rightDir = rightRot * Vector3.down;

        Gizmos.DrawLine(origin, origin + leftDir * detectionRange);
        Gizmos.DrawLine(origin, origin + rightDir * detectionRange);
    }

    private IEnumerator SelfDestructAfterTime()
    {
        yield return new WaitForSeconds(selfLifetime - 0.2f);

        float t = 0f;
        Vector3 startScale = transform.localScale;

        while (t < 0.2f)
        {
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / 0.2f);
            t += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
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
