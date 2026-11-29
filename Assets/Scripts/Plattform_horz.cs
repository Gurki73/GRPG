using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plattform_horz : MonoBehaviour
{
    
    public float Left;
    public float Right;
    public float Speed = 10f;
   
    private Rigidbody2D rb2d;
    private float StartPos;
    private float Current;
    private float Direction = 1f;
    private Vector3 Scaler;
    
    void Start()
    {   
        rb2d = GetComponent<Rigidbody2D>();
        StartPos = transform.position.x;
        Current = transform.position.x;
        Scaler = transform.localScale;
    }

    void FixedUpdate() {

        Current = transform.position.x;

        if ( Current > StartPos + Right ) Direction = -1;
        if ( Current < StartPos - Left ) Direction = 1;
        transform.localScale = new Vector3(Direction * Mathf.Abs(Scaler.x), Scaler.y, Scaler.z);
        rb2d.velocity = new Vector2 (Direction * Speed, 0 );
    }
}
