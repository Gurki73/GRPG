using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WheelButton : MonoBehaviour
{
   
    public Sprite IconSprite;

    // [HideInInspector]
    public bool isActive = true; 
    
    private Transform FrameActive;
    private Transform FrameInactive;
    private Transform Icon;

    private int counter = 0;
    private float Pump = 0.005f;
    private int PumpLimit = 40;
    
    void Start()
    {
        
        FrameActive = transform.GetChild(1);
        FrameInactive = transform.GetChild(0);
        Icon = transform.GetChild(2);

        Icon.GetComponent<Image>().sprite = IconSprite;

        Refresh();
    }

    void FixedUpdate() {

        if( isActive){
            counter ++;

            if (counter > PumpLimit) {
                counter = 0;
                FrameActive.localScale = new Vector3 ( 1, 1, 1);
                Icon.localScale = new Vector3 ( 1, 1, 1);
            }

            var c = FrameActive.localScale;
            FrameActive.localScale = new Vector3 ( c.x + Pump, c.y + Pump , c.z);
            Icon.localScale = new Vector3 ( c.x + Pump, c.y + Pump , c.z);
        }
    }

    public void Refresh()
    {   
        // Icon.localScale = new Vector3 ( 1, 1, 1);
        FrameActive.GetComponent<Image>().enabled  = isActive;
        FrameInactive.GetComponent<Image>().enabled  = !isActive;
    }
}
