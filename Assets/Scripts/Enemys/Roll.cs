using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Roll : MonoBehaviour
{
    
    public float Speed = 2.2f;

    private Rigidbody2D rb2d;
  

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    void OnTriggerEnter2D (Collider2D col)
    {
        gameObject.SetActive(col.tag != "Collector");
    }
    
    void Update()
    {
        rb2d.velocity = new Vector2 ( -Speed, 0 );
    }
}
