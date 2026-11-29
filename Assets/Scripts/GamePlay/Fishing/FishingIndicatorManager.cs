using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingIndicatorManager : MonoBehaviour
{
    public enum SpotQuality { Empty, Bad, Mediocre, Good, Great }
    public enum IndicatorType { Real, Fake }
    public enum Waterbody { pond, river, sea, swamp }

    private Dictionary<SpotQuality, float> chances = new Dictionary<SpotQuality, float>
    {
        { SpotQuality.Empty, 0.0f },
        { SpotQuality.Bad, 0.1f },
        { SpotQuality.Mediocre, 0.3f },
        { SpotQuality.Good, 0.6f },
        { SpotQuality.Great, 0.9f }
    };


    public Waterbody waterbody;

    public List<FishingSpot> fishingSpots;

    public GameObject[] indicators;
    public GameObject[] distractions ;

    // Spawning indicators based on difficulty
    public void SpawnIndicators(int difficultyLevel)
    {
        int fakeIndicatorCount = difficultyLevel;  // More clutter with higher difficulty

        // for (int i = 0; i < fishingSpots.Count; i++)
        // {
        //     // Set as fake based on difficulty and randomness
        //     fishingSpots[i].isReal = Random.value >= fakeIndicatorCount / 10f;  // Higher difficulty means more fake spots
        //     ShowIndicator(spot);
        // }
    }

    // Show indicator based on whether the spot is real or fake
    public void ShowIndicator(FishingSpot spot)
    {
        if (spot.isReal)
        {
            ShowRealIndicator(spot);
        }
        else
        {
            ShowFakeIndicator(spot);
        }
    }

    // Show real indicator (e.g., bubbles, shadows, etc.)
    public void ShowRealIndicator(FishingSpot spot)
    {
        // Logic for spawning real indicators (bubbles, seagulls, etc.)
        Debug.Log($"Showing REAL indicator at {spot.positionWater} with quality {spot.quality}");
        // Instantiate based on quality or type...
    }

    // Show fake indicator (e.g., false bubbles, trash, etc.)
    public void ShowFakeIndicator(FishingSpot spot)
    {
        // Logic for spawning fake indicators (e.g., trash, fake bubbles)
        Debug.Log($"Showing FAKE indicator at {spot.positionWater} (decoy)");
        // Instantiate fake indicator here...
    }
}
