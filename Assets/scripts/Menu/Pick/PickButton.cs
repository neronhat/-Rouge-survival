using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PickButton : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject preChac;

    public int indextchac;
    public Image spritechac;
    public float pointunlock;

    void Start()
    {
       
        setinfo();
        this.GetComponent<Button>().onClick.AddListener(onlickpickChac);
        if (DataManager.instance.getIndexplayer2() == indextchac)
        {
            onlickpickChac();
        }
    }

    public void setinfo()
    {
        spritechac.sprite = preChac.GetComponent<Stat>().avatar;

    }

    public void setspritestatus()
    {
        if (pointunlock <= DataManager.instance.getPrize())
        {
            spritechac.color = Color.white;
        }
        else spritechac.color = Color.gray;

    }
    public void onlickpickChac()
    {
        if (pointunlock <= DataManager.instance.getPrize())
        {
            DataManager.instance.setIndexPlayer2(indextchac);
            ManagerPick.instance.setinfo(preChac.GetComponent<Stat>().avatar, preChac.GetComponent<Stat>().NameHero, preChac.GetComponent<Stat>().atribute.ToString());
            SettingMenu.instance.playButtontab();
            SettingMenu.instance.Playvoicehero(indextchac);
        }
     

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
