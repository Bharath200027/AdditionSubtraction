using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Box : MonoBehaviour {
    //  string[] tags = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
    public int boxNo;
    private void OnTriggerEnter (Collider other) {
        Debug.Log ("TriggerEntered");
        // if (tags.Contains (other.tag)) {
        Debug.Log (other.gameObject.tag);
        HaveAPlay.instance.ActivateNumber (this.boxNo, Int32.Parse (other.gameObject.tag));
        //other.GetComponent<DragObject> ().Respawn ();
        //Destroy (other.gameObject);
        //}
    }
    private void OnTriggerStay (Collider other) {

    }
}