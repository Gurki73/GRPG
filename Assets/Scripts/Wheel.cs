using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Wheel : MonoBehaviour
{
    public int Options;
    
    public AudioSource audioSource;
    public AudioClip clip;

    private Transform[] icons;
    
    private Transform Menu;
    private Transform Wheels;
    private Transform Opts;
    private Transform Acts;

    private float Step;

    private int Cursor;
    private int Time;
    private int Steps;
    
    private Vector3 small = new Vector3 (0.6f , 0.6f, 0.0f);
    private Vector3 big = new Vector3 (1.5f , 1.5f, 0.0f);

    void Start()
    {
        Menu = gameObject.transform.GetChild(0);
        Wheels = Menu.transform.GetChild(0);
        Opts = Menu.transform.GetChild(1);
        //Acts = Menu.transform.GetChild(2);

        icons = new Transform[Options];

        Hide();
        Show();      

        Cursor = 1;
        Time = 0;
        Steps = 30;
        Step = -360 / Options / Steps;
    }

    void Update()
    {
        if ( Input.GetMouseButtonDown(0) )

        // if ( Gamepad.current["buttonSouth"] )
        {
            if (Time == 0)
            {
                Time = Steps;
                Cursor --;
                audioSource.PlayOneShot(audioSource.clip, 0.25f);

                if (Cursor < 1 )
                {
                    Cursor = Options;
                }
            }  
        }
        if ( Time > 0 )
        {
            TurnWheel();
        }
       
    }

    void Show ()
    {
        Wheels.GetChild(Options -2).GetComponent<Image>().enabled = true;

        for ( int i = 0 ; i < Options ; i++)
        {
            icons[ i  ] =  Opts.GetChild(i);
            icons[ i  ].GetComponent<Image>().enabled = true;
        }
    }

    void Hide () 
    {
        Wheels.GetChild(0).GetComponent<Image>().enabled = false;
        Wheels.GetChild(1).GetComponent<Image>().enabled = false;
        Wheels.GetChild(2).GetComponent<Image>().enabled = false;
        Wheels.GetChild(3).GetComponent<Image>().enabled = false;

        Opts.GetChild(0).GetComponent<Image>().enabled = false;
        Opts.GetChild(1).GetComponent<Image>().enabled = false;
        Opts.GetChild(2).GetComponent<Image>().enabled = false;
        Opts.GetChild(3).GetComponent<Image>().enabled = false;
        Opts.GetChild(4).GetComponent<Image>().enabled = false;
    }

    void TurnWheel()
    {
        Time --;
        foreach ( Transform icon in icons)
        {
            icon.Rotate (0 , 0 , -Step, Space.Self );
        }

        if (Time == 0 ){ 

            Debug.Log("button");

           Wheels.Rotate ( 0 , 0 , - Steps * Step, Space.Self);
           Acts.Rotate ( 0 , 0 , - Steps * Step, Space.Self);
            
            foreach ( Transform icon in icons)
            {
                icon.localScale = small;
            }
            icons[Cursor - 1].localScale = big;
        }
        Debug.Log("rotate");
        Menu.Rotate ( 0 , 0 , Step, Space.Self);
    }
}
