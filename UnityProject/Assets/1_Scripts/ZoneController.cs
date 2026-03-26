using System;
using UnityEngine;
using System.Collections;

public class ZoneController : MonoBehaviour
{
    
    GameObject hidingZoneUp;
    GameObject hidingZoneDown;

    void Start()
    {
        // Get hiding zone up and down children
        hidingZoneUp = gameObject.transform.GetChild(0).gameObject;
        hidingZoneDown = gameObject.transform.GetChild(1).gameObject;
    }

    void FixedUpdate()
    {
        if(transform.position.y < 0)
        {
            // Hide up
            hidingZoneUp.SetActive(false);
        }
        else
        {
            // Hide down
            hidingZoneDown.SetActive(false);
        }
    }

}
