using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandAnim : MonoBehaviour
{
    public Animator HandAnimator;
    // Start is called before the first frame update
    void Start()
    {
        HandAnimator.speed = 15f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandAnimator.SetTrigger("HandClosing");
        }
        if (Input.GetMouseButtonUp(0))
        {
            HandAnimator.SetTrigger("HandOpening");
        }
    }
}
