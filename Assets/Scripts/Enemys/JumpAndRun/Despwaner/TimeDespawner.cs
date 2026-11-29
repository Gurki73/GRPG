using UnityEngine;

public class TimeDespawner : MonoBehaviour
{
    public float lifetime = 5f;

    private void OnEnable()
    {
        Invoke(nameof(Despawn), lifetime);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Despawn()
    {
        // If using pooling, call pool return; otherwise Destroy
        Destroy(gameObject);
    }
}

