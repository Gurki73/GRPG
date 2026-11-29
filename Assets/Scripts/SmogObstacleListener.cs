using UnityEngine;

public class SmogObstacleListener : MonoBehaviour
{
    public int obstacleIndex; // Individual index for each obstacle

    private ParticleSystem[] particleSystems;

    private void Start()
    {
        // Get all ParticleSystem components attached to this GameObject
        particleSystems = GetComponentsInChildren<ParticleSystem>();

        // Subscribe to the event triggered when a cave checkpoint is reached
        EventManager2.OnCaveCheckpointReached += HandleCaveCheckpointReached;
    }

    private void OnDestroy()
    {
        // Unsubscribe from the event when this GameObject is destroyed
        EventManager2.OnCaveCheckpointReached -= HandleCaveCheckpointReached;
    }

    private void HandleCaveCheckpointReached(int index, bool movingLeft)
    {
        if (index == obstacleIndex)
        {
            // If the index matches, start the particle systems
            foreach (ParticleSystem ps in particleSystems)
            {
                ps.Play();
            }
        }
        else
        {
            // If the index doesn't match, stop the particle systems
            foreach (ParticleSystem ps in particleSystems)
            {
                ps.Stop();
            }
        }
    }
}
