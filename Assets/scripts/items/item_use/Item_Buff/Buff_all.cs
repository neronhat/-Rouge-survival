using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff_all : Buff_item
{
   
    // Start is called before the first frame update
    private void Awake()
    {
        // base_item = this.transform.parent.gameObject;


    }
    void Start()
    {
        set_upgrade_sprite();
    }


    public override void pick_up_item()
    {

        base_item.GetComponent<I_Skill_buff>().buff_hp_regen += buff_regen_hp;

        base_item.GetComponent<I_Skill_buff>().buff_speed_atk += buff_atk_sp;

        base_item.GetComponent<I_Skill_buff>().buff_atk += buff_atk;

        base_item.GetComponent<I_Skill_buff>().buff_armor += buff_armor;

        base_item.GetComponent<I_Skill_buff>().buff_res_armor += buff_res_armor;

        base_item.GetComponent<I_Skill_buff>().buff_speed += buff_speed;

        base_item.GetComponent<I_Skill_buff>().buffDmgasStre += BuffrateDmgasStre;


    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {
        name_item = "Upgrade";
        // name_item = "Upgrade";
        if (buff_regen_hp!=0)
        name_detail = "+" + buff_regen_hp + " Regen Hp\n";
       if (buff_atk_sp != 0)
        name_detail = "+" + buff_atk_sp + " Atk Speed\n";
        if (buff_atk != 0)
            name_detail = "+" + buff_atk + " Dmg\n";
        if (buff_armor != 0)
            name_detail = "+" + buff_armor + " Armor\n";
        if (buff_res_armor != 0)
            name_detail = "+" + buff_res_armor + " Res\n";
        if (buff_regen_mana != 0)
            name_detail = "+" + buff_regen_mana + " Regen Mana\n";
        if (buff_speed != 0)
            name_detail = "+" + buff_speed + " Speed\n";
        if(BuffrateDmgasStre!= 0)
        {
            name_detail = "+" + BuffrateDmgasStre+ " Stre Multiplier (base: " + base_item.GetComponent<I_Skill_buff>().buffDmgasStre + ")\n";
        }


    }


    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
