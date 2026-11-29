using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Add these enums at the top of your file or in a separate file
public enum ExitType
{
    BorderControl,
    Harbour,
    Airport
}

public enum ExitDirection
{
    North,
    East,
    South,
    West
}

[System.Serializable]
public class ExitData
{
    public ExitType type;
    public ExitDirection direction;
    public string targetCity; // For border controls - which city this connects to
    public Vector2Int gridPosition; // The position on the city grid
}

public class ExitComponent : MonoBehaviour
{
    [SerializeField] private BorderControlView borderView;
    [SerializeField] private HarbourView harbourView;
    [SerializeField] private AirportView airportView;

    public ExitLocationData Data { get; private set; }

    public void Initialize(ExitLocationData data, Location cityLocation)
    {
        Data = data;
        if (borderView != null) borderView.Initialize(data, cityLocation);
        if (harbourView != null) harbourView.Initialize(data);
        if (airportView != null) airportView.Initialize(data, cityLocation);
    }
}

[CreateAssetMenu(menuName = "CityBuilder/Exit Locations", fileName = "ExitLocations")]
public class ExitLocationsSO : ScriptableObject
{
    public List<ExitLocationData> exitLocations = new List<ExitLocationData>();
}

