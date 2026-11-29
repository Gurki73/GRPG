using UnityEngine;

public class DotAnimation : MonoBehaviour
{
    private float animationDelay = 0.01f;

    private void Start()
    {
        // Start the animation
        StartCoroutine(AnimateDots());
    }

    private System.Collections.IEnumerator AnimateDots()
    {
        while (true)
        {
            if (transform.childCount > 3)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform dot = transform.GetChild(i);
                    dot.gameObject.SetActive(false);

                    if ( i -1 > 0) 
                    {
                        Transform lastDot = transform.GetChild(i -1);
                        lastDot.gameObject.SetActive(true);
                        
                    }
                    yield return new WaitForSeconds(animationDelay);
                    
                }

                yield return new WaitForSeconds(animationDelay);
            }

            yield return null;
        }
    }
}
