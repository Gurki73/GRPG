using UnityEngine;

public class BoundsDespawner : MonoBehaviour
{
    public Vector2 minBounds;
    public Vector2 maxBounds;

    private void Update()
    {
        Vector3 pos = transform.position;
        if (pos.x < minBounds.x || pos.x > maxBounds.x || pos.y < minBounds.y || pos.y > maxBounds.y)
        {
            Destroy(gameObject);
        }
    }
}
