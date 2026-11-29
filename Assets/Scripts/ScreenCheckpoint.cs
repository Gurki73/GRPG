using UnityEngine;

public class ScreenCheckpoint : MonoBehaviour
{
     public int checkpointIndex = -1; 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
          EventManager2.TriggerScreenCheckpointReached(checkpointIndex, true);
        }
    }
}

