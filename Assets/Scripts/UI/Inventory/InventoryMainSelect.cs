using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryMainSelect : MonoBehaviour
{

    public Transform Slot1;
    public Transform Slot2;
    public Transform Slot3;
    public Transform Slot4;
    public Transform HideFolder;

    public Transform[] SelectButtons;

    void Start()
    {
        GoLeft();
        Hide();
        Show();
    }

    void Show () {
        SelectButtons[0].SetParent(Slot1, false);
        SelectButtons[1].SetParent(Slot2, false);
        SelectButtons[1].GetComponent<WheelButton>().isActive = true;
        SelectButtons[1].GetComponent<WheelButton>().Refresh();
        SelectButtons[2].SetParent(Slot3, false);
        SelectButtons[3].SetParent(Slot4, false);
    }

    void Hide () {
        foreach( Transform But in SelectButtons){
            But.SetParent(Slot1, false);
            But.GetComponent<WheelButton>().isActive = false;
            But.GetComponent<WheelButton>().Refresh();
        }
    }

    void GoLeft () {

        Transform buf = SelectButtons[0];

        for ( var i = 0 ; i < SelectButtons.Length - 1; i++)
        {
            SelectButtons[i] = SelectButtons[i + 1];
        }

        SelectButtons[SelectButtons.Length -1 ] = buf;
    
        Hide();
        Show();
    }

    void GoRight () {

        Transform buf = SelectButtons[SelectButtons.Length -1];

        for ( var i = SelectButtons.Length - 1 ; i > 0 ; i--){
            SelectButtons[i] = SelectButtons[i - 1];
        }
        SelectButtons[0] = buf;
        
        Hide();
        Show();
    
    }
    

    void Update () {
        if (Input.GetButtonDown("Next")) { GoLeft (); }
        if (Input.GetButtonDown("Previous")) { GoRight (); }
    }
}
