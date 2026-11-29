using UnityEngine;

[CreateAssetMenu(fileName = "NewPlaneData", menuName = "Plane/PlaneData", order = 1)]
public class PlaneData : ScriptableObject
{
    // Plane visual
    public Sprite planeSprite;

    // Speed characteristics
    public float minSpeed = 2f;      // Minimum speed the plane can go
    public float maxSpeed = 10f;     // Maximum speed the plane can reach
    public float thrustPower = 5f;   // How fast plane accelerates when thrust is applied
    public float acceleration = 2f;  // Rate of acceleration

    // Nose angle
    public float minNoseAngle = -30f; // Minimum downward tilt
    public float maxNoseAngle = 30f;  // Maximum upward tilt

    // Uplift & downward force characteristics
    public float upliftSpeedAngleRatio = 0.3f; // At 30% max speed with a certain angle, uplift cancels gravity
    public float downwardPull = 1f;            // Constant downward force (gravity simulation)
    public float drag = 0.1f;                  // How fast speed decays without thrust
}
