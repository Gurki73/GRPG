using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "WeatherLookupTable", menuName = "Weather/Weather Lookup Table")]
public class WeatherLookupTable : ScriptableObject
{
    public Dictionary<Location, Dictionary<int, WeatherCondition>> WeatherData = new Dictionary<Location, Dictionary<int, WeatherCondition>>();
}
