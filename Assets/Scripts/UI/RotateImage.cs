using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RotateImage : MonoBehaviour
{
    public Image arrow;
    public float rotationSpeed = 60f; // Degrees per second

    void Start()
    {
        StartCoroutine(Rotate());
    }

    IEnumerator Rotate()
    {
        while (true)
        {
            arrow.rectTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
            yield return null;
        }
    }
}
