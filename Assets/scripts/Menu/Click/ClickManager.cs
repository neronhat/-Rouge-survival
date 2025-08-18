using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ClickManager : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject panelaccepct;
    public GameObject panelplayer;

    public GameObject buttonPlay;
    public GameObject buttonDecline;

    public GameObject panelpick;

    public Image imgplayer;

    public bool isplaysoundvoice;


    void Start()
    {
   
    }


    public void CheckResult()
    {

    }


    public void onclickPlay()
    {
        buttonPlay.SetActive(false);
        StartCoroutine(openpanel(panelplayer, 2));
    }


    public void OnlickAccept()
    {
        // buttonPlay.SetActive(false);
        buttonDecline.SetActive(false);
        StartCoroutine(openpanel(panelaccepct, 1));
        imgplayer.sprite = GetComponent<CustomManager>().avatarplayerMenu.sprite;
        StartCoroutine(openpanel(panelpick, 3));
        ManagerPick.instance.setunclock();
        SettingMenu.instance.playButtonsound();
    }

    public void OnlickDecline()
    {
        setuppanel();
        SettingMenu.instance.playButtonsound();

    }

    public void OnclickExit()
    {
        setuppanel();
        SettingMenu.instance.playButtonsound();
        SettingMenu.instance.Playbacktomenu();

    }


    public void setuppanel()
    {
        buttonPlay.SetActive(true);
        panelplayer.SetActive(false);
        panelaccepct.SetActive(false);
        panelpick.SetActive(false);
        isplaysoundvoice = false;
    }


    public IEnumerator openpanel(GameObject panel,float time)
    {
        yield return new WaitForSeconds(time);
        panel.SetActive(true);
        buttonDecline.SetActive(true);
        if(panel.name== "PanelPlayer")
        {
            SettingMenu.instance.playmatchpick();
        }

        if (panel.name == "PanelPick")
        {
            SettingMenu.instance.playselect();
            if(isplaysoundvoice==false)
            {
                SettingMenu.instance.Playvoicepick();
                isplaysoundvoice = true;
            }
        }

    }
  

   
    // Update is called once per frame
    void Update()
    {
       

    }
}
