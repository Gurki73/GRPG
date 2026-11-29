using UnityEngine;

[CreateAssetMenu(menuName = "Hazards/Movement/Bounce")]
public class BounceMovementConfig : MovementConfig
{
    public float moveSpeed = 2f;
    public float bounceDuration = 0.8f;
    public float[] jumpHeights = new float[] { 1f, 1f, 2f };

    [Header("Squash & Stretch (percent of original size)")]
    public float squashPercent = 0.2f; // 20% squash
    public float stretchPercent = 0.25f; // 25% stretch
    public float squashSpeed = 8f;      // how fast it interpolates
}


