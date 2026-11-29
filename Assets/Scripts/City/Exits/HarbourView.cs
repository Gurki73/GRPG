using UnityEngine;

public class HarbourView : MonoBehaviour
{
    [Header("Anchors (child transforms on the prefab)")]
    public Transform shipSpawnPoint;
    public Transform fisherboatSpawnPoint;
    public Transform fishmongerSpawnPoint;

    public ExitLocationData Data { get; private set; }

    public void Initialize(ExitLocationData d) => Data = d;
}
