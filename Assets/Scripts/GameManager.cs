using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{

    private static GameManager _instance;

    public static GameManager Instance { get { return _instance; } }

    public Slider scaleSlider;
    public Camera earthCam;
    public MouseOrbitalCamera mouseOrbital;
    public GameObject[] heavenlyBodies;
    public float[] localScales;
    public TMP_Text phaseName;
    public TMP_Text phaseInfo;
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        } else {
            _instance = this;
        }
    }
    private void Start() {
        localScales = new float[heavenlyBodies.Length];
        for(int i = 0;i<heavenlyBodies.Length;i++){
            localScales[i] = heavenlyBodies[i].GetComponent<Transform>().localScale.x;
        }
    }
    public void ChangeScale(){
        float value = scaleSlider.value;
        earthCam.fieldOfView = value;
        if(mouseOrbital.distance <scaleSlider.value){
            mouseOrbital.distance = scaleSlider.value+0.1f;
        }
        for(int i= 0;i<heavenlyBodies.Length;i++){
            heavenlyBodies[i].transform.localScale = Vector3.one*localScales[i]*value;
        }
    }
}


