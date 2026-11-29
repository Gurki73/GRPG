using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SideScrollerCameraMode : ICameraMode
{
    private Vector3 velocity;
    private float smoothTime = 0.15f;
    public void ResetVelocity() => velocity = Vector3.zero;

    public Vector3 GetCameraPosition(CameraHandler cam)
    {
        if (cam == null || cam.PlayerPosition == null)
            return cam != null ? cam.transform.position : Vector3.zero;

        Vector3 current = cam.transform.position;
        Vector3 target = cam.PlayerPosition.position;
        target.y = current.y;              // lock Y — correct
        target.z = CameraHandler.CameraZ;  // unify Z

        return Vector3.SmoothDamp(
            current, target, ref velocity,
            smoothTime, Mathf.Infinity, Time.deltaTime);
    }
}

