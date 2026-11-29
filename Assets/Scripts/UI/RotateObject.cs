using UnityEngine;
using System.Collections;

public class RotateObject : MonoBehaviour
{
    public float speed = 10f;
    private float angle = 0f;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
            angle += speed * Time.deltaTime;
            angle %= 360f;

            rectTransform.localEulerAngles = new Vector3(0, 0, angle);
    }
}

