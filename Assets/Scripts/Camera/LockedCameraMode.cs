using UnityEngine;

public class LockedCameraMode : ICameraMode
{
    public Vector3 GetCameraPosition(CameraHandler cam)
    {
        // Camera completely locked - no movement at all
        // Used for: accommodation, restaurant, shops, single screens
        return cam.transform.position;
    }
}
