using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckController : MonoBehaviour
{   
    void Update()
    {
        gameObject.SetActive(Input.GetJoystickNames().Length > 0);
    }
}
