using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenue : MonoBehaviour
{

    public Transform Cursor;

    public Transform Row1;
    public Transform Row2;
    public Transform Row3;
    public Transform Row4;

    public Transform Col1;
    public Transform Col2;
    public Transform Col3;

    public GameObject[] Collumn1;
    public GameObject[] Collumn2;
    public GameObject[] Collumn3;

    public GameObject[] Buttons;

    private int CurrentRow = 1;
    private int CurrentCol = 1;

    private float ButtonWidth = 50f;

    private int CoolDown = 0;
    private int CoolDownTime = 20;

    private float push = 0f;
    private float pushDirection  = 1f;

    private float wait = 0f;

    void Start()
    {
        moveCursor();
        closeAllMenues();
        showButtons();
    }

    void showButtons()
    {
        foreach (GameObject gO in Buttons)
        {
            gO.SetActive(true);
        }
    }

    void closeAllMenues()
    {
        foreach (GameObject gO in Collumn1)
        {
            gO.SetActive(false);
        }
        foreach (GameObject gO in Collumn2)
        {
            gO.SetActive(false);
        }
        foreach (GameObject gO in Collumn3)
        {
            gO.SetActive(false);
        }
    }


    void FixedUpdate()
    {
        if (wait > 0)
        {
            wait -= Time.deltaTime;
            return;
        }

        if (push > 0)
        {
            push += pushDirection;

            if (push > 5f ) pushDirection = -1f;
            if (push < 1f ) 
            {
                pushDirection = 1f;
                openMenue();
            }

            Cursor.localScale = new Vector3 ( -1f - (pushDirection * 0.05f), 1f + (pushDirection * 0.05f), 1f);
            return;
        }

        
        if (CoolDown > 0) 
        {
            CoolDown --;
            return;
        }


        float  hor = Input.GetAxis("Horizontal");
        float  vert = Input.GetAxis("Vertical");

        if (Input.GetButton("Jump"))
        {
            push = 1f;
        }

        if( vert > 0.75f)
        {
            CurrentRow --;
            if (CurrentRow < 1) CurrentRow = 4;
            moveCursor();
        }
        if( vert < -0.75f)
        {
            CurrentRow ++;
            if (CurrentRow > 4) CurrentRow = 1;
            moveCursor();
        }
        if( hor > 0.75f)
        {
            CurrentCol ++;
            if (CurrentCol > 3) CurrentCol = 1;
            moveCursor();
        }
        if( hor < -0.75f)
        {
            CurrentCol --;
            if (CurrentCol < 1) CurrentCol = 3;
            moveCursor();
        }

    }

    void openMenue()
    {
        closeAllMenues();

        if (CurrentCol == 1) Collumn1[CurrentRow -1].SetActive(true);
        if (CurrentCol == 2) Collumn2[CurrentRow -1].SetActive(true);
        if (CurrentCol == 3) Collumn3[CurrentRow -1].SetActive(true);
    
        wait = 0.75f;
        gameObject.SetActive(false);
    }

    void moveCursor()
    {

        CoolDown = CoolDownTime;

        float newX = 1f;
        float newY = 1f;

        if (CurrentCol == 1) newX = Col1.position.x - ButtonWidth;
        if (CurrentCol == 2) newX = Col2.position.x - ButtonWidth;
        if (CurrentCol == 3) newX = Col3.position.x - ButtonWidth;

        if (CurrentRow == 1) newY = Row1.position.y;
        if (CurrentRow == 2) newY = Row2.position.y;
        if (CurrentRow == 3) newY = Row3.position.y;
        if (CurrentRow == 4) newY = Row4.position.y;

        Cursor.position = new Vector3( newX, newY, 0f);

    }
}
