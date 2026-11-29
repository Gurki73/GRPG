using System.Collections.Generic;
using UnityEngine;

// public enum AirportReach { None, Continental, Intercontinental }

public class AirportManager : MonoBehaviour
{
    public static AirportManager Instance { get; private set; }

    [Tooltip("Intercontinental hubs. Everything else with hasAirport=true is Continental.")]
    public Location[] intercontinentalHubs;

    private HashSet<Location> hubSet;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        RebuildCache();
    }

    private void RebuildCache()
    {
        hubSet = new HashSet<Location>();
        if (intercontinentalHubs != null)
            foreach (var l in intercontinentalHubs)
                if (l != null) hubSet.Add(l);
    }

    public AirportReach GetReach(Location loc)
    {
        if (loc == null || !loc.hasAirport) return AirportReach.None;
        return hubSet != null && hubSet.Contains(loc)
            ? AirportReach.Intercontinental
            : AirportReach.Continental;
    }

    /// <summary>
    /// Intercontinental → Continental hubs on same continent + all other Intercontinental hubs.
    /// Continental      → Continental hubs on same continent.
    /// </summary>
    public IEnumerable<Location> GetDestinations(Location from, IEnumerable<Location> all)
    {
        AirportReach fromReach = GetReach(from);
        if (fromReach == AirportReach.None) yield break;

        foreach (var loc in all)
        {
            if (loc == null || loc == from) continue;
            AirportReach r = GetReach(loc);
            if (r == AirportReach.None) continue;

            if (fromReach == AirportReach.Continental)
            {
                if (r == AirportReach.Continental && loc.Conti == from.Conti)
                    yield return loc;
            }
            else // Intercontinental
            {
                if (r == AirportReach.Continental && loc.Conti == from.Conti)
                    yield return loc;
                else if (r == AirportReach.Intercontinental)
                    yield return loc;
            }
        }
    }
}