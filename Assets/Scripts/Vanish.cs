using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vanish : MonoBehaviour
{
    
    public float waitTime;
    private float countTime = 0f;
    
    void Update()
    {
        countTime += Time.deltaTime;

        if ( countTime > waitTime) {
            countTime = 0f;

            gameObject.SetActive(false);
        }

    }
}
