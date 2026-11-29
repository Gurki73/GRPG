using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnableWheel : MonoBehaviour
{

    public GameObject Wheel;

    private float delta = 0f;
    private float increment = 0.003f;

    void Start()
    {
        Wheel.SetActive(false);
    }

    void Update()
    {
        if(Input.GetButtonDown("Wheel"))
        {
            Wheel.SetActive(true);
            gameObject.SetActive(false);
        }
    }

    void FixedUpdate () {
        
        delta += increment;

        if (delta > 0.04 || delta < -0.04)
        {
            increment *= -1;
        }

        Vector3 myScale = transform.GetChild(0).localScale;
        myScale.x += delta;
        myScale.y -= delta;
        transform.GetChild(0).localScale = myScale;
    }
}
