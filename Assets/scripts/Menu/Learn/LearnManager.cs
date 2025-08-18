using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearnManager : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject PanelLearn;

    public GameObject[] listpanel;


    void Start()
    {
        SetUp(0);
    }

    public void OnlickOpenLearn()
    {
        PanelLearn.SetActive(true);
        SettingMenu.instance.playButtonsound(); 
    }

    public void OnlickcloseLearn()
    {
        PanelLearn.SetActive(false);
        SettingMenu.instance.playButtonclose();

    }

    public void OnlickStat()
    {
        SetUp(0);
        SettingMenu.instance.playButtontab();
    }

    public void Onlickenemy()
    {
        SetUp(1);
        SettingMenu.instance.playButtontab();
    }

    public void OnlickItem()
    {
        SetUp(2);
        SettingMenu.instance.playButtontab();
    }





    public void SetUp(int index)
    {
       for(int i=0;i<listpanel.Length;i++)
        {
            if (i == index)
                listpanel[i].SetActive(true);
            else listpanel[i].SetActive(false);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
