using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
   
    private void Awake()
    {
        //DontDestroyOnLoad(this);

    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
             GoToScene("CutScene");
        }
    }

    public void PlayCutScene()
    {
        SceneManager.LoadScene("CutScene");
    }

    public void GoToScene(string sceneName)
    {
        StartCoroutine(DelayGoToScene(sceneName));
    }

    public IEnumerator DelayGoToScene(string sceneName)
    {
        yield return new WaitForSeconds(0.1f);
        StopAllCoroutines();
        SceneManager.LoadScene(sceneName);
    }

    
    public void Quit()
    {
        Application.Quit();
    }
}

