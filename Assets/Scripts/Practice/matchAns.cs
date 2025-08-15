using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class matchAns : MonoBehaviour
{
    static int index;
    public AddSub add;
    //public TMP_Text correct, wrong;
    public Button correctB, wrongB;
    public Timer timer;
    public NumberSpawnerAns numberSpawnerAns;
    public NumberSpawnerF numberSpawnerF;
    public NumberSpawnerS numberSpawnerS;
    static int i = 1;

    private void OnMouseDown()
    {
        if (this.gameObject.name == "ball 1")
            index = 1;
        else if (this.gameObject.name == "ball 2")
            index = 2;
        else if (this.gameObject.name == "ball 3")
            index = 3;
        else if (this.gameObject.name == "ball 4")
            index = 4;
        else if (this.gameObject.name == "ball 5")
            index = 5;
        else if (this.gameObject.name == "ball 6")
            index = 6;
        else if (this.gameObject.name == "ball 7")
            index = 7;
        else if (this.gameObject.name == "ball 8")
            index = 8;
        else if (this.gameObject.name == "ball 9")
            index = 9;
            CompareValue();
    }


    public void CompareValue()
    {
        if (i <= 2)
        {


            if (timer.CurrentTime != 0)
            {
                if (index == add.ans)
                {
                    i++;
                    print("i = " + i);
                    print("correct ans");
                    //correct.gameObject.SetActive(true);
                    correctB.gameObject.SetActive(true);
                    numberSpawnerAns.ActivateNumber(add.ans);
                    StartCoroutine(DisableCorrectText());

                    //wrong.gameObject.SetActive(false);
                    wrongB.gameObject.SetActive(false);
                    //if(i == 3)
                    //{
                    //    numberSpawnerF.DeActiveteNumber(add.Sfnum);
                    //    numberSpawnerS.DeActiveteNumber(add.Ssnum);
                    //    numberSpawnerAns.DeActiveteNumber(add.ans);
                        //timer.CurrentTime = 0;
                    //}
                }
                else
                {
                    print("wrong ans");
                    //wrong.gameObject.SetActive(true);
                    wrongB.gameObject.SetActive(true);
                    StartCoroutine(DisableWrongText());
                    //correct.gameObject.SetActive(false);
                    correctB.gameObject.SetActive(false);
                }
            }
        }

        //if (timer.EndTime == 0)
        //{
        //    if (index == add.ans1)
        //    {
        //        print("correct ans");
        //        correct.gameObject.SetActive(true);
        //        StartCoroutine(DisableCorrectText());
        //        IEnumerator DisableCorrectText()
        //        {
        //            yield return new WaitForSeconds(5f);
        //            correct.gameObject.SetActive(false);
        //        }
        //        wrong.gameObject.SetActive(false);
        //    }
        //    else
        //    {
        //        print("wrong ans");
        //        wrong.gameObject.SetActive(true);
        //        StartCoroutine(DisableWrongText());
        //        IEnumerator DisableWrongText()
        //        {
        //            yield return new WaitForSeconds(1f);
        //            wrong.gameObject.SetActive(false);
        //        }
        //        correct.gameObject.SetActive(false);
        //    }
        //}
    }
    IEnumerator DisableCorrectText()
    {
        yield return new WaitForSeconds(3f);
        //correct.gameObject.SetActive(false);
        correctB.gameObject.SetActive(false);
        numberSpawnerAns.DeActiveteNumber(add.ans);
        if (i<3)
        {
            timer.ResetTimer();
        }
        else
        {
            numberSpawnerF.DeActiveteNumber(add.Sfnum);
            numberSpawnerS.DeActiveteNumber(add.Ssnum);
            numberSpawnerAns.DeActiveteNumber(add.ans);
            timer.CurrentTime = 0;
            SceneManager.LoadScene("CutScene3");
        }

    }
        IEnumerator DisableWrongText()
        {
            yield return new WaitForSeconds(1f);
            //wrong.gameObject.SetActive(false);
            wrongB.gameObject.SetActive(false);
        }

    public void RestartScene()
    {
        i = 1;
        SceneManager.LoadScene("Practice");
        
    }
}
