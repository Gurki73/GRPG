using System.Collections.Generic;
using UnityEngine;

public enum HandGesture { MuscularFlexing, VictorySign, ThreeFingersOut, OkSign, FlatHand, Fist1, Pointing, GunGesture, Fist2, ThumbUp, CupHand }

public class HandGesturesController : MonoBehaviour
{
    public SpriteRenderer handRenderer;
    public Sprite muscularFlexingSprite;
    public Sprite victorySignSprite;
    public Sprite threeFingersOutSprite;
    public Sprite okSignSprite;
    public Sprite flatHandSprite;
    public Sprite fist1Sprite;
    public Sprite pointingSprite;
    public Sprite gunGestureSprite;
    public Sprite fist2Sprite;
    public Sprite thumbUpSprite;
    public Sprite cupHandSprite;

    private Dictionary<HandGesture, Sprite> gestureSpriteMap; // Dictionary to hold the mapping

    void Start()
    {
        // Initialize the dictionary with enum keys and corresponding sprite values
        gestureSpriteMap = new Dictionary<HandGesture, Sprite>
        {
            { HandGesture.MuscularFlexing, muscularFlexingSprite },
            { HandGesture.VictorySign, victorySignSprite },
            { HandGesture.ThreeFingersOut, threeFingersOutSprite },
            { HandGesture.OkSign, okSignSprite },
            { HandGesture.FlatHand, flatHandSprite },
            { HandGesture.Fist1, fist1Sprite },
            { HandGesture.Pointing, pointingSprite },
            { HandGesture.GunGesture, gunGestureSprite },
            { HandGesture.Fist2, fist2Sprite },
            { HandGesture.ThumbUp, thumbUpSprite },
            { HandGesture.CupHand, cupHandSprite }
        };
    }

    public void SetHandGesture(HandGesture gesture)
    {
        if (handRenderer == null) return;

        if (gestureSpriteMap == null) return;

        if (gestureSpriteMap.TryGetValue(gesture, out Sprite sprite))
        {
            handRenderer.sprite = sprite;
        }

        if (gestureSpriteMap.ContainsKey(gesture))
        {
            handRenderer.sprite = gestureSpriteMap[gesture]; // Set sprite based on the dictionary lookup
        }
        else
        {
            Debug.LogWarning("Unknown hand gesture: " + gesture);
        }
    }
}
