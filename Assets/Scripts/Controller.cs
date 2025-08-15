using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Controller : MonoBehaviour
{
    public SliderController timeControl;
    [Header("Drag all Slides to be animated")]
    [Tooltip("Slides are Individual GameObjects")]
    public GameObject[] slides;

    [Header("Index content Button Goes Here")]
    public GameObject indexButtonPrefab;

    [Header("Populate the Index Layout Parent")]
    public GameObject indexHolder;

    public GameObject[] indexButtons;
    [Space]

    [Header("Delay between Animations")]
    [Tooltip("Change this to change delay between animations")]
    public float animDelay = 1f;
    [Header("Custom Delay for Slides in seconds")]
    [Range(0, 30f)]
    public float[] addedDelay;
    [Space]
    [Header("DEBUG INFO")]
    public int slidesCount;
    public int activeIndex = 0;
    public int currentChildCount;
    public float startTime = 0;
    public bool activity = false;
    //Checkpoint Buttons Spawn

    public TMP_Text currentSlideText;

    void Start()
    {
        startTime = Time.time;
        //slideDuration = new float[checkpoints.Length];
        slidesCount = slides.Length;
        //addedDelay = new float[slidesCount];

        //timeControl = GetComponent<TimeControl>();
        FillButtons();
        DeactivateAll();
        ActivateCurrent(0);
    }
    void Update()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //     var hit = new RaycastHit();
        //     if (Physics.Raycast(ray, out hit))
        //     {
        //         if (hit.collider.tag == "check")
        //         {
        //             ActivateCurrent(int.Parse(hit.collider.name));
        //         }
        //     }
        // }
    }
    public void DeactivateAll()
    {
        foreach (GameObject slide in slides)
        {
            // Transform[] children = checkpoint.GetComponentsInChildren<Transform>();
            // foreach (Transform child in children)
            // {
            //     child.gameObject.SetActive(false);
            // }
            // checkpoint.SetActive(false);
            int c = slide.transform.childCount;
            for (int i = 0; i < c; i++)
            {
                slide.transform.GetChild(i).gameObject.SetActive(false);
            }
            slide.SetActive(false);
        }
    }
    public void DeactivateIndex(int n)
    {

        // // Transform[] children = checkpoints[n].GetComponentsInChildren<Transform>();
        // Transform[] children = checkpoints[n].transform.GetComponentsInChildren<Transform>();
        // //Debug.Log("deactivating children");
        // foreach (Transform child in children)
        // {
        //     // Debug.Log("deactivating" + child.gameObject.name);
        //     child.gameObject.SetActive(false);
        // }
        int c = slides[n].transform.childCount;
        for (int i = 0; i < c; i++)
        {
            slides[n].transform.GetChild(i).gameObject.SetActive(false);
        }

    }
    public void ActivateCurrent(int n)
    {

        StopAllCoroutines();
        DeactivateIndex(activeIndex);
        activeIndex = n;
        startTime = Time.time;
        slides[n].SetActive(true);
        timeControl.SetSliderValue();
        print("Activating Slide:" + slides[n].name);
        currentSlideText.text = slides[n].name;
        StartCoroutine("PlayAnimation", activeIndex);
        if (slides[n].tag != "activity")
        {

            StartCoroutine("Switch");
        }

    }
    public void SwitchSlide()
    {
        StartCoroutine("Switch");

    }


    IEnumerator PlayAnimation(int n)
    {
        currentChildCount = slides[n].transform.childCount;
        //Debug.Log("CurrentTime" + time);
        for (int i = 0; i < currentChildCount; i++)
        {
            slides[n].transform.GetChild(i).gameObject.SetActive(true);
            yield return new WaitForSeconds(animDelay);
        }
        //print("OUTSIDE FOR LOOP");

    }
    IEnumerator Switch()
    {
        yield return new WaitForSeconds((currentChildCount * animDelay));
        if (activeIndex < slides.Length - 1)
            ActivateCurrent(activeIndex + 1);
    }
    void SetActiveIndex(int n)
    {
        activeIndex = n;
    }

    void FillButtons()
    {

        indexButtons = new GameObject[slides.Length];

        for (int i = 0; i < slides.Length; i++)
        {
            indexButtons[i] = Instantiate(indexButtonPrefab, indexHolder.transform);
            indexButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = slides[i].name;
            indexButtons[i].gameObject.name = i.ToString();
        }


    }

}
