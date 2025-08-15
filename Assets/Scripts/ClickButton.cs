using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickButton : MonoBehaviour
{
    public CheckpointSetter setter;
    void Start()
    {
        setter = GetComponentInParent<CheckpointSetter>();
    }
    public void SetValue()
    {
        setter.ActiveCheckpoint(int.Parse(name));
        Debug.Log("Setting Value" + int.Parse(name));

    }
}
