using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Numbers : MonoBehaviour {

    public GameObject[] numbers;

    public Transform[] topRow, bottomRow, carryRow;
    public Transform[] result;
    public Transform symbol;

    public int num1, num2, res;
    //int[] result = { 0, 0, 0, 0 };
    void Start () {
        GenerateRandomNumbers ();
    }

    // Update is called once per frame
    void Update () {

    }
    void GenerateRandomNumbers () {
        num1 = Random.Range (100, 999);
        num2 = Random.Range (100, 999);
        res = num1 + num2;
        FillRows ();
    }
    void FillRows () {
        int d;
        //TopRow;
        int n = num1;
        d = n % 10;
        n /= 10;
        print (d);
        Instantiate (numbers[d], topRow[2]);

        d = n % 10;
        n /= 10;
        Instantiate (numbers[d], topRow[1]);
        d = n % 10;
        n /= 10;
        Instantiate (numbers[d], topRow[0]);
        //bottomRow
        n = num2;
        d = n % 10;
        n /= 10;
        Instantiate (numbers[d], bottomRow[2]);
        d = n % 10;
        n /= 10;
        Instantiate (numbers[d], bottomRow[1]);
        d = n % 10;
        n /= 10;
        Instantiate (numbers[d], bottomRow[0]);

        // if(n<1000){}
    }
}