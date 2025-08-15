using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HaveAPlay : MonoBehaviour {
    public static HaveAPlay instance;
    [Header ("The Prefab to generated:")]
    [SerializeField] GameObject prefab;
    [Header ("position of Prefab")]

    [Header ("Prefab Matrix")]

    [Space]
    //public GameObject box1, box2, result;
    [Header ("Number Holders")]
    public GameObject[] box1numbers;
    public GameObject[] box2numbers;
    public GameObject[] resultnumbers;
    public GameObject resultTens;
    [Space]
    [Header ("Addition Data")]
    public int[] activeindex = {-1, -1, -1, -1 };
    public int num1, num2, ans;
    [Header ("Apples")]
    public GameObject[] box1, box2, result;

    void Awake () {
        if (instance != null)
            Destroy (instance);
        else
            instance = this;

        DontDestroyOnLoad (this);
    }

    void Start () {

    }
    //activate number of Given bx 
    //1. 
    //2
    //result

    public void ActivateNumber (int box, int number) {
        Debug.Log ("Activating Number" + number + "Box " + box);
        if (activeindex[box] > -1) {
            if (box == 0) {
                box1numbers[activeindex[box]].SetActive (false);
                box1numbers[number].SetActive (true);
                activeindex[box] = number;
                num1 = number;

            } else if (box == 1) {
                box2numbers[activeindex[box]].SetActive (false);
                box2numbers[number].SetActive (true);
                activeindex[box] = number;
                num2 = number;
            }
        }
        FillPrefabBoxes (box, number);
        GetResult ();

    }
    void GetResult () {
        ans = num1 + num2;
        if (ans > 9) {
            resultTens.SetActive (true);

        } else {
            resultTens.SetActive (false);
        }
        int number = ans % 10;
        resultnumbers[activeindex[2]].SetActive (false);
        resultnumbers[number].SetActive (true);
        activeindex[2] = number;
        FillPrefabBoxes (2, ans);

    }
    void FillPrefabBoxes (int box, int num) {
        //Vector3 spawnPos = spawnPoint[box].position;
        //int c = 0;

        /*
        Instantiate (prefab, spawnPos, Quaternion.identity);
        spawnPos.x += x_dist;
        num--;
        c++;
        if (c % rows == 0) {
            spawnPos.y -= y_dist;
            spawnPos.x = spawnPoint[box].position.x;
        }*/
        GameObject[] activebox = new GameObject[18];;
        if (box == 0) { activebox = box1; } else if (box == 1) { activebox = box2; } else if (box == 2) { activebox = result; }

        foreach (GameObject go in activebox) {
            go.SetActive (false);
        }
        for (int i = 0; i < num; i++) {
            activebox[i].SetActive (true);
        }
    }
}