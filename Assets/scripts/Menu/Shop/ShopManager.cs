using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    // Start is called before the first frame update

    public List<GameObject> listChac = new List<GameObject>();

    public GameObject Preshopitem;

    public List<GameObject> listItem;

    public GameObject HandleContent;

    public float RateSpaceY;
    public float spaceY;

    void Start()
    {
        setchac();
    }

    public void setchac()
    { 
     
        for(int i=0; i<listChac.Count;i++)
        {
            spaceY = RateSpaceY;
            HandleContent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, HandleContent.GetComponent<RectTransform>().rect.height + spaceY);
            GameObject a = Instantiate(Preshopitem);
            listItem.Add(a);
            a.GetComponent<ShopItem>().setdata(i,listChac[i].GetComponent<Stat>().stre, listChac[i].GetComponent<Stat>().agi
                , listChac[i].GetComponent<Stat>().intel, listChac[i].GetComponent<Stat>().stre_per_lv, listChac[i].GetComponent<Stat>().agi_per_lv
                , listChac[i].GetComponent<Stat>().intel_per_lv,listChac[i]);
            a.transform.position = Vector2.zero;
            a.transform.SetParent(HandleContent.transform);
            a.transform.localScale = new Vector3(1, 1, 1);
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
