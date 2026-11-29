using UnityEngine;

public class CombatCameraMode : ICameraMode
{
    private Vector3 originalPosition;
    private bool isShaking = false;
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;

    public Vector3 GetCameraPosition(CameraHandler cam)
    {
        // Combat camera is static - no following
        // Just return current position (handles shake effects)
        return cam.transform.position;
    }

    // Called from CameraHandler for shake effects
    public void TriggerShake(float duration, float magnitude)
    {
        isShaking = true;
        shakeDuration = duration;
        shakeMagnitude = magnitude;
        originalPosition = CameraHandler.Instance.transform.position;
    }

    public void UpdateShake(CameraHandler cam)
    {
        if (!isShaking) return;

        if (shakeDuration > 0)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            cam.transform.localPosition = originalPosition + new Vector3(x, y, 0);
            shakeDuration -= Time.deltaTime;
        }
        else
        {
            isShaking = false;
            cam.transform.position = originalPosition;
        }
    }
}