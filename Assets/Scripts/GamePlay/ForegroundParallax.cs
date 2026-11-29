using UnityEngine;

public class ForegroundParallax : MonoBehaviour
{
    private float foregroundSpeedMultiplier1 = 0.85f;
    private float foregroundSpeedMultiplier2 = 0.5f;

    private float scaler = 0.005f;
    private Camera mainCamera;

    private Transform Layer1;
    private Transform Layer2;

    private void Start()
    {
        transform.localScale = new Vector3(0.5f * SpriteManager.GetScreenSize().x, 0.5f * SpriteManager.GetScreenSize().y, 1f);
        mainCamera = Camera.main;
        Layer1 = transform.Find("Layer1");
        Layer2 = transform.Find("Layer2");
    }

    private void Update()
    {
        if (mainCamera == null) return;

        Vector3 currentCameraPosition = mainCamera.transform.position;
        float deltaX = currentCameraPosition.x - transform.position.x;

        MoveForeground(deltaX);
    }

    private void MoveForeground(float deltaX)
    {
        float layer1Movement = deltaX * foregroundSpeedMultiplier1;
        float layer2Movement = deltaX * foregroundSpeedMultiplier2;

        MoveLayer(Layer1, layer1Movement);
        MoveLayer(Layer2, layer2Movement);
    }

    private void MoveLayer(Transform layer, float movement)
    {
        layer.localPosition = new Vector3(movement * scaler, 0, 0);
    }
}

