using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SplashSceneManager : MonoBehaviour
{
    // Start is called before the first frame update
    public float currTimeLoading;
    public bool isLoading;
    void Start()
    {
        Application.targetFrameRate = 60;
    }

    public void RunLoading()
    {

        //valueLoading = Random.Range(Time.deltaTime / 3, Time.deltaTime * 3);
        currTimeLoading -= Time.deltaTime;
        if (currTimeLoading <=0)
        {

            currTimeLoading = 0;

            if (!isLoading)
            {

                DataManager.instance.IndexScene = 1;
                SceneManager.LoadScene("Loading");
                isLoading = true;

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        RunLoading();
    }
}
