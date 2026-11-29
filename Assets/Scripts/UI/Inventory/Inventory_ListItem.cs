using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory_ListItem : MonoBehaviour
{

    public GameObject obj;

    private Image Pic;
    private Transform Slot1;
    private Transform Slot2;
    private Transform Slot3; 

    public void  ShowPic()
    {
        Pic = transform.GetChild(0).GetComponent<Image>();

        Slot1 = transform.GetChild(1);
        Slot2 = transform.GetChild(2);
        Slot3 = transform.GetChild(3);

        Pic.sprite = obj.GetComponent<SpriteRenderer>().sprite;
    }
}
