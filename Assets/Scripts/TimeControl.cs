
using UnityEngine.UI;
using UnityEngine;

public class SliderController : MonoBehaviour
{
    public Controller controller;
    public int sliderSections;
    public Slider slider;

    void Start()
    {

        sliderSections = controller.slides.Length - 1;
        Debug.Log(sliderSections);
        slider.maxValue = sliderSections;
    }

    // Update is called once per frame
    void Update()
    {
        // slider.value = controller.activeIndex;

    }
    public void SetSliderValue()
    {
        slider.value = controller.activeIndex;
    }
    public void ToggleSlider()
    {
        controller.activeIndex = (int)slider.value;
        controller.DeactivateAll();
        controller.ActivateCurrent(controller.activeIndex);
    }
}
