using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Phases : MonoBehaviour
{
    public Transform[] phases;
    public Transform moon;
    public GameObject[] bodies;
    
    
    float scalefactor = 1;
    public TMP_Text currentPhase;
    private void OnTriggerEnter(Collider other) {
        currentPhase.text = other.name;
    }

    private void Update() {
        
    }
}
