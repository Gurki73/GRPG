using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Tilemaps;
using Unity.VisualScripting;
using System;

public static class BorderInteractionLookup
{
    // Populate via Resources or an inspector array — a single folder scan works fine
    private static Dictionary<Location, BuildingInteractionData> cache;

    public static BuildingInteractionData Get(Location neighbour)
    {
        if (neighbour == null) return null;
        if (cache == null) Build();
        return cache.TryGetValue(neighbour, out var d) ? d : null;
    }

    private static void Build()
    {
        cache = new Dictionary<Location, BuildingInteractionData>();
        foreach (var d in Resources.LoadAll<BuildingInteractionData>("Interactions/Borders"))
        {
            if (d.kind != InteractionKind.BorderCrossing || d.targetLocation == null) continue;
            cache[d.targetLocation] = d;
        }
    }
}

public static class HarbourInteractionLookup
{
    // Populate via Resources or an inspector array — a single folder scan works fine
    private static Dictionary<Location, BuildingInteractionData> cache;

    public static BuildingInteractionData Get(Location neighbour)
    {
        if (neighbour == null) return null;
        if (cache == null) Build();
        return cache.TryGetValue(neighbour, out var d) ? d : null;
    }

    private static void Build()
    {
        cache = new Dictionary<Location, BuildingInteractionData>();
        foreach (var d in Resources.LoadAll<BuildingInteractionData>("Interactions/Harbours"))
        {
            if (d.kind != InteractionKind.Harbour || d.targetLocation == null) continue;
            cache[d.targetLocation] = d;
        }
    }
}

public static class AirportInteractionLookup
{
    // Populate via Resources or an inspector array — a single folder scan works fine
    private static Dictionary<Location, BuildingInteractionData> cache;

    public static BuildingInteractionData Get(Location neighbour)
    {
        if (neighbour == null) return null;
        if (cache == null) Build();
        return cache.TryGetValue(neighbour, out var d) ? d : null;
    }

    private static void Build()
    {
        cache = new Dictionary<Location, BuildingInteractionData>();
        foreach (var d in Resources.LoadAll<BuildingInteractionData>("Interactions/Harbours"))
        {
            if (d.kind != InteractionKind.Harbour || d.targetLocation == null) continue;
            cache[d.targetLocation] = d;
        }
    }
}


