using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubesActivity : MonoBehaviour
{
    //gameobject holder
    public GameObject[] tensHolder, onesHolder;

    //Number activated inside holder.
    public int active1Index = 0, active10Index = 0;
    //3d numbers
    public GameObject[] numbers1, numbers10;
    public GameObject success, failed;
    //the current number
    int currentNumber;
    void Start()
    {
        GenerateRandomNumber();
    }

    // Update is called once per frame
    public void GenerateRandomNumber()
    {
        numbers1[currentNumber % 10].SetActive(false);
        numbers10[currentNumber / 10].SetActive(false);
        currentNumber = Random.Range(1, 99);
        numbers1[currentNumber % 10].SetActive(true);
        numbers10[currentNumber / 10].SetActive(true);

    }

    public void ActivateCube(int i)
    {
        Debug.Log("Activating" + i);
        //increment 10
        if (i == 10)
            if (active10Index < 10)
                tensHolder[active10Index++].SetActive(true);

        //increment 1
        if (i == 1)
        {
            //if 9 are there
            if (active1Index < 10)
            {

                onesHolder[active1Index++].SetActive(true);
            }

            if (active1Index == 10 && active10Index < 10)
            {
                tensHolder[active10Index++].SetActive(true);
                foreach (GameObject go in onesHolder)
                {
                    go.SetActive(false);
                }
                active1Index = 0;
            }
        }
    }
    public void CheckResult()
    {
        StartCoroutine("DisplayMessage");
    }
    public void Clear()
    {
        foreach (GameObject go in onesHolder)
        {
            go.SetActive(false);
        }
        foreach (GameObject go in tensHolder)
        {
            go.SetActive(false);
        }
        active10Index = active1Index = 0;
    }
    IEnumerator DisplayMessage()
    {
        success.SetActive(false);
        failed.SetActive(false);
        if (active1Index == currentNumber % 10 && active10Index == currentNumber / 10)
        {
            success.SetActive(true);
            yield return new WaitForSeconds(4);
            success.SetActive(false);

        }
        else
        {
            failed.SetActive(true);
            yield return new WaitForSeconds(4);
            failed.SetActive(false);
        }
    }
}
