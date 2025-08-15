using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddSub : MonoBehaviour
{
    public NumberSpawnerF numberspawnerF;
    public NumberSpawnerS numberspawnerS;
    public int ans;
    public int fNum;
    public int sNum;
    public int Sfnum;
    public int Ssnum;
    public GameObject plus, minus;
    

    // Start is called before the first frame update
    void Start()
    {
        fNum = Random.Range(1, 9);
        print(fNum);
        numberspawnerF.ActivateNumber(fNum);
        sNum = Random.Range(1, (10 - fNum));
        print(sNum);
        numberspawnerS.ActivateNumber(sNum);
        ans = fNum + sNum;
        print(ans);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SubtractQues()
    {
        plus.SetActive(false);
        minus.SetActive(true);
        Sfnum = Random.Range(2, 9);
        print(Sfnum);
        numberspawnerF.ActivateNumber(Sfnum);
        Ssnum = Random.Range(1, Sfnum);
        print(Ssnum);
        numberspawnerS.ActivateNumber(Ssnum);
        ans = Sfnum - Ssnum;
        print(ans);
    }
}
