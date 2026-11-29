using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingSpot : MonoBehaviour
{
    public Vector3 positionWater;
    public Vector3 positionShore; // Renamed from 'postionWater'
    public bool isShoreSpot;
    public FishingIndicatorManager.SpotQuality quality;
    public FishingIndicatorManager.IndicatorType indicatorType;
    public bool isReal; // For real vs fake spot
}
