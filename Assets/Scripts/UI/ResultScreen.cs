using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResultScreen : MonoBehaviour
{
    public GameObject epMovementIcon;
    public GameObject epMovementNumber;

    public GameObject epCommunicationIcon;
    public GameObject epCommunicationNumber;

    public GameObject epActionIcon;
    public GameObject epActionNumber;

    public GameObject epJockerIcon;
    public GameObject epJockerNumber;

    public GameObject blurEffect;
    public GameObject popup;
    public AudioClip bellSound;
    public AudioClip tadaSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Preload audio clips
        audioSource.clip = bellSound;
        audioSource.clip = tadaSound; 
        Reset();
        EndOfRound();
    }

    void Update()
    {
        // Your update code, if needed
    }

    // Function to reset the state of the objects
    void Reset()
    {
        if (epMovementIcon != null)
        {
            epMovementIcon.SetActive(false);
        }
        if (epCommunicationIcon != null)
        {
            epCommunicationIcon.SetActive(false);
        }
        if (epActionIcon != null)
        {
            epActionIcon.SetActive(false);
        }
        if (epJockerIcon != null)
        {
            epJockerIcon.SetActive(false);
        }
        if (popup != null)
        {
            popup.SetActive(false);
        }
    }

    void EndOfRound()
    {
        Reset();
        ActivateBlur();
        
        Invoke("ActivateEPMove", 0.2f);
        Invoke("ActivateEPCom", 0.4f);
        Invoke("ActivateEPAct", 0.6f);
        Invoke("ActivateEPJok", 0.8f);

        Invoke("ActivatePopup", 1.2f);
    }

    void ActivateBlur()
    {
        if (blurEffect != null)
        {
            blurEffect.SetActive(true);
        }
    }
    void ActivateEPMove()
    {
        AudioSource.PlayClipAtPoint(bellSound, Camera.main.transform.position);
        if (epMovementIcon != null)
        {
            epMovementIcon.SetActive(true);
        }
    }
    void ActivateEPAct()
    {
        if (epCommunicationIcon != null)
        {
            epCommunicationIcon.SetActive(true);
        }
    }
    void ActivateEPCom()
    {
        if (epActionIcon != null)
        {
            epActionIcon.SetActive(true);
        }
    }
    void ActivateEPJok()
    {
        if (epJockerIcon != null)
        {
            epJockerIcon.SetActive(true);
        }
    }

    void ActivatePopup()
    {
        if (popup != null)
        {
            popup.SetActive(true);
        }
        AudioSource.PlayClipAtPoint(tadaSound, Camera.main.transform.position);
    }

    void CloseResultScreen()
    {
        if (epMovementIcon != null)
        {
            epMovementIcon.SetActive(false);
        }

        if (epCommunicationIcon != null)
        {
            epCommunicationIcon.SetActive(false);
        }
        if (epActionIcon != null)
        {
            epActionIcon.SetActive(false);
        }

        if (epJockerIcon != null)
        {
            epJockerIcon.SetActive(false);
        }
        
        if (blurEffect != null)
        {
            blurEffect.SetActive(false);
        }

        if (popup != null)
        {
            popup.SetActive(false);
        }
    }
}
