using UnityEngine;
using System.Collections;
public class EnemyMovement : MonoBehaviour
{
    public float speed = 5f;         // Movement speed of the enemy
    public Vector3 direction = Vector3.right;  // Direction of movement

    private void Update()
    {
        // Calculate movement based on speed and direction
        Vector3 movement = direction.normalized * speed * Time.deltaTime;
        transform.position += movement;
    }
}

public class BossPatternMovement : MonoBehaviour
{
    public float speed = 5f;
    private Vector3[] movementPattern = new Vector3[]
    {
        new Vector3(-100, 0, 0), // Move left
        new Vector3(0, 25, 0),   // Move up
        new Vector3(120, 0, 0),  // Move right
        new Vector3(0, -25, 0)   // Move down
    };

    private int currentPatternIndex = 0;
    private bool isMoving = true;

    private void Start()
    {
        StartCoroutine(FollowPattern());
    }

    private IEnumerator FollowPattern()
    {
        while (isMoving)
        {
            Vector3 targetPosition = transform.position + movementPattern[currentPatternIndex];
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                MoveTowards(targetPosition);
                yield return null; // Wait for the next frame
            }

            // Move to the next pattern
            currentPatternIndex = (currentPatternIndex + 1) % movementPattern.Length;
        }
    }

    private void MoveTowards(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
}

