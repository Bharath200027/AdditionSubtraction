using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InterfaceHandler : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    Animator UIAnimator;
    // bool collapse = false;
    bool playing = true;
    bool toggle = true;
    void Start()
    {
        //  UIAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayPause();
        }
    }
    public void ToggleMenu()
    {
        // animator.SetBool("collapse", collapse);
        UIAnimator.SetTrigger("collapse");

    }
    public void PlayPause()
    {
        if (playing)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
        playing = !playing;
    }
    public void ToggleSound()
    {
        toggle = !toggle;

        if (toggle)
            AudioListener.volume = 1f;

        else
            AudioListener.volume = 0f;
    }
    public void LoadMenu()
    {
        //LoadScene Here;
    }
}
