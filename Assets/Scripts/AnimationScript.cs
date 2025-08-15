using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationScript : MonoBehaviour
{
    public GameObject parent;
    public float delay = 1f;
    // Start is called before the first frame update
    void Start()
    {
        List<GameObject> go = TraverseDFS(parent);
        foreach (GameObject g in go)
        {
       //     Debug.Log(g.name);
        }
        StartCoroutine("Activate", go);
    }
    IEnumerator Activate(List <GameObject> go)
    {
        foreach (GameObject g in go) {
            g.SetActive(true);
            yield return new WaitForSeconds(1);

        }
        

    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public List<GameObject> TraverseDFS(GameObject parent)
    {
        List<GameObject> children = new List<GameObject>();
        foreach (Transform node in parent.transform)
        { children.Add(node.gameObject);
            Debug.Log("Parent" + node.gameObject.name);
        }

        // store target gameObjects
        List<GameObject> targets = new List<GameObject>();

        if (parent != null)
        {
            targets.Add(parent);
        
        }
        
        foreach (GameObject child in children)
        {
            // pick out gameObject with the component
            if (child != null)
                targets.Add(child);

            // if child is a internal node, repeat.
            if (child.transform.childCount > 0)
                foreach (GameObject inn in TraverseDFS(child))
                    if (!targets.Contains(inn))
                        targets.Add(inn);
        }

        return targets;
    }
     //public List<GameObject> Traverse

}
