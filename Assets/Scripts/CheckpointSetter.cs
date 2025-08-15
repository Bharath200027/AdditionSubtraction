using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointSetter : MonoBehaviour
{
    public Controller controller;

    public void ActiveCheckpoint(int n)
    {

        controller.ActivateCurrent(n);
    }
}
