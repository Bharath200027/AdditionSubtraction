using UnityEngine;
using System.Collections;
using DentedPixel;
    using UnityEngine.SceneManagement;

using UnityEngine.EventSystems;
public class OrbitalCamera:MonoBehaviour {
    public Transform target;
    public GameObject camera;
    public float distance = 20.0f;
    public float xSpeed = 2.0f;
    public float ySpeed = 2.0f;
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;
    public float distanceMin = 5f;
    public float distanceMax =70f;
    public float smoothTime = 2f;
    public float velocityMultiplier = 0.4f;
    float rotationYAxis = 0.0f;
    float rotationXAxis = 0.0f;
    public float velocityX = 0.0f;
    public float velocityY = 0.0f;
    public bool canDisable;
    public Vector2 dir;
    public float zoomValue;
    public int defaultdistance = 10;

    public Lean.Gui.LeanJoystick joystick;
    Quaternion defaultrot;Vector3 defaultpos; float defaultzoom;bool resetting;public Transform defaultCamTransform;
    Vector3 defaultAngles; 
    Quaternion rotation;Vector3 position;



    // Use this for initialization
    void Start() {
        Vector3 angles =defaultAngles = defaultCamTransform.transform.eulerAngles;
        rotationYAxis = angles.y;
        rotationXAxis = angles.x;

        defaultzoom = defaultdistance;

        zoomValue = defaultdistance;

    }
    void Update() {
      
        if (target) {

                velocityX += xSpeed * joystick.ScaledValue.x * 0.02f*velocityMultiplier;
                velocityY += ySpeed * joystick.ScaledValue.y * 0.02f*velocityMultiplier;


                rotationYAxis += velocityX;
                rotationXAxis -= velocityY;
                rotationXAxis = ClampAngle(rotationXAxis,yMinLimit,yMaxLimit);
                Quaternion toRotation = Quaternion.Euler(rotationXAxis,rotationYAxis,0);
                rotation = toRotation;


            if(zoomValue>=distance+1)
            {
                distance ++;
                camera.transform.rotation = rotation;
                camera.transform.position = position;
            }
            else if(zoomValue<=distance-1)
            {
                    distance--;
                camera.transform.rotation = rotation;
                camera.transform.position = position;
            }
            //Debug.Log("distance "+ distance + " zoomValue " + zoomValue);

            Vector3 negDistance = new Vector3(0.0f,0.0f,-distance);
            position = rotation * negDistance + target.position;
           
            if(velocityX!=0 || velocityY!=0){
                camera.transform.rotation = rotation;
                camera.transform.position = position;
                velocityX = Mathf.Lerp(velocityX,0,.5f);
                velocityY = Mathf.Lerp(velocityY,0,.5f);
            }

        }
        
    }
    public static float ClampAngle(float angle,float min,float max) {
        if (angle < -360F)
            angle += 360F;
        if (angle > 360F)
            angle -= 360F;
        return Mathf.Clamp(angle,min,max);
    }

    public void Zoom(int value){
        zoomValue += value;
        zoomValue = Mathf.Clamp(zoomValue,distanceMin,distanceMax);
      
    }
    public void Reset(){
        Debug.Log("Resetting");
        velocityX = velocityY = 0;
        distance = zoomValue = defaultzoom;
        camera.transform.position = position = defaultCamTransform.position;
        camera.transform.rotation = rotation = defaultCamTransform.rotation;
        rotationXAxis = defaultAngles.x;
        rotationYAxis = defaultAngles.y;
    }

    public void Load(){
        SceneManager.LoadScene("Intro");
    }


}
