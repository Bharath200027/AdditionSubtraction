using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerScript : MonoBehaviour
{
    public string tagUnit;
    CubesActivity cubes;

    void Start()
    {
        cubes = GetComponentInParent<CubesActivity>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == tagUnit)
        {
            cubes.ActivateCube(int.Parse(tagUnit));
        }
    }
    // void OntTriggerExit
}
