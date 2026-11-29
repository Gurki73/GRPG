using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pittfall_Collider : MonoBehaviour
{

    public GameObject Pitfall;
    public GameObject Player;

    public bool isTunnel = false;
    public bool isLeft = false;

    public GameObject SpawnPathLeft;
    public GameObject SpawnPathRight;
    public GameObject SpawnTunnelLeft;
    public GameObject SpawnTunnelRight;

    void OnTriggerEnter2D (Collider2D other)
    {
        if (other.name == "Player"){
            
            if (isLeft  && isTunnel)
            {
                Pitfall.GetComponent<PitfallGenerator>().screen2Down();
                teleport(SpawnTunnelRight.transform);
            }
            if (isLeft  && !isTunnel)
            {
                Pitfall.GetComponent<PitfallGenerator>().screenDown();
                teleport(SpawnPathRight.transform);
            }
            if (!isLeft  && isTunnel)
            {
                Pitfall.GetComponent<PitfallGenerator>().screen2Up();
                teleport(SpawnTunnelLeft.transform);
            }
            if (!isLeft  && !isTunnel)
            {
                Pitfall.GetComponent<PitfallGenerator>().screenUp();
                teleport(SpawnPathLeft.transform);
            }
            
        }
    }


    private void teleport( Transform Spawn){

        Player.SetActive(false);
        Player.transform.position = Spawn.position;
        Player.SetActive(true);
    }
}
