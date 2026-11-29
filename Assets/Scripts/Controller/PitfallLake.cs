using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PitfallLake : MonoBehaviour
{
    
    public GameObject Lake;
    
    public GameObject Jumper;
    

    public GameObject Rope;
    public GameObject Ship;

    public GameObject LakeShrink;
    public GameObject StepStone;

    public GameObject ObstacleSpawner;

    void Start()
    {
        reset();
        generate(1);
    }

    public void generate(int Randy)
    {

        LakeShrink.SetActive(Randy < 2);

        Lake.SetActive(Randy > 1);
        
        Rope.SetActive(Randy % 2 == 0);
        Ship.SetActive(Randy == 3);

        Jumper.SetActive(Randy > 1 && Random.Range(0, 6) == 0);

        StepStone.SetActive(Randy > 3);
        ObstacleSpawner.SetActive( ObstacleSpawner.activeSelf && Randy < 4);


    }

    private void reset()
    {
        Lake.SetActive(false);
        Jumper.SetActive(false);
        Rope.SetActive(false);
        LakeShrink.SetActive(false);
        StepStone.SetActive(false);
        Ship.SetActive(false);
    }
}
