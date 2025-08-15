using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class Phase : MonoBehaviour
{
  public string phaseName;
  public string phaseInfo;
  
  private void OnValidate() {
      phaseName = name;
  }
  private void OnTriggerEnter(Collider other) {
    Debug.Log(other.name);
    if(other.tag == "Moon"){
      GameManager.Instance.phaseName.text = phaseName;
      GameManager.Instance.phaseInfo.text = phaseInfo;

    }
  }
}
