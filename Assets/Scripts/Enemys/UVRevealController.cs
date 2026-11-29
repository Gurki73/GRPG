using UnityEngine;

public class UVRevealController : MonoBehaviour
{
    public Material uvRevealMaterial;  // Assign your UVRevealMaterial here
    public float revealDuration = 2f;  // Duration of the reveal effect
    public float moveSpeed = 1f;       // Speed at which the parent object moves

    private float elapsedTime = 0f;
    private float initialRevealAmount = 0f;
    private float targetRevealAmount = 1f;
    private bool isRevealing = true;   // True for revealing, false for hiding

    private bool stopAnimation = false;

    void Update()
    {
        if ( stopAnimation ) return;
        // Update the reveal amount based on elapsed time
        elapsedTime += Time.deltaTime;
        float t = Mathf.Clamp01(elapsedTime / revealDuration);
        float revealAmount = Mathf.Lerp(initialRevealAmount, targetRevealAmount, t);
        
        // Set the reveal amount in the material
        uvRevealMaterial.SetFloat("_RevealAmount", revealAmount);

        // Move the parent object
        Vector3 newPosition = transform.position;
        newPosition.y += (isRevealing ? moveSpeed : -moveSpeed) * Time.deltaTime;
        transform.position = newPosition;

        // Optional: Destroy the component once the animation is complete
        if (t >= 1.0f)
        {
            stopAnimation = true;
        }
    }

    // Initialize the reveal controller
    public void Initialize(Material material, float duration, float initialAmount, float targetAmount, bool reveal, float speed)
    {
        uvRevealMaterial = material;
        revealDuration = duration;
        initialRevealAmount = initialAmount;
        targetRevealAmount = targetAmount;
        isRevealing = reveal;
        moveSpeed = speed;
        elapsedTime = 0f;
    }
}
