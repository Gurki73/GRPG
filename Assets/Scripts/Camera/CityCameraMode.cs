using UnityEngine;

public class CityCameraMode : ICameraMode
{
    private Vector3 velocity;
    private float smoothTime = 0.15f;
    private Vector3 focusOffset = Vector3.zero;   // set from player feet offset if needed

    public void ResetVelocity() => velocity = Vector3.zero;
    public void SetSmoothTime(float t) => smoothTime = Mathf.Max(0.01f, t);
    public void SetFocusOffset(Vector3 offset) => focusOffset = offset;

    public Vector3 GetCameraPosition(CameraHandler cam)
    {
        if (cam == null || cam.PlayerPosition == null)
            return cam != null ? cam.transform.position : Vector3.zero;

        Vector3 current = cam.transform.position;
        Vector3 target = cam.PlayerPosition.position + focusOffset;
        target.z = CameraHandler.CameraZ;

        return Vector3.SmoothDamp(
            current, target, ref velocity,
            smoothTime, Mathf.Infinity, Time.deltaTime);
    }
}


