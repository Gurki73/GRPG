using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PifallHoles : MonoBehaviour
{
    
    public GameObject HoleLeft;
    public GameObject HoleCenter;
    public GameObject Ladder;
    public GameObject HoleRight;
    public GameObject PathLeft;
    public GameObject PathRight;
    
    void Start()
    {
        reset();
        generate(1);
    }

    public void generate(int Randy)
    {
        HoleLeft.SetActive(Randy < 3);
        PathLeft.SetActive(Randy > 2);
        HoleRight.SetActive(Randy < 3);
        PathRight.SetActive(Randy > 2);
        Ladder.SetActive(Randy < 4);
    }

    private void reset()
    {
        HoleLeft.SetActive(false);
        HoleCenter.SetActive(true);
        HoleRight.SetActive(false);
        Ladder.SetActive(false);
        PathLeft.SetActive(true);
        PathRight.SetActive(true);
    }


}
