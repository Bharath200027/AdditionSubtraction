using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PlayerBehaviour : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Kinect;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadScene()
    {

        Debug.Log("Changing scene");
        string scene_name = EventSystem.current.currentSelectedGameObject.name;
        SceneManager.LoadScene(scene_name);
    }
}
