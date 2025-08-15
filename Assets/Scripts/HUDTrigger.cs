using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUDTrigger : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject hud,cursor;
    public GameObject interactableScripts;
    private void Start() {
        hud.SetActive(false);
        cursor.SetActive(false);
        interactableScripts.SetActive(true);
    }
    private void OnTriggerExit(Collider other) {
        hud.SetActive(!hud.activeSelf);
        cursor.SetActive(!cursor.activeSelf);
        if (interactableScripts)
            interactableScripts.SetActive(!interactableScripts.activeSelf);
    }
}
