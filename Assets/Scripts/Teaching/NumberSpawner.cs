using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberSpawner : MonoBehaviour
{
    public GameObject[] numbers;
    int activeIndex=0;
    public bool color1 = true;
    GameObject number;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
    public void ActivateNumber(int index)
    {
        numbers[activeIndex].SetActive(false);
        numbers[index].SetActive(true);
        activeIndex = index;
    }
}
