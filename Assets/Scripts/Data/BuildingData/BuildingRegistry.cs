using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingRegistry : MonoBehaviour
{
    public static BuildingRegistry Instance;

    private List<BuildingData> allBuildings;

    private void Awake()
    {
        Instance = this;

        allBuildings = new List<BuildingData>(
            Resources.LoadAll<BuildingData>("Buildings")
        );
    }

    public List<BuildingData> GetAllBuildings()
    {
        return allBuildings;
    }
}
