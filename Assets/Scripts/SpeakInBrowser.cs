using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;
using UnityEngine.UI;
using TMPro;

public class SpeakInBrowser : MonoBehaviour
{
    public InputField inp;
    //   public TMP_InputField inp1;

   // string sampleText = "Hello world, how are you. This page allows you to generate random text strings using true randomness, which for many purposes is better than the pseudo-random number algorithms";
    public Button button;
    public Text textToDisplay;

    [DllImport("__Internal")]
    private static extern void HelloStringSpeech(string str);


    [DllImport("__Internal")]
    private static extern string SpeechRecognition();


    [DllImport("__Internal")]
    private static extern void Hello();

    /* void Start()
    {
        button.onClick.AddListener(Speak);
    }*/
    public void Speak()
    {
        HelloStringSpeech(inp.text);
       // HelloStringSpeech(sampleText);
    }

    public void PopUp()
    {
        Hello();
    }

    public void SpeechRecognize()
    {
        string str = SpeechRecognition();
        textToDisplay.text = str;
        Debug.Log("This is " + str);
    }

    public void getRecognizedText(string str)
    {
        Debug.Log("String is :" + str);
    }
     void Update()
    {
        if (inp.text == "1")
        {
            Speak();
        }
    }
}
