using UnityEngine;

public class CollectorOffLevel : MonoBehaviour
{
    float limitNorth;
    float limitSouth;
    float limitWest;
    float limitEast;
     private bool isInitialized = false;
    public void Initialize ( float limitNorth, float limitSouth, float limitWest, float limitEast)
    {
        this.limitEast = limitEast;
        this.limitWest = limitWest;
        this.limitNorth = limitNorth;
        this.limitSouth = limitSouth;
        isInitialized = true;
    }
     void Update()
    {
        if (!isInitialized) return;
        if (transform.localPosition.x < limitWest || 
            transform.localPosition.x > limitEast || 
            transform.localPosition.y > limitNorth || 
            transform.localPosition.y < limitSouth)
        {
            Destroy(gameObject);
        }
    }
}
