using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorPhone : MonoBehaviour
{
    public GameObject Player;

    public bool hasPortrait;
    public bool hasLandscape;

    public Transform trans_HandPortait;
    public Transform trans_HandLandscape;
    public Transform trans_PhonePortrait;
    public Transform trans_PhoneLandscape;
    public Transform trans_HandCursor;

    private Image rend_HandPortrait;
    private Image rend_HandLandscape;
    private Image rend_HandCursor;
    private Image rend_PhonePortrait;
    private Image rend_PhoneLandscape;

    private Person person;

    void Start()
    {
        person = Player.GetComponent<Person_Apearance>().getPerson();

        if (hasLandscape)
        {
            rend_HandLandscape  = trans_HandLandscape.GetComponent<Image>();
            rend_PhoneLandscape = trans_PhoneLandscape.GetComponent<Image>();
        }
        if (hasPortrait)
        {
            rend_HandPortrait   = trans_HandPortait.GetComponent<Image>();
            rend_PhonePortrait  = trans_PhonePortrait.GetComponent<Image>();
        }
        rend_HandCursor     = trans_HandCursor.GetComponent<Image>();

        doColors();
    }

    public void doColors()
    {
        if(hasLandscape)
        {
            rend_HandLandscape.color  = person.skinColor;
            rend_PhoneLandscape.color = person.phoneColor;
        }
        if(hasPortrait)
        {
            rend_HandPortrait.color   = person.skinColor;
            rend_PhonePortrait.color  = person.phoneColor;
        }
        rend_HandCursor.color     = person.skinColor;

    }
}
