using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PickMap : MonoBehaviour
{
    // Start is called before the first frame update
    public int indextMap;
    public Image spriteMap;
    void Start()
    {

        spriteMap = this.GetComponent<Image>();
        this.GetComponent<Button>().onClick.AddListener(onlickpickMap);
        if (DataManager.instance.getIndexMap2() == indextMap)
        {
            onlickpickMap();
        }
    }



    public void onlickpickMap()
    {
        DataManager.instance.setIndexMap2(indextMap);
        ManagerPick.instance.setMap(spriteMap.sprite);
        SettingMenu.instance.playButtontab();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
