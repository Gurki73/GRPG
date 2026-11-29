using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Point : MonoBehaviour
{
    public Image arrow;
    public float blinkInterval = 1.5f; 
    public float maxSize = 1.25f; 
    public float minSize = 0.9f; 

    void Start()
    {
        StartCoroutine(BlinkArrow());
    }

    IEnumerator BlinkArrow()
    {
        while (true) 
        {
            for (float t = 0; t < 1; t += Time.deltaTime / (blinkInterval / 2))
            {
                float scale = Mathf.Lerp(minSize, maxSize, t);
                arrow.transform.localScale = new Vector3(scale, scale, 1);
                yield return null;
            }
            for (float t = 0; t < 1; t += Time.deltaTime / (blinkInterval / 2))
            {
                float scale = Mathf.Lerp(maxSize, minSize, t);
                arrow.transform.localScale = new Vector3(scale, scale, 1);
                yield return null;
            }
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}

