using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberSpawnerF : MonoBehaviour
{
    public GameObject[] numbers;
    int activeIndex = 0;
    

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame

    public void ActivateNumber(int index)
    {
        numbers[activeIndex].SetActive(false);
        numbers[index - 1].SetActive(true);
        activeIndex = index - 1;
    }

    public void DeActiveteNumber(int index)
    {
        numbers[index - 1].SetActive(false);
    }
}
