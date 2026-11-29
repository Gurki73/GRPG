using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    
    public float Speed = 3.0f;
    public Transform Target;

    private int counter = 0;
    private float increment = 0.0015f;

    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float t = Target.position.x;
        float p = transform.position.x;    

        if (t > p && t - p > 0.5) {
            rb2d.velocity = new Vector2 ( Speed, 0 );
            Vector3 newScale = transform.GetChild(0).localScale;
            newScale.x  = Mathf.Abs(newScale.x);
            transform.GetChild(0).localScale = newScale;
        }
        if (t < p && p - t > 0.5) {
            rb2d.velocity = new Vector2 ( -Speed, 0 );
            Vector3 newScale = transform.GetChild(0).localScale;
            newScale.x  = Mathf.Abs(newScale.x) * -1;
            transform.GetChild(0).localScale = newScale;
        }   

        counter ++;

        if (counter > 10)
        {
            increment *= -1;
            counter = 0;
        }

        Vector3 myScale = transform.GetChild(0).localScale;
        myScale.x += increment;
        myScale.y -= 0.5f * increment;
        transform.GetChild(0).localScale = myScale;  
    }
}
