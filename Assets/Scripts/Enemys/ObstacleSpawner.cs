using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{

    public GameObject[] obstacles;

    private List<GameObject> obstacleList = new List<GameObject>();
    private int index;

    void Awake()
    {
        InitObstacles();
    }

    void InitObstacles()
    {

        index = 0;

        //         for (int i = 0 ; i < 10 * obstacles.Length; i ++)
        //         {
        //             GameObject obj = Instantiate (obstacles [index], transform.position, Quaternion.identity);
        //             obstacleList.Add(obj);
        //             obstacleList[i].SetActive(false);
        //             index ++;
        // 
        //             if (index > obstacles.Length - 1) { index = 0;}
        //         }
    }

    void Start()
    {
        StartCoroutine(SpawnRandomOnstacles());
    }

    IEnumerator SpawnRandomOnstacles()
    {
        yield return new WaitForSeconds(Random.Range(2f, 9f));

        int index = Random.Range(0, obstacleList.Count - 1);
        int tries = 0;

        while (true)
        {
            if (!obstacleList[index].activeInHierarchy)
            {
                obstacleList[index].SetActive(true);
                break;
            }
            else
            {
                index = Random.Range(0, obstacleList.Count);
            }
            tries++;
            if (tries > 100) { break; }

        }
        StartCoroutine(SpawnRandomOnstacles());
    }
}
