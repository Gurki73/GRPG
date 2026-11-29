using UnityEngine;

public class CollisionDespawner : MonoBehaviour
{
    public string despawnTag = "SeamCover";

    public LayerMask despawnLayer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(despawnTag) || (despawnLayer.value & (1 << other.gameObject.layer)) > 0)
        {
            Destroy(gameObject);
        }
    }
}

