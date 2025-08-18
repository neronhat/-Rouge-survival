using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickWeapon : MonoBehaviour
{
    public int indextweapon;
    public Image spritechac;

    public string pieces;
    public string Line;
    public string Atkspeed;


    // Start is called before the first frame update
    void Start()
    {
     
        this.GetComponent<Button>().onClick.AddListener(onlickpickWeapon);
        if(DataManager.instance.getIndexweapon2()==indextweapon)
        {
            onlickpickWeapon();   
        }
    }

 

    public void onlickpickWeapon()
    {
        DataManager.instance.setIndexWeapon2(indextweapon);
        ManagerPick.instance.setinfoWeapon(spritechac.sprite,pieces,Line,Atkspeed);
        SettingMenu.instance.playButtontab();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
