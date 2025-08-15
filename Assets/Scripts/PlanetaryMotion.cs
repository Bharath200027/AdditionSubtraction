using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetaryMotion : MonoBehaviour
{
    /*
    Calculate acceleration and path using 
    
    GMm / r*r

    
    */
    [Header ("Values")]
    public float G;
    public float M;
    public float m;
    public float r;
    public float f;
    [Space]
    public GameObject Sun,Earth;

    private void FixedUpdate() {

        Vector3 direction = (Earth.transform.position - Sun.transform.position);
        r = direction.magnitude;  
        float f = -G*M*m / (r*r);
        Debug.Log(f);
        Earth.GetComponent<Rigidbody>().AddForce(direction.normalized*f,ForceMode.Acceleration);
        Earth.GetComponent<Rigidbody>().AddForce(transform.forward,ForceMode.Acceleration);


    }
  
}
