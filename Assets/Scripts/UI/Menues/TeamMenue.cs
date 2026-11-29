using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeamMenue : MonoBehaviour
{
    public GameObject Player;
    public GameObject Main;

    public Transform Mask;

    public GameObject Slot1;
    public GameObject Slot2;
    public GameObject Slot3;
    public GameObject Slot4;
    public GameObject Slot5;
    public GameObject Slot6;
    public GameObject Slot7;
    public GameObject Slot8;

    public GameObject L1;
    public GameObject L2;
    public GameObject R1;
    public GameObject R2;

    private Person[] Team;
    private int count;

    private Image imgSlot1;
    private Image imgSlot2;
    private Image imgSlot3;
    private Image imgSlot4;
    private Image imgSlot5;
    private Image imgSlot6;
    private Image imgSlot7;
    private Image imgSlot8;

    private bool row = true;
    private int col = 2;

    private GameObject[] fillOrder;

    void Start()
    {
        imgSlot1 = Slot1.transform.GetChild(0).GetComponent<Image>();
        imgSlot2 = Slot2.transform.GetChild(0).GetComponent<Image>();
        imgSlot3 = Slot3.transform.GetChild(0).GetComponent<Image>();
        imgSlot4 = Slot4.transform.GetChild(0).GetComponent<Image>();
        imgSlot5 = Slot5.transform.GetChild(0).GetComponent<Image>();
        imgSlot6 = Slot6.transform.GetChild(0).GetComponent<Image>();
        imgSlot7 = Slot7.transform.GetChild(0).GetComponent<Image>();
        imgSlot8 = Slot8.transform.GetChild(0).GetComponent<Image>();

        fillOrder = new GameObject[8];
        fillOrder[0] = Slot2;
        fillOrder[1] = Slot3;
        fillOrder[2] = Slot6;
        fillOrder[3] = Slot7;
        fillOrder[4] = Slot1;
        fillOrder[5] = Slot5;
        fillOrder[6] = Slot4;
        fillOrder[7] = Slot8;


        Team = Player.GetComponent<Person_Apearance>().apearance;
        count = Team.Length;

        clear();
        fill();
        setFocus();
        showFaces();
    }

    void Update()
    {
        if (L2.activeSelf && Input.GetButtonDown("Previous"))  DoL1(); 
        if (R1.activeSelf && Input.GetButtonDown("L1")) DoR2 ();
        if (L1.activeSelf && Input.GetButtonDown("R1"))  DoL2 (); 
        if (R2.activeSelf && Input.GetButtonDown("Next")) DoR1 ();
        if (Input.GetButtonDown("Start")) close();
        if (Input.GetButtonDown("Jump")) choosePlayer();
    }

    private void choosePlayer()
    {
        if(row)
        {
            if (col == 1)  Player.GetComponent<Person_Apearance>().setPerson(4);
            if (col == 2)  Player.GetComponent<Person_Apearance>().setPerson(0);
            if (col == 3)  Player.GetComponent<Person_Apearance>().setPerson(1);
            if (col == 4)  Player.GetComponent<Person_Apearance>().setPerson(6);
        }   
        if(!row)
        {
            if (col == 1)  Player.GetComponent<Person_Apearance>().setPerson(5);
            if (col == 2)  Player.GetComponent<Person_Apearance>().setPerson(2);
            if (col == 3)  Player.GetComponent<Person_Apearance>().setPerson(3);
            if (col == 4)  Player.GetComponent<Person_Apearance>().setPerson(7);
        }
        close();
    }

    private void showFaces()
    {
        for (int i = 0; i < Team.Length; i++)
        {
            fillOrder[i].GetComponent<PersonShowFace>().setPerson(Team[i]);
        }
    }

    private void DoL2()
    {
        
        if (!row ) 
        { 
            row = true;
            setFocus();
            return;
        }
        
        col--;
         
        if (count < 7 && col < 1) col = 3;
        if (count < 5 && col < 2) col = 3;
        if (col < 1) col = 4;
        
        setFocus();
    }

    private void DoR1()
    {   
        if (row) 
        { 
            row = false;
            setFocus();
            return;
        }

        col++;

        if (count < 8 && col < 1) col = 3;
        if (count < 5 && col < 2) col = 2;
        if (count < 4 && col < 2) col = 2;
        if (col < 1) col = 4;

        setFocus();
    }
    
    private void DoR2()
    {
        if (!row ) 
        { 
            row = true;
            setFocus();
            return;
        }

        col++; 
        
        if (count > 4 && col > 3) col = 1;
        if (count < 5 && col > 3) col = 2;
        if (col > 4) col = 1;
         
        setFocus();
    }

    private void DoL1()
    {
        if (row)
        {
            row = false;
            setFocus();
            return;
        }

        col--;
        
        if (count < 8 && col > 3) col = 1;
        if (count < 5 && col > 3) col = 1;
        if (count < 5 && col > 2) col = 2;
        if (count == 3 ) col = 2;
        if (col < 1) col = 4;
        
        setFocus();
    }



     private void close()
    {
        Main.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    private void clear()
    {
        foreach (Transform trans in Mask)
        {
            trans.gameObject.SetActive(false);
        }   
    }

    private void deleteAllFocus()
    {
        imgSlot1.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot2.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot3.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot4.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot5.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot6.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot7.color = new Color(0.17f , 0.17f, 0.55f, 1f );
        imgSlot8.color = new Color(0.17f , 0.17f, 0.55f, 1f );  
    }

    private void setFocus()
    {
        deleteAllFocus();

        if (row)
        {
            if (col == 1) imgSlot1.color = Color.white;
            if (col == 2) imgSlot2.color = Color.white;
            if (col == 3) imgSlot3.color = Color.white;
            if (col == 4) imgSlot4.color = Color.white;
        }
        
        if (!row)
        {
            if (col == 1) imgSlot5.color = Color.white;
            if (col == 2) imgSlot6.color = Color.white;
            if (col == 3) imgSlot7.color = Color.white;
            if (col == 4) imgSlot8.color = Color.white;
        }

    }

    private void fill()
    {
        Slot2.SetActive(count > 0);
        
        Slot3.SetActive(count > 1);
        L1.SetActive(count > 1);
        R1.SetActive(count > 1);

        Slot6.SetActive(count > 2);
        L2.SetActive(count > 2 );

        Slot7.SetActive(count > 3);
        R2.SetActive(count > 3);

        Slot1.SetActive(count > 4);
        Slot5.SetActive(count > 5);
        Slot4.SetActive(count > 6);
        Slot8.SetActive(count > 7);

    }
}
