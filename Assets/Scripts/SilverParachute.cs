using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SilverParachute : MonoBehaviour
{
    
    public GameObject Parachute;

    private Rigidbody2D rb2d;

    private int Counter = 0;
    private float Direction = 1f;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {

        if (Parachute.activeSelf)
        {
            Counter ++;

            if (Counter == 20)
            {
                rb2d.AddForce( new Vector2 ( 0f, 5f));
                Counter = 0;
                if (Random.value < 0.5f) Direction *= -1F;
            } 

            rb2d.AddForce( new Vector2 ( 0.85f * Direction, 0f));
        }
    }

    void OnCollisionEnter2D (Collision2D other)
    {
        if (other.gameObject.name == "Player"){
            Parachute.SetActive(false);
            return;
        }
        if (other.gameObject.name == "Rope" || other.gameObject.name == "Knot") return;
        if (other.gameObject.layer == 13 || other.gameObject.name == "Path"){
            Parachute.SetActive(false);
            return;
        }
        gameObject.SetActive(false);
    }
}
