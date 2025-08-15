using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EarthCamera : MonoBehaviour
{
    [SerializeField]
    Transform moon;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
     transform.LookAt(moon);   
    }
}
