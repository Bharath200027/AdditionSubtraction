using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//[RequireComponent(typeof(MeshCollider))]

public class Drag : MonoBehaviour
{
    private Vector3 screenPoint;
    private Vector3 offset;
    public float MIN_X;
    public float MAX_X;
    public float MIN_Y;
    public float MAX_Y;
    public bool isSnapped;

    public enum MovementAxis { SidewaysAndUpDown = 0, Sideways = 1, UpDown = 2 }
    public MovementAxis Axes = MovementAxis.SidewaysAndUpDown;

    public void OnMouseDown()
    {
        if (Axes == MovementAxis.SidewaysAndUpDown)
        {
            screenPoint = Camera.main.WorldToScreenPoint(gameObject.transform.position);
            offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z));
        }
        else if (Axes == MovementAxis.Sideways)
        {
            screenPoint = Camera.main.WorldToScreenPoint(gameObject.transform.position);
            offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, screenPoint.y, screenPoint.z));
        }
        else if (Axes == MovementAxis.UpDown)
        {
            screenPoint = Camera.main.WorldToScreenPoint(gameObject.transform.position);
            offset = gameObject.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(screenPoint.x, Input.mousePosition.y, screenPoint.z));
        }
    }

    public void OnMouseDrag()
    {
        if (!isSnapped)
        {
            if (Axes == MovementAxis.SidewaysAndUpDown)
            {
                Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);

                Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + offset;
                transform.position = new Vector3(curPosition.x, Mathf.Clamp(curPosition.y, MIN_Y, MAX_Y), curPosition.z);
            }
            else if (Axes == MovementAxis.Sideways)
            {
                Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, screenPoint.y, screenPoint.z);

                Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + offset;
                transform.position = curPosition;
            }
            else if (Axes == MovementAxis.UpDown)
            {
                Vector3 curScreenPoint = new Vector3(screenPoint.x, Input.mousePosition.y, screenPoint.z);

                Vector3 curPosition = Camera.main.ScreenToWorldPoint(curScreenPoint) + offset;
                transform.position = curPosition;
            }
        }
    }

    public void OnMouseUp()
    {
        if (!isSnapped)
        {
            transform.position = new Vector3(gameObject.GetComponentInChildren<Transform>().position.x, gameObject.transform.position.y, gameObject.transform.position.z);
        }
    }

}