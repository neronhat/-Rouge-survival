using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_stats : Upgrade_item
{
    public float dmg;
    public float speed;
    public float hp;
    public float mana;
    public float regen_hp;
    public float regen_mana;
    public float armor;
    public float res_magic;
    public float amp;
    public float atk_speed;
    public float stre_bonus;
    public float agi_bonus;
    public float int_bonus;


    public GameObject target;





    // Start is called before the first frame update
    private void Awake()
    {
        // base_item = this.transform.parent.gameObject;

       // target = FindObjectOfType<controller>().gameObject;
    }
    void Start()
    {
        target = FindObjectOfType<controller>().gameObject;
        name_detail = set_text();
        set_upgrade_sprite();
    }


    public override void pick_up_item()
    {
        target.GetComponent<Stat>().update_stat(stre_bonus,Stat.main_atribute.str);
        target.GetComponent<Stat>().update_stat(agi_bonus, Stat.main_atribute.agi);
        target.GetComponent<Stat>().update_stat(int_bonus, Stat.main_atribute.intel);

        target.GetComponent<Stat>().hp_bonus += hp;
        target.GetComponent<Stat>().curr_hp += hp;
        target.GetComponent<Stat>().mana_bouns += mana;
        target.GetComponent<Stat>().curr_mana += mana;
        target.GetComponent<Stat>().hp_regen_bonus += regen_hp;
        target.GetComponent<Stat>().mana_regen_bonus += regen_mana;
        target.GetComponent<Stat>().armor_bonus += armor;
        target.GetComponent<Stat>().res_magic_bonus += res_magic;
        target.GetComponent<Stat>().dmg_bonus += dmg;
        target.GetComponent<Stat>().atk_bonus +=atk_speed ;
        target.GetComponent<Stat>().amp_bonus += amp;
        target.GetComponent<Stat>().speed_bonus += speed;



    }


    public override void use_item()
    {

    }

    public string set_text()
    {


        if (stre_bonus != 0) name_detail += "+" + stre_bonus + " stre\n";
        if (agi_bonus != 0) name_detail += "+" + agi_bonus+ " agi\n";
        if (int_bonus != 0) name_detail += "+" + int_bonus + " int\n";

        if (dmg != 0) name_detail +="+"+ dmg + " dmg\n";
        if (speed != 0) name_detail += "+" + speed + " speed\n";
        if (hp != 0) name_detail += "+" + hp + " hp\n";
        if (mana != 0) name_detail += "+" + mana + " mana\n";
        if (regen_hp != 0) name_detail += "+" + regen_hp + " hp regen\n";
        if (regen_mana != 0) name_detail += "+" + regen_mana + " mana regen\n";
        if (atk_speed != 0) name_detail += "+" + atk_speed + " atk speed\n";
        if (armor != 0) name_detail += "+" + armor + " armor\n";
        if (res_magic != 0) name_detail += "+" + res_magic + " res magic\n";
        if (amp != 0) name_detail += "+" + amp + "% spell amp\n";
        return name_detail;
    }

    public override void detail_name()
    {
        name_item = "Upgrade";
        name_detail = set_text();
    }


    // Update is called once per frame
    void Update()
    {

       // detail_name();
    }
}
