using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotatePlanet : MonoBehaviour
{
    public int daysInYear;
    public bool movesClockwise;
    public float rotationSpeed = 10f;

    private Transform childImageTransform;
    private Quaternion initialChildRotation;

    void Start()
    {
        if (transform.childCount > 0)
        {
            childImageTransform = transform.GetChild(0);
            initialChildRotation = childImageTransform.rotation;
        }
    }

    void Update()
    {
        if (movesClockwise)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
        else
        {
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }

        if (childImageTransform != null)
        {
            childImageTransform.rotation = initialChildRotation;
        }
    }
}

