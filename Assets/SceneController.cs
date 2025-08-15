using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;
using UnityEngine.UI;
public class SceneController : MonoBehaviour
{
    public PlayableDirector timeline;
    public Text pausePlay;
    bool playing = true;
    public void LoadSceneByName(string Name){
        SceneManager.LoadScene(Name);
    }
    public void LoadSceneByBuildIndex(int index){
        SceneManager.LoadScene(index);
    }
    public void Exit(){
        Application.Quit();
    }
     public void TimelinePlayPause()
    {

        if(timeline)
        {
            if(playing)
            {
                timeline.Pause();
                pausePlay.text = "PLAY";
            }
            else
            {
                timeline.Play();
                pausePlay.text = "PAUSE";
            }
            playing = !playing;
        }
    }  
}
