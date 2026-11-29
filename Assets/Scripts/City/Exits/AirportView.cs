using UnityEngine;

public class AirportView : MonoBehaviour
{
    [Header("Anchors")]
    public Transform planeSpawnPoint;

    public ExitLocationData Data { get; private set; }
    public AirportReach Reach { get; private set; }

    public void Initialize(ExitLocationData d, Location cityLocation)
    {
        Data = d;
        Reach = d != null ? d.airportReach : AirportReach.None;
    }
}