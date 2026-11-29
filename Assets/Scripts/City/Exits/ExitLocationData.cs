using System.Collections.Generic;
using UnityEngine;

public enum AirportReach { None, Continental, Intercontinental }

[System.Serializable]
public class ExitLocationData
{
    public ExitType exitType;
    public ExitDirection direction;
    public Vector2Int gridPosition;
    public Vector2Int footprint = Vector2Int.one;
    public string targetCityName;
    public bool isActive = true;

    // new
    public Location neighbour;            // border control
    public AirportReach airportReach;     // airport
    public Vector2Int streetSeedCell = new Vector2Int(-1, -1);
}