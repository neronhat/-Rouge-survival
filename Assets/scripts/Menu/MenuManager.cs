using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject PanelShop;

    //public string  

    public GameObject PanelQuit;
    void Start()
    {
        setupstart();
    }

    public void Onclickcloseshop()
    {

        PanelShop.SetActive(false);
        SettingMenu.instance.playButtonclose();
    }

    public void OnclickOpenshop()
    {

        PanelShop.SetActive(true);
        SettingMenu.instance.playButtonsound();
    }

    public void setupstart()
    {
        PanelShop.SetActive(false);
    }



    public void OnclickOpenGamePlay()
    {

        DataManager.instance.IndexScene = 2;
        SceneManager.LoadScene("Loading");
       
      //  SettingMenu.instance.playButtonsound();
    }

    public void OnclickQuitGame()
    {

        PanelQuit.SetActive(true);
        SettingMenu.instance.playButtonsound();
    }

    public void OnclickNOQuitGame()
    {

        PanelQuit.SetActive(false);
        SettingMenu.instance.playButtonsound();
    }

    public void OnclickYesQuitGame()
    {

        Application.Quit();
        SettingMenu.instance.playButtonsound();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
