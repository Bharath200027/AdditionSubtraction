using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorSet : MonoBehaviour
{
    public GameObject num;
    public void SetColor(Material mat)
    {
        num.GetComponent<MeshRenderer>().material = mat;
    }
}
