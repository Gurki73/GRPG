using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RotateArrows : MonoBehaviour
{
    public float Speed = 5;

    private Image ArrowRight;
    private Image ArrowRightBottom;
    private Image ArrowLeftBottom;
    private Image ArrowLeft;
    private Image ArrowLeftTop;
    private Image ArrowRightTop;

    private float Counter = 0;
    private int Direction = 1;

    void Start()
    {
        ArrowRight = transform.GetChild(0).GetComponent<Image>();
        ArrowRightBottom = transform.GetChild(1).GetComponent<Image>();
        ArrowLeftBottom = transform.GetChild(2).GetComponent<Image>();

        ArrowLeft = transform.GetChild(3).GetComponent<Image>();
        ArrowLeftTop = transform.GetChild(4).GetComponent<Image>();
        ArrowRightTop = transform.GetChild(5).GetComponent<Image>();
    }

    void FixedUpdate()
    {
        Counter ++;

        if (Counter > Speed) {
            Counter = 0;
            Direction ++;
            if( Direction > 6) Direction = 1;
        }  

        ArrowRight.enabled = ( Direction == 1);
        ArrowRightBottom.enabled = ( Direction == 2);
        ArrowLeftBottom.enabled = ( Direction == 3);

        ArrowLeft.enabled = ( Direction == 4);
        ArrowLeftTop.enabled = ( Direction == 5);
        ArrowRightTop.enabled = ( Direction == 6);     
    }
}
