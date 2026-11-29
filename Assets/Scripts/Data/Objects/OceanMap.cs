using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Map_new Ocean", menuName = "Location/Ocean")]
public class OceanMap : ScriptableObject
{

    public struct OceanTransitArea
    {
        public Location borderingSea;
        public Vector2[] boundaryPoints; 
    }
    public Sprite OceanSprite;
    public Location OceanLocation;
    public bool isLandscape;
    public MeshCollider shipableArea;
    public OceanTransitArea[] transitToBorderingSeas;
    public Dictionary<Location, Vector2> allPorts;
    public Vector2[] possibleWaypoints;

    public void LoadScriptableObject()
    {
        if (OceanLocation == null)
        {
            Debug.Log("No Location chosen");
            return;
        }

        allPorts = new Dictionary<Location, Vector2>();

        foreach (Location neighbor in OceanLocation.Neigbohrs)
        {
            Debug.Log(neighbor.name);
            allPorts.Add(neighbor, Vector2.zero);
        }

        transitToBorderingSeas = new OceanTransitArea[OceanLocation.BorderingSeas.Length];

        for (int i = 0; i < OceanLocation.BorderingSeas.Length; i++)
        {
            Debug.Log("Bordeing Sea " + i + " found: " + OceanLocation.BorderingSeas[i].name);
            Vector2[] defaultSquare = new Vector2[2];
            defaultSquare[0] = new Vector2(-1,-1);
            defaultSquare[1] = new Vector2( 1, 1);
            transitToBorderingSeas[i] = new OceanTransitArea
            {
                borderingSea = OceanLocation.BorderingSeas[i],
                boundaryPoints = defaultSquare
            };
        }
    }
}