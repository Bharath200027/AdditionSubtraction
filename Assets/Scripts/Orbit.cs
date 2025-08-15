using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orbit : MonoBehaviour
{

    private Vector3 screenPoint;
    private Vector3 offset;
    public Vector3 speed;
    public Transform parentPlanet;
    public float rotationSpeed = .2f;
    bool clicked = false;
    public float radius;
    public bool isPlanet = false;
    public Camera cam;




    private void Start()
    {
        //cam.transform.rotation = Quaternion.LookRotation(transform.position - parentPlanet.transform.position);
                cam.transform.rotation =    Quaternion.LookRotation(transform.position - parentPlanet.transform.position);
        transform.rotation =    Quaternion.LookRotation(parentPlanet.transform.position-transform.position);


    }

    private void Update()
    {
        if (!clicked)
        {
            transform.RotateAround(parentPlanet.position, Vector3.up, rotationSpeed * Time.deltaTime);
            cam.transform.Rotate(Vector3.up,rotationSpeed * Time.deltaTime);
            //
        }

    }



    //<---------------------------------- DRAG FUNCTIONALITY------------------------------------------>
    void OnMouseDown()
    {
        //get point of dragging
        gameObject.transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z);
        screenPoint = Camera.main.WorldToScreenPoint(gameObject.transform.position);
        offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z));

    }
    void OnMouseDrag()
    {
        clicked = true;
        Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint);
        transform.localPosition = Vector3.Lerp(transform.localPosition,new Vector3(curPosition.x, transform.position.y, curPosition.z).normalized * radius,0.5f);
        cam.transform.rotation =    Quaternion.LookRotation(transform.position - parentPlanet.transform.position);
        transform.rotation =    Quaternion.LookRotation(parentPlanet.transform.position-transform.position);

    }
    private void OnMouseUp()
    {
        clicked = false;
    }


}
