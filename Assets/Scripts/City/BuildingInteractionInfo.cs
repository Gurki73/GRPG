using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Unity.VisualScripting;
using System;


public enum PreviewSchedule
{
    Always,
    Morning,
    Afternoon,
    Day,
    Night,
    EventOnly
}

public static class PreviewScheduleExtensions
{
    public static bool IsOpenAt(this PreviewSchedule schedule, DayTime time)
    {
        switch (schedule)
        {
            case PreviewSchedule.Always:
                return true;
            case PreviewSchedule.Morning:
                return time == DayTime.Sunrise || time == DayTime.Morning;
            case PreviewSchedule.Afternoon:
                return time == DayTime.Noon || time == DayTime.Afternoon;
            case PreviewSchedule.Day:
                return time == DayTime.Sunrise ||
                       time == DayTime.Morning ||
                       time == DayTime.Noon ||
                       time == DayTime.Afternoon ||
                       time == DayTime.Sunset;
            case PreviewSchedule.Night:
                return time == DayTime.Night || time == DayTime.Evening;
            case PreviewSchedule.EventOnly:
                return false;
            default:
                return false;
        }
    }
}

[System.Serializable]
public class PreviewRequirements
{
    // opening hours ( always,Morning,afterNoon,Day,Night )
    public PreviewSchedule previewSchedule = PreviewSchedule.Always;
    // charm (-12 shady to 12 (fanny) for blackmarket, golfcourse, club/disco, etc. )
    // owenership->  Deed from partymember or to sell for a key 
}


[System.Serializable]
public class BuildingInteractionInfo
{
    public BuildingInteractionData exitInteraction;
    public string BuildingId;
    public string BuildingName;
    public string SpawnedObjectName;
    public string CollectionArrayName;
    public int ArrayIndex;
    public int InstanceNumber;

    public int duration; // 0 = no time, 1 = fast , 2 = medium, 3 = long

    public PreviewRequirements previewRequirements;

    public Vector3Int OriginTile;
    public Vector2Int FootprintSize;
    public BuildingData Data;
    public Location location;

    public override string ToString()
    {
        return string.IsNullOrEmpty(BuildingName) ? BuildingId : $"{BuildingName} ({BuildingId})";
    }
}

public enum InteractionKind { BorderCrossing, Airport, Harbour }
public enum InteractionDuration { Short, Medium, Long }

[CreateAssetMenu(menuName = "CityBuilder/Building Interaction", fileName = "Interaction_")]
public class BuildingInteractionData : ScriptableObject
{
    public InteractionKind kind;
    public Location targetLocation;      // for BorderCrossing
    public string displayName;

    [Header("Opening Hours (24h)")]
    public int openHour = 8;
    public int closeHour = 22;

    [Header("Cost / Duration")]
    public int priceMin = 0;
    public int priceMax = 0;
    public InteractionDuration duration = InteractionDuration.Medium;
}

