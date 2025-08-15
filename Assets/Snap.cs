using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snap : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "lens")
        {
            other.transform.position = Vector3.Lerp(other.transform.position, transform.position, 0.5f);
            Debug.Log("Snapping");
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.tag == "lens")
        {
            other.transform.position = Vector3.Lerp(other.transform.position, transform.position, 0.5f);
        }
    }
}

