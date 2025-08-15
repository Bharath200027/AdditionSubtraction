using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System.Linq;
public class Marbles : MonoBehaviour
{
    //changed spawning script 4 times for random
    public int[] points = new int[9];
    public int count;

    //List<Vector3> points = new List<Vector3>();

    [Space]

    [Header("Values")]
    //public int activeMarblecount;
    public int subtracted;
    public int result;
    public GameObject[] box1, box2, box3;
    public GameObject[] holder;
    // void Awake()
    // {
    //     if (marbles != null)
    //         Destroy(marbles);
    //     else
    //         marbles = this;

    //     DontDestroyOnLoad(this);
    // }
    void Start()
    {
        ObjectPositioning();
        ObjectSpawning();
    }

    void ObjectPositioning()
    {
        count = Random.Range(5, 9);

        // holder = new GameObject[count];
        subtracted = 0;
        result = count;
        box1[count].SetActive(true);
        box2[subtracted].SetActive(true);
        box3[result].SetActive(true);

        int start = count - 1;
        for (int j = 0; j < count; j++)
        {
            if (start > 8)
            {
                start = 0;
            }
            points[j] = start;
            start++;
        }
        //int i = 0; int r = 0;

        // while (i != count)
        // {
        //     r = Random.Range(0, 8);
        //     if (!points.Contains(r))
        //     {
        //         points[i] = r;
        //         i++;
        //         Debug.Log(r);
        //     }
        // }

    }

    void ObjectSpawning()
    {
        foreach (GameObject go in box1)
        {
            go.SetActive(false);
        }
        box1[count].SetActive(true);
        for (int i = 0; i < count; i++)
        {
            Debug.Log("Activating" + points[i]);
            holder[points[i]].SetActive(true);
            // holder[i].transform.position = points[i];
            holder[points[i]].GetComponent<SubstractingSphere>().active = true;
            // holder[i].transform.parent = gameObject.transform;

        }
    }
    public void SetValues(int n)
    {
        box2[subtracted].SetActive(false);
        box3[result].SetActive(false);

        subtracted = subtracted - n;
        result = result + n;

        box2[subtracted].SetActive(true);
        box3[result].SetActive(true);
    }
    public void ClearMarbles()
    {
        for (int i = 0; i < holder.Length; i++)
        {
            GameObject go = holder[i];
            go.GetComponent<SubstractingSphere>().Deactivate();
            go.GetComponent<SubstractingSphere>().active = false;
            go.SetActive(false);


        }
        box2[subtracted].SetActive(false);
        box3[result].SetActive(false);
        ObjectPositioning();
        ObjectSpawning();
    }
}