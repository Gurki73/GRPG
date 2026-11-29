using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Counter : MonoBehaviour
{
    public int Nomber;
    public Color color;
    private Transform smallDigit;
     void Start()
    {
        smallDigit = gameObject.transform.GetChild (0);

        tintNumber();
        show();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void show() {
        reset();

        Debug.Log("number: " + Nomber );

        if (Nomber > 24 )
        {
            smallDigit.transform.Find("More").gameObject.SetActive(true);
            return;    
        }
        int Fiver = Nomber / 5;
        // Debug.Log(" Fiver: " + Fiver );
        int Digits = Nomber % 5;
        // Debug.Log(" Digits: " + Digits);

        calculate ( Digits, Fiver);
    }

    void calculate ( int below, int above)
    {
        Debug.Log(" below:" + below);
        Debug.Log(" above:" + above);
        Debug.Log(" below > 1" + (below > 1));

        smallDigit.transform.Find("Number_0").gameObject.SetActive( below == 0 && above == 0);
        smallDigit.transform.Find("Number_1").gameObject.SetActive( below > 0);
        smallDigit.transform.Find("Number_2").gameObject.SetActive( below > 1);
        smallDigit.transform.Find("Number_3").gameObject.SetActive( below > 2);
        smallDigit.transform.Find("Number_4").gameObject.SetActive( below > 3);
        smallDigit.transform.Find("Number_5").gameObject.SetActive( above > 0);
        smallDigit.transform.Find("Number_10").gameObject.SetActive( above > 1);
        smallDigit.transform.Find("Number_15").gameObject.SetActive( above > 2);
        smallDigit.transform.Find("Number_20").gameObject.SetActive( above > 3); 
    }
    void reset() 
    {
        smallDigit.transform.Find("Number_0").gameObject.SetActive(true);
        smallDigit.transform.Find("More").GetComponent<Image>().enabled = false;
        for(int i = 1; i < 9; i++)
        {
            smallDigit.transform.GetChild(i).gameObject.SetActive(false);
        }
    }
    private void tintNumber()
    {
        smallDigit.transform.Find("Number_0").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_1").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_2").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_3").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_4").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_5").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_10").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_15").GetComponent<Image>().color = color;
        smallDigit.transform.Find("Number_20").GetComponent<Image>().color = color;
    }
}
