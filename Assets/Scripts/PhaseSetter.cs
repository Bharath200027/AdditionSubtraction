using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhaseSetter : MonoBehaviour
{
   public UnityEvent SetPhase;

   private void OnTriggerEnter(Collider other) {
       if(other.tag == "moon"){
           SetPhase.Invoke();
       }
   }
}
