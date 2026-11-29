using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuUpdateInput : MonoBehaviour
{
    
    private bool isGamepad;
    public GameObject useKeyboard;
    public GameObject useGamepad;
    void Start()
    {
        isGamepad = GameManager.Instance.GetGamepad();
        updateInput();
    }

    void Update()
    {
        
    }

    private void updateInput()
    {
        useKeyboard.SetActive(!isGamepad);
        useGamepad.SetActive(isGamepad);
    }
}
