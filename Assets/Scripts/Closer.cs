using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Closer : MonoBehaviour
{
    private void OnEnable()
    {
        this.transform.parent.gameObject.SetActive(false);
    }
}
