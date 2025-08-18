using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItem : MonoBehaviour
{
    // Start is called before the first frame update

    public bool IsBuy;
    public int Id;
    public Image imgPlayer;
    public TextMeshProUGUI TextName;
    public TextMeshProUGUI TextStre;
    public TextMeshProUGUI TextAgi;
    public TextMeshProUGUI TextIntel;
    public TextMeshProUGUI TextDmg;
    public TextMeshProUGUI TextArmor;
    public TextMeshProUGUI TextSpellAmp;
    public TextMeshProUGUI TextMainAttribute;
    [Header("status")]
    public GameObject buttonBuy;
    public TextMeshProUGUI TextBuy;

    void Start()
    {
        
    }

    public void setdata(int id,float str,float agi,float intel,float strepl,float agipl,float intelpl,GameObject Player)
    {
        checkstatus();
        Id = id;
        if(Player.GetComponent<Stat>().atribute.ToString()=="str") TextMainAttribute.color = Color.red;
       else if (Player.GetComponent<Stat>().atribute.ToString() == "agi") TextMainAttribute.color = Color.green;
       else if (Player.GetComponent<Stat>().atribute.ToString() == "intel") TextMainAttribute.color = Color.cyan;

        TextMainAttribute.text = "Main attribute: "+ Player.GetComponent<Stat>().atribute.ToString().ToUpper();
        
        TextStre.text = "Stre: " + str+"(+"+strepl+"/lv)";
        TextAgi.text = "Agi: " + agi + "(+" + agipl + "/lv)";
        TextIntel.text = "Intel: " + intel + "(+" + intelpl + "/lv)";

        TextDmg.text = "Dmg bonus: " + Player.GetComponent<Stat>().dmg_bonus;
        TextArmor.text = "Armor bonus: " + Player.GetComponent<Stat>().armor_bonus;
        TextSpellAmp.text = "Res magic bonus: " + Player.GetComponent<Stat>().res_magic_bonus;

        TextName.text = Player.GetComponent<Stat>().NameHero;
        imgPlayer.sprite = Player.GetComponent<Stat>().avatar;

    }     


    public void checkstatus()
    {
        if (IsBuy) buttonBuy.SetActive(false);
        else TextBuy.text = "Buy";
    }
        

    // Update is called once per frame
    void Update()
    {
        
    }
}
