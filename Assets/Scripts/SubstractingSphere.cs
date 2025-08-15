using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubstractingSphere : MonoBehaviour
{

    Material material;

    public bool active = false;
    public Marbles marbles;
    int n;
    public Material[] materials;
    void Start()
    {
        //material = GetComponent<MeshRenderer>().material;
    }
    public void Deactivate()
    {
        material = materials[0];

    }
    private void OnMouseDown()
    {
        if (active)
        {
            Debug.Log("Setting material to :" + materials[1].name);
            GetComponent<MeshRenderer>().material = materials[1];
            n = -1;
        }
        else
        {
            Debug.Log("Setting material to :" + materials[0].name);

            GetComponent<MeshRenderer>().material = materials[0];
            n = 1;
        }
        Debug.Log("Subtracting Sphere n :" + n);
        this.active = !this.active;
        marbles.SetValues(n);



    }

}