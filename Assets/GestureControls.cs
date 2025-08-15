using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestureControls : MonoBehaviour
{
    public SimpleGestureListener listener;
    public Camera camera;
    
    private void Update() {
        switch( listener.currentGesture){
            case KinectGestures.Gestures.ZoomIn:
            camera.fieldOfView = 20f;
            break;
            case KinectGestures.Gestures.ZoomOut:
            camera.fieldOfView = 70f;
            break;
            case KinectGestures.Gestures.SwipeLeft:
            break;
            case KinectGestures.Gestures.SwipeRight:
            break;
            case KinectGestures.Gestures.SwipeDown:
            break;
            case KinectGestures.Gestures.SwipeUp:
            break;
    
    }}
}
