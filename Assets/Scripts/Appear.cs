using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Appear : MonoBehaviour {
    Vector3 startingScale;
    public float duration;
    public Vector3 incrementFactor;
    void Start () {
        startingScale = transform.localScale;
        gameObject.transform.localScale = Vector3.zero;
        incrementFactor = Vector3.one * (startingScale.x / duration);
    }

    // Update is called once per frame
    void Update () {
        if (transform.localScale.x < startingScale.x) {
            transform.localScale += incrementFactor;
        } else {
            transform.localScale = startingScale;
            enabled = false;
        }
    }
}