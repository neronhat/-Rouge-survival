using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public class CreditManager : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject panelcredit;

    public GameObject Paneldonate;

    public TextMeshProUGUI[] listtext;

    void Start()
    {
        
    }

    public void openPanelcreidt()
    {
        panelcredit.SetActive(true);
        SettingMenu.instance.playButtonsound();
    }


    public void ClosePanelcreidt()
    {
        panelcredit.SetActive(false);
        closePanelDonate();
        SettingMenu.instance.playButtonsound();
    }

    public void openPanelDonate()
    {
       Paneldonate.SetActive(true);
        SettingMenu.instance.playButtonsound();
    }


    public void closePanelDonate()
    {
        Paneldonate.SetActive(false);
        SettingMenu.instance.playButtonsound();
    }


   public void onlickMomo()
    {
        clickCopy(listtext[0].text);
        SettingMenu.instance.playButtonsound();
    }

    public void onlickvcb()
    {
        clickCopy(listtext[1].text);
        SettingMenu.instance.playButtonsound();
    }


    public void clickCopy(string text)
    {
        GUIUtility.systemCopyBuffer=text;
      
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
