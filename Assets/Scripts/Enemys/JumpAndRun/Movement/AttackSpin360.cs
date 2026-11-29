using UnityEngine;
using System.Collections;

public class AttackSpin360 : MonoBehaviour, IAttack
{
    [SerializeField] private float spinDuration = 0.4f;   // how long the spin takes
    [SerializeField] private float totalRotation = 360f;  // degrees


    private bool isSpinning;

    public bool CanUse(AttackConfig config)
    {
        return config is AttackConfig;
    }

    public void Configure(AttackConfig config) { }

    public void Run(Vector2 enemyPosition, Vector2 playerPosition)
    {
        if (!isSpinning)
            StartCoroutine(Spin());
    }

    private IEnumerator Spin()
    {
        isSpinning = true;

        float elapsed = 0f;
        float startZ = transform.eulerAngles.z;

        while (elapsed < spinDuration)
        {
            float rotationThisFrame = (totalRotation / spinDuration) * Time.deltaTime;
            transform.Rotate(0f, 0f, rotationThisFrame);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Snap exactly to final angle (prevents tiny floating errors)
        Vector3 angles = transform.eulerAngles;
        angles.z = startZ + totalRotation;
        transform.eulerAngles = angles;

        isSpinning = false;
    }
}
