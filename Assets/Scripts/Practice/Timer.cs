using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public Text textDisplay;
    public AddSub sub;


    public bool hasTimerStarted;
    public float EndTime;
    public float StartTime;
    public float CurrentTime;
    public float speed;

    void Start()
    {
        hasTimerStarted = true;
        CurrentTime = StartTime;
        textDisplay.text = "00:" + EndTime;
    }

    void Update()
    {
       
        if(hasTimerStarted)
        {
            StartTimer();
        }
      
    }

    private void StartTimer()
    {
        if(CurrentTime >EndTime)
        {
            CurrentTime -= Time.deltaTime/speed;
        }
        //else
        //{
        //    ResetTimer();
        //}
 
        if(CurrentTime < 10)
        {
            textDisplay.text = "00:0" + (int)CurrentTime;
        }
        else
        {
            textDisplay.text = "00:" + (int)CurrentTime;
        }
    }

    public void ResetTimer()
    {

        sub.SubtractQues();
        CurrentTime = StartTime;

    }
}
