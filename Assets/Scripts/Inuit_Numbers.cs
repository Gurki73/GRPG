using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inuit_Numbers : MonoBehaviour
{
    
    public int Nomber;

    private Transform smallDigit;
    private Transform bigDigit;

    void Start()
    {
        smallDigit = gameObject.transform.GetChild (0);
        bigDigit = gameObject.transform.GetChild (1);

        show();
    }

    void Update()
    {   
        reset ();

        if(Input.GetMouseButtonDown(0))
        {
             Nomber ++;

             if ( Nomber > 625 ) 
             {
                Nomber = 625;
             }
        }
        show();
    }

    void show() {
        int Quarters = Nomber / 25;
        int Remainder = Nomber % 25;
        int Fiver = Remainder / 5;
        int Digits = Remainder % 5;
        int Qigits = Quarters % 5;
        int Qiver = Quarters / 5;

        // Debug.Log("  N:"+Nomber+"  Q:"+Quarters+"  R:"+Remainder);

        reset ();
        calculate ( smallDigit, Digits, Fiver);
        calculate ( bigDigit, Qigits, Qiver);
    }

    void calculate ( Transform rend, int below, int above)
    {
            rend.transform.GetChild (0).GetComponent<SpriteRenderer>().enabled = ( below == 0 && above == 0);

            rend.transform.GetChild (1).GetComponent<SpriteRenderer>().enabled = ( below > 0);
            rend.transform.GetChild (2).GetComponent<SpriteRenderer>().enabled = ( below > 1);
            rend.transform.GetChild (3).GetComponent<SpriteRenderer>().enabled = ( below > 2);
            rend.transform.GetChild (4).GetComponent<SpriteRenderer>().enabled = ( below > 3);

            rend.transform.GetChild (5).GetComponent<SpriteRenderer>().enabled = ( above > 0);
            rend.transform.GetChild (6).GetComponent<SpriteRenderer>().enabled = ( above > 1);
            rend.transform.GetChild (7).GetComponent<SpriteRenderer>().enabled = ( above > 2);
            rend.transform.GetChild (8).GetComponent<SpriteRenderer>().enabled = ( above > 3); 
    }

    void reset() 
    {
        smallDigit.transform.GetChild (0).GetComponent<SpriteRenderer>().enabled = true;
        bigDigit.transform.GetChild (0).GetComponent<SpriteRenderer>().enabled = true;
        
        for(int i = 1; i < 9; i++)
        {
            smallDigit.transform.GetChild (i).GetComponent<SpriteRenderer>().enabled = false;
            bigDigit.transform.GetChild (i).GetComponent<SpriteRenderer>().enabled = false;
        }
    }
}
