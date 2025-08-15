using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TimelineController : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public PlayableDirector director;
    public Slider slider;
    public bool test;
    public bool isPlaying = false;
    public bool clicked = false;

    void Start()
    {
        slider.interactable = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            Toggle();
        }


        if (slider.interactable)
        {
            director.time = slider.value * director.duration;
            //director.Play();
            clicked = false;
        }

        else
        {
            slider.value = (float)director.time / (float)director.duration;
        }

        test = slider.interactable;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        slider.interactable = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        slider.interactable = false;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        clicked = true;
    }
    public void Toggle()
    {
        if (isPlaying)
        {
            director.Pause();

        }
        else
        {
            director.Play();
        }
        isPlaying = !isPlaying;
    }

}
