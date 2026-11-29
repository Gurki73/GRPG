using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeSwing : MonoBehaviour
{
    public Transform Char;
    public AudioSource audioSource;
    public AudioClip clip;
    public Transform Origin;

    private bool jump = false;
    private bool swing = false;
    private Rigidbody2D rb2d;
    private float Gravity;
    private Vector3 Scal;
    private float countDown = 0f;
    private int jumping = 0;
    private float speed;

    void Start()
    {
        if (Char != null)
        {
            rb2d = Char.GetComponent<Rigidbody2D>();
            Gravity = rb2d.gravityScale;
        }
    }

    void Update()
    {

    }

    void Jump()
    {
        jump = false;
        jumping = 1;
        Char.GetComponent<Animator>().enabled = true;
        Char.parent = null;
        Char.eulerAngles = new Vector3(0f, 0f, 0f);
        Char.localScale = Scal;
        rb2d.gravityScale = Gravity;
        speed = GetSpeed();
        // speed += (2f * GetDirection(speed));

        rb2d.AddForce(new Vector2(0f, 1000f));
    }

    void FixedUpdate()
    {
        if (jump) Jump();
        if (swing)
        {
            countDown += Time.deltaTime;
            Char.localEulerAngles = new Vector3(0f, 0f, 0f);
            Char.eulerAngles = new Vector3(0f, 0f, 0f);
            if (countDown > 90)
            {
                countDown = 0f; ;
                jump = true;
            }
        }
        if (jumping > 0) Jumping();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.name == "Player" && !swing)
        {
            swing = true;
            Swing();
        }
    }

    void Swing()
    {
        if (Char != null)
        {
            Scal = Char.localScale;
            Char.GetComponent<Platformer>().enabled = false;
            Char.GetComponent<Animator>().enabled = false;
            Char.localEulerAngles = new Vector3(0, 0, 0);
            Char.position = transform.localPosition;
            rb2d.gravityScale = 0f;
            rb2d.velocity = new Vector2(0f, 0f);
            Char.SetParent(transform);
            Char.localPosition = new Vector3(0f, 0f, 0f);
            audioSource.PlayOneShot(audioSource.clip, 1.25f);
        }
    }

    float GetSpeed()
    {
        return 2f * (transform.position.x - Origin.position.x + 0.5f);
    }

    float GetDirection(float s)
    {
        float direction = -1f;
        if (s > 0) direction = 1f;
        return direction;
    }

    void Jumping()
    {
        jumping++;
        rb2d.velocity = new Vector2(speed, rb2d.velocity.y);
        if (jumping > 30)
        {
            jumping = 0;
            swing = false;
            Char.GetComponent<Platformer>().enabled = true;
        }
    }

}
