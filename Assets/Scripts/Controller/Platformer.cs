using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platformer : MonoBehaviour
{
    public float Speed = 4.0f;
    public float JumpForce = 400f;
    public float LadderDistance = 2f;

    public bool isFighting = false;

    public AudioSource audioSource;
    public AudioClip clip;

    public LayerMask whatIsGround;
    public LayerMask whatIsLadder;


    [HideInInspector]
    public int Direction = 1;  // -1 = left , 0 = front , right = 1

    private Rigidbody2D rb2d;
    private Animator anim;

    private bool drop = true;
    private bool isGrounded = false;
    private bool isClimbing = false;
    private bool jump = true;
    private float Gravity;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = transform.GetChild(0).GetComponent<Animator>();
        Gravity = rb2d.gravityScale;
    }

    void Update()
    {
        jump = (Input.GetButton("Jump") && isGrounded );  
    }

    void FixedUpdate () 
    {   
       // if (isFighting) return;

        float  hor = Input.GetAxis("Horizontal");
        float  vert = Input.GetAxis("Vertical");
        rb2d.velocity = new Vector2 (hor * Speed, rb2d.velocity.y );

        anim.SetBool("IsWalking", Mathf.Abs(hor) > 0);   

        isGrounded = Mathf.Abs (rb2d.velocity.y) < 0.02f;

        RaycastHit2D LadderInfo = Physics2D.Raycast(transform.position, Vector2.up, LadderDistance,whatIsLadder);

        isClimbing = LadderInfo.collider != null && vert != 0;
        anim.SetBool("IsClimbing", isClimbing);

        if (isClimbing){
            rb2d.velocity = new Vector2 (rb2d.velocity.x, vert * Speed);
            rb2d.gravityScale = 0;
              
        } else {
            rb2d.gravityScale = Gravity;
        }

        if (hor < 0 && Direction != 1) 
        {
            Direction = 1;
            Flip();
        }
        if (hor > 0 && Direction != -1) 
        {
            Direction = -1;
            Flip();
        }
        if ( vert < 0 ) 
         { 
            rb2d.AddForce( new Vector2 ( 0, -0.25f * JumpForce));  

            if (drop){
                drop = false;
                audioSource.PlayOneShot(audioSource.clip, 1.25f);  
            }
        } else { drop = true;}

        if (hor == 0) {
            
        }

        if (jump && isGrounded) 
        {
            rb2d.AddForce( new Vector2 ( 0, JumpForce));
        }
    }

    public void Flip ()
    {   
        Vector3 myScale = transform.localScale;
        myScale.x = (0.85f *Direction);
        transform.localScale = myScale;
    } 
}
