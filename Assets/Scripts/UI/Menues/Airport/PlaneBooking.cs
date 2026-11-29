using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaneBooking : MonoBehaviour
{
    [System.Serializable]
    public struct AirportInfo
    {
        public Location airportLocation;
        public Transform flag;

        public bool isTransferAirport;
    }
    public int numberOfDots = 10;
    public AirportInfo[] airports;

    private List<AirportInfo> availableAirports = new List<AirportInfo>();
    private List<AirportInfo> connectionAirports = new List<AirportInfo>();
     public Location currentLocation;
    private int index = -1;

    public Transform dot;
    Transform pos;

    bool select = true;

    void Start()
    {
        pos = this.transform.Find("Map").Find("Arc");
        populateAirports();
        ShowFlags();
        if (index >= 0)
        {
            DrawArcOnUI(FindCurrentAirport(), availableAirports[index]);
        }
    }

    private void populateAirports()
    {
         availableAirports = new List<AirportInfo>();
         AirportInfo current = FindCurrentAirport();
         foreach (AirportInfo newAirport in airports)
         {
            if (current.airportLocation == newAirport.airportLocation) {continue;}
            if (current.isTransferAirport && newAirport.isTransferAirport)
            {
                availableAirports.Add(newAirport);
                continue;
            }
            if (current.airportLocation.Conti == newAirport.airportLocation.Conti)
            {
                availableAirports.Add(newAirport);
            }
         }
    }

    void Update()
    {   
        if (select)
        {
            if (Input.GetButton("Jump"))
            {
                currentLocation = availableAirports[index].airportLocation;
                clearArc();
                populateAirports();
                ShowFlags();
                index = -1;
                if (index >= 0)
                {
                    DrawArcOnUI(FindCurrentAirport(), availableAirports[index]);
                }
                select = false;
            }
        }
        if (Input.GetButtonDown("R1"))
        {
            index ++;
            if (index > availableAirports.Count - 1) { index = 0;}
            clearArc();
            if (index >= 0)
            {
                DrawArcOnUI(FindCurrentAirport(), availableAirports[index]);
            }
            select = true;
        }
        if (Input.GetButtonDown("L1"))
        { 
            index --;
            if (index < 0) {index = availableAirports.Count -1;}
            clearArc();
            if (index >= 0)
            {
                DrawArcOnUI(FindCurrentAirport(), availableAirports[index]);
            }
            select = true;
        } 
    }

    private void clearArc()
    {
        foreach (Transform child in pos)
        {
            Destroy(child.gameObject);
        }
    }

    private void ShowFlags()
    {
        foreach (AirportInfo info in airports)
        {
            bool shouldShowAirport = info.airportLocation.Conti == currentLocation.Conti;
            
            if (FindCurrentAirport().isTransferAirport && info.isTransferAirport)
            {
                shouldShowAirport = true;
            }
            
            info.flag.gameObject.SetActive(shouldShowAirport);
            Transform pointer = info.flag.Find("pointer");
            Transform transfer = info.flag.Find("transfer");
            
            if (transfer != null)
            {
                 transfer.gameObject.SetActive(false);
            }
            pointer.gameObject.SetActive(info.airportLocation == currentLocation);
        }
    }
 

    private void DrawArcOnUI(AirportInfo start, AirportInfo end)
    {
        dot.gameObject.SetActive(true);
        Transform dotPrefab = dot;
        
        Vector3 flag1 = new Vector3( start.flag.position.x + 5.0f , start.flag.position.y - 20.0f, 0.0f);
        Vector3 flag2 = new Vector3( end.flag.position.x + 5.0f , end.flag.position.y - 20.0f, 0.0f);

        float distance = Vector3.Distance(flag1, flag2);
        
        numberOfDots = (int)(distance / 12);

        for (int i = 0; i < numberOfDots; i++)
        {
            float t = i / (float)(numberOfDots - 1);
            Vector3 dotPosition = Vector3.Lerp(flag1, flag2, t);
            Transform dotInstance = Instantiate(dotPrefab, dotPosition, Quaternion.identity);
            dotInstance.SetParent(pos, true);
        }
        dot.gameObject.SetActive(false);
    }

    private AirportInfo FindCurrentAirport()
    {
        foreach (var airportInfo in airports)
        {
            if (airportInfo.airportLocation == currentLocation)
            {
                return airportInfo;
            }
        }
        return default; // Return a default value if not found
    }
}
