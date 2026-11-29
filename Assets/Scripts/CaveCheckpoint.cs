using UnityEngine;

public class CaveCheckpoint : MonoBehaviour
{

     public int checkpointIndex = -1;  
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           EventManager2.TriggerCaveCheckpointReached(checkpointIndex, true);
        }
    }
}