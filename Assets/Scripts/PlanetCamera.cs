using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetCamera : MonoBehaviour
{
    public GameObject target;

    void Start()
    {

    }

    // Update is called once per frame
     private void LateUpdate() 
    {
         Quaternion lookOnLook =
        Quaternion.LookRotation(target.transform.position - transform.position);
 
        transform.rotation =
        Quaternion.Slerp(transform.rotation, lookOnLook,0.5f);
      
    }
}
