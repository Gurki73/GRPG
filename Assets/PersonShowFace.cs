using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PersonShowFace : MonoBehaviour
{

    public GameObject Player;

    public Transform trans_Zodiac;
    public Transform trans_Chinese;
    public Transform trans_EyeLeft;
    public Transform trans_EyeRight;
    public Transform trans_Wig;
    public Transform trans_Nose;
    public Transform trans_Mouth;
    public Transform trans_EarLeft;
    public Transform trans_EarRight;
    public Transform trans_Head;

    private Image rend_Zodiac;
    private Image rend_Chinese;
    private Image rend_EyeLeft;
    private Image rend_EyeRight;
    private Image rend_Wig;
    private Image rend_Nose;
    private Image rend_Mouth;
    private Image rend_EarRight;
    private Image rend_EarLeft;
    private Image rend_Head;

    private Person person;


    void Start()
    {
        person = Player.GetComponent<Person_Apearance>().getPerson();

        rend_Zodiac   = trans_Zodiac.GetComponent<Image>();
        rend_Chinese  = trans_Chinese.GetComponent<Image>();
        rend_EyeLeft  = trans_EyeLeft.GetComponent<Image>();
        rend_EyeRight = trans_EyeRight.GetComponent<Image>();
        rend_Wig      = trans_Wig.GetComponent<Image>();
        rend_Nose     = trans_Nose.GetComponent<Image>();
        rend_Mouth    = trans_Mouth.GetComponent<Image>();
        rend_EarRight = trans_EarRight.GetComponent<Image>();
        rend_EarLeft  = trans_EarLeft.GetComponent<Image>();
        rend_Head     = trans_Head.GetComponent<Image>();

        showFace();
    }

    public void setPerson(Person p)
    {
        person = p;
        showFace();
    }

    private void showFace()
    {   
        rend_Zodiac.sprite = person.Western.img;
        rend_Chinese.sprite = person.Chinese.img;

        rend_EyeLeft.sprite = person.eyes;
        rend_EyeRight.sprite = person.eyes;

        rend_Wig.sprite = person.wig;
        rend_Wig.color = person.hairColor;

        rend_Nose.sprite = person.nose;
        rend_Mouth.sprite = person.mouth;

        rend_Head.color = person.skinColor;
        rend_EarRight.sprite = person.ears;
        rend_EarRight.color = person.skinColor;
        rend_EarLeft.sprite = person.ears;
        rend_EarLeft.color = person.skinColor;
    }
}
