using UnityEngine;
using System.Collections;

public class Spin : MonoBehaviour
{
public float spinSpeed = 10f;
void Update ()
{
transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime);
}

}