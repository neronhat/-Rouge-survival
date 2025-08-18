using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class ItemCustom : MonoBehaviour
{

    public Image img;
    public int indexava;
    public MenuManager menumanager;

    // Start is called before the first frame update
    void Start()
    {
       
        this.GetComponent<Button>().onClick.AddListener(onlickpickava);
    }

    public void setdata(Sprite ava,int index)
    {
        img.sprite = ava;
        indexava = index;
    }

    public void onlickpickava()
    {
        CustomManager.instance.avatarplayer.sprite = img.sprite;
        DataManager.instance.setIndexava(indexava);
        SettingMenu.instance.playButtontab();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
