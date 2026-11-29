using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Inuit : MonoBehaviour
{
    
    public int Nomber;
    public Color color;

    private Transform smallDigit;
    private Transform bigDigit;

    void Start()
    {
        smallDigit = gameObject.transform.GetChild (0);
        bigDigit = gameObject.transform.GetChild (1);

        tintNumber();
        show();
    }

    private void tintNumber()
    {
        for (int i = 0; i < 9; i++)
        {
            smallDigit.transform.GetChild (i).GetComponent<Image>().color = color;
            bigDigit.transform.GetChild (i).GetComponent<Image>().color = color;
        }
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
            rend.transform.GetChild (0).GetComponent<Image>().enabled = ( below == 0 && above == 0);

            rend.transform.GetChild (1).GetComponent<Image>().enabled = ( below > 0);
            rend.transform.GetChild (2).GetComponent<Image>().enabled = ( below > 1);
            rend.transform.GetChild (3).GetComponent<Image>().enabled = ( below > 2);
            rend.transform.GetChild (4).GetComponent<Image>().enabled = ( below > 3);

            rend.transform.GetChild (5).GetComponent<Image>().enabled = ( above > 0);
            rend.transform.GetChild (6).GetComponent<Image>().enabled = ( above > 1);
            rend.transform.GetChild (7).GetComponent<Image>().enabled = ( above > 2);
            rend.transform.GetChild (8).GetComponent<Image>().enabled = ( above > 3); 
    }

    void reset() 
    {
        smallDigit.transform.GetChild (0).GetComponent<Image>().enabled = true;
        bigDigit.transform.GetChild (0).GetComponent<Image>().enabled = true;
        
        for(int i = 1; i < 9; i++)
        {
            smallDigit.transform.GetChild (i).GetComponent<Image>().enabled = false;
            bigDigit.transform.GetChild (i).GetComponent<Image>().enabled = false;
        }
    }
}
