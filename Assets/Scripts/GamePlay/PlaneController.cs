using UnityEngine;

public class PlaneController : MonoBehaviour
{
    public PlaneData planeData; // Reference to the ScriptableObject

    public Transform Ground;
    public GameObject gO_Plane;
    private float currentSpeed;
    private float currentNoseAngle;

    private void Start()
    {
        currentSpeed = planeData.minSpeed;
    }

    private void Update()
    {
        HandleInput();
        ApplyMovement();
    }

    // implement taskbar
    // warn (blink) if speed is to slow for Nose Angle
    // warn if Attiduede is to low
    // add function to change plane 
    // add obstacles (birds, other planes etc)
    // add difficulty level

    void HandleInput()
    {
        // Get inputs for thrust and nose angle adjustment
        float thrustInput = Input.GetAxis("Horizontal");  // Left/Right arrows for thrust
        float verticalInput = Input.GetAxis("Vertical");  // Up/Down arrows for nose tilt

        // Thrust - modify speed
        if (thrustInput > 0)
        {
            currentSpeed += thrustInput * planeData.thrustPower * Time.deltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, planeData.minSpeed, planeData.maxSpeed);
        }
        else
        {
            // Decelerate when no thrust is applied
            currentSpeed -= planeData.drag * Time.deltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, planeData.minSpeed, planeData.maxSpeed);
        }

        // Nose angle adjustment
        currentNoseAngle += verticalInput * planeData.acceleration * Time.deltaTime;
        currentNoseAngle = Mathf.Clamp(currentNoseAngle, planeData.minNoseAngle, planeData.maxNoseAngle);
    }

    void ApplyMovement()
    {
        // Calculate vertical movement based on speed and nose angle
        float verticalMovement = CalculateVerticalMovement();

        // Apply horizontal movement based on current speed
        Vector3 movement = new Vector3(currentSpeed * Time.deltaTime, verticalMovement * Time.deltaTime, 0);
        transform.position += movement;

        // Apply rotation to the plane based on nose angle
        transform.rotation = Quaternion.Euler(0, 0, currentNoseAngle);
    }

    float CalculateVerticalMovement()
    {
        // Determine how speed and nose angle affect vertical movement
        float verticalMovement = currentNoseAngle * planeData.upliftSpeedAngleRatio;

        // If plane is moving at lower speed, uplift is less effective
        if (currentSpeed < planeData.maxSpeed * planeData.upliftSpeedAngleRatio)
        {
            verticalMovement *= (currentSpeed / (planeData.maxSpeed * planeData.upliftSpeedAngleRatio));
        }

        // Apply downward pull (gravity)
        verticalMovement -= planeData.downwardPull * Time.deltaTime;

        return verticalMovement;
    }


}

