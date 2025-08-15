using System.Collections;
using System.Collections.Generic;
using UnityEngine;

 [ExecuteInEditMode]
 [RequireComponent (typeof(LineRenderer))]
public class DrawOrbit : MonoBehaviour
{


        
        public float radius = 1.0f;

       
         public int numSegments = 128;
         public float width = 0.01f;
         public Color color;
     void OnValidate()
     {
        DoRenderer();
     }
     

        public void DoRenderer ( ) {
            LineRenderer lineRenderer = gameObject.GetComponent<LineRenderer>();
            Color c1 = color;
            //lineRenderer.material = new Material(Shader.Find("Particles/Additive"));
            lineRenderer.SetWidth(width,width);
            lineRenderer.SetVertexCount(numSegments + 1);
            lineRenderer.useWorldSpace = false;

         float deltaTheta = (float) (2.0 * Mathf.PI) / numSegments;
            float theta = 0f;

            for (int i = 0 ; i < numSegments + 1 ; i++) {
                float x = radius * Mathf.Cos(theta);
                float z = radius * Mathf.Sin(theta);
            Vector3 pos = new Vector3(x, 0, z);
                lineRenderer.SetPosition(i, pos);
                theta += deltaTheta;
        }
    }

}
