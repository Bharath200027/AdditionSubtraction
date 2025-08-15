using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateChildren : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        foreach (Transform go in GetComponentsInChildren<Transform>())
        {
            go.gameObject.SetActive(true);
        }
    }

}
