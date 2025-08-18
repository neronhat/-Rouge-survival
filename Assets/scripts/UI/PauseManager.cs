using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    // Start is called before the first frame update
    public int numb;
    public List<GameObject> ListSkill = new List<GameObject>();
    public GameObject PrefabsSkill;
    public GameObject Holder;
    static public PauseManager instance;

    public controller Player;

    [Header("Text")]
    public TextMeshProUGUI TextLv;
    public TextMeshProUGUI TextStre;
    public TextMeshProUGUI TextAgi;
    public TextMeshProUGUI TextIntel;
    public TextMeshProUGUI TextDmg;
    public TextMeshProUGUI TextArmor;
    public TextMeshProUGUI TextSpeed;
    public TextMeshProUGUI TextResmagic;
    public TextMeshProUGUI TextAtkSpeed;
    public TextMeshProUGUI TextHp;
    public TextMeshProUGUI TextRegen;
    public TextMeshProUGUI TextMana;
    public TextMeshProUGUI TextRegenMana;
    public TextMeshProUGUI TextSpellAmp;


    public Image spriteHeroPick;
    public GameObject panel_skill_detail;


    private void Awake()
    {
        instance = this;
        //Player = FindObjectOfType<controller>();
        //Setlist();
        //SetText();
        //this.gameObject.SetActive(false);
    }
    void Start()
    {
        Player = FindObjectOfType<controller>();
        Setlist();
        SetText();
        this.gameObject.SetActive(false);
        // Setlist();
    }

    public void Setlist()
    { 
        for(int i=0;i<numb;i++)
        {
            GameObject a = Instantiate(PrefabsSkill, Holder.transform.position, Quaternion.identity);
           
            a.transform.SetParent(Holder.transform);
            a.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);

           // var b = a.GetComponentInChildren<GameObject>().gameObject;
            ListSkill.Add(a);
        }

    }



    public void SetText()
    {
        TextLv.text = "Lv: " + Player.GetComponent<Stat>().curr_lv;
        TextStre.text = "Str: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().stre+ Player.GetComponent<Stat>().stre_bonus), 1) + "(+" + Player.GetComponent<Stat>().stre_per_lv + "/lv)";
        TextAgi.text = "Agi: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().agi + Player.GetComponent<Stat>().agi_bonus), 1) + "(+" + Player.GetComponent<Stat>().agi_per_lv + "/lv)";
        TextIntel.text = "Int: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().intel + Player.GetComponent<Stat>().int_bonus), 1) + "(+" + Player.GetComponent<Stat>().intel_per_lv + "/lv)";
        TextDmg.text = "Dmg: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().dmg),1);
        TextArmor.text = "Armor: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().armor),1);
        TextResmagic.text = "ResMagic: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().res_magic),1);
        TextSpeed.text = "Speed: " + Player.GetComponent<Stat>().speed;
        TextAtkSpeed.text = "Base Attack Time: " + System.Math.Round((decimal)(Player.GetComponent<controller>().pool.rate_fire),1);
        TextHp.text = "Hp: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().max_hp),1);
        TextRegen.text = "Hp Regen/s: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().regeneration_hp),1);
        TextMana.text = "Mana: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().max_mana),1);
        TextRegenMana.text = "Mana Regen/s: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().regeneration_mana), 1);
        TextSpellAmp.text = "SpellAmp: " + System.Math.Round((decimal)(Player.GetComponent<Stat>().amp),1)+"%";

        spriteHeroPick.sprite = Player.spriteHero.sprite;

    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
