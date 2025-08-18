using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stat : MonoBehaviour
{
    public string NameHero;
    public int number;
    public enum main_atribute{ str,  agi,  intel}
   public main_atribute atribute;
    [Header("atribute")]

    public float main_atri;
    public float stre;
    public float agi;
    public float intel;
    [Header("atribute_per_lv")]
    public float stre_per_lv;
    public float agi_per_lv;
    public float intel_per_lv;
    [Header("stat_per_atribute")]
    public float hp_per_stre;
    public float regen_hp_per_stre;
    public float res_magic;
    public float res_magic_per_stre;

    public float mana_per_int;
    public float regen_mana_per_int;
    public float amp;
    public float amp_per_int;

    public float armor_per_agi;
    public float atk_speed_per_agi;
    public float atk_speed;

    public float dmg;
    public float dmg_per_main_atri;

    [Header("stat")]
    public float max_hp;
    public float curr_hp;
    public float max_mana;
    public float curr_mana;
    public float max_exp;
    public float curr_exp;
    public int Max_lv;
    public int curr_lv;
    public float armor;
    public float speed;
    public float Basespeed;

    public float last_max_hp;
    public float last_max_mana;

    public float max_armor_res_magic;
    public int time_repick;


    //[Header("Base")]
    //public float base_hp;
    //public float base_mana;
    //public float base_armor;
    //public float base_speed;
    //public float base_dmg;
    //public float base_res_magic;
    //public float base_hp_regen;
    //public float base_mana_regen;
    //public float base_amp;

    [Header("Stat bonus")]
    public float hp_bonus;
    public float mana_bouns;
    public float hp_regen_bonus;
    public float mana_regen_bonus;
    public float speed_bonus;
    public float armor_bonus;
    public float res_magic_bonus;
    public float dmg_bonus;
    public float amp_bonus;
    public float atk_bonus;
    public float stre_bonus;
    public float agi_bonus;
    public float int_bonus;

    public float extra_bonus_regen;
    public float extra_bonus_dmg;


    [Header("regen")]
    public bool is_live;
    public float regeneration_hp;
    public float regeneration_mana;

    public float time_per_regen_hp;
    public float time_per_regen_mana;

    public float max_time_per_regen_hp;
    public float max_time_per_regen_mana;
    [Header("lv_up")]
    public float percent_healing_hp;
    public float percent_regeneration_mana;

    [Header("avatar")]
    public Sprite avatar;
    public Sprite image_passive;
    public Sprite image_ult;


    private void Awake()
    {
        cal_stat();
    }

    // Start is called before the first frame update
    void Start()
    {
        curr_lv = 1;
        curr_hp = max_hp;
        curr_mana = max_mana;
        is_live = true;
    }

    public void manager_hp()
    {
        if(curr_hp<=0)
        {
            is_live = false;
            curr_hp = 0;
        }

        

    }
    
    public void manager_exp()
    {
        if (curr_lv < Max_lv)
        {
            if (curr_exp >= max_exp)
            {
                curr_lv += 1;
                lv_up();
                float remain_exp = Mathf.Abs(curr_exp - max_exp);
                curr_exp = remain_exp;

            }
        }
    }
    public void manager_regeneration()
    {
        if(is_live)
        {




            time_per_regen_hp += Time.deltaTime;
            time_per_regen_mana += Time.deltaTime;
            if (time_per_regen_hp >= max_time_per_regen_hp)
            {
                if (curr_hp < max_hp)
                {
                    curr_hp += regeneration_hp;
                }
                time_per_regen_hp = 0;
            }

            if (time_per_regen_mana >= max_time_per_regen_mana)
            {
                if (curr_mana < max_mana)
                {
                    curr_mana += regeneration_mana;
                }
                time_per_regen_mana = 0;
            }

        
        }
    }
    public void manager_hp_and_mana_overload()
    {
        if(curr_hp>max_hp)
        {
            curr_hp = max_hp;
        }
        if (curr_mana > max_mana)
        {
            curr_mana = max_mana;
        }

    }

    public void cal_stat()
    {
        //strg
        

        max_hp = ((stre_bonus+ stre) * hp_per_stre)+hp_bonus;
        regeneration_hp = ((stre_bonus + stre) * regen_hp_per_stre)+hp_regen_bonus+extra_bonus_regen;

        if (res_magic >= max_armor_res_magic)
            res_magic = max_armor_res_magic;
        else if (res_magic < max_armor_res_magic)
            res_magic = ((stre_bonus + stre) * res_magic_per_stre) + res_magic_bonus;
        //agi
        if (armor >= max_armor_res_magic)
            armor = max_armor_res_magic;
        else if (armor < max_armor_res_magic)
            armor = ((agi_bonus + agi) * armor_per_agi)+armor_bonus;

        atk_speed = ((agi_bonus+agi) * atk_speed_per_agi)+(atk_bonus*atk_speed_per_agi/3);
        //intel
        max_mana = ((int_bonus+intel) * mana_per_int)+mana_bouns;
        regeneration_mana = ((int_bonus + intel) * regen_mana_per_int)+mana_regen_bonus;
        amp = ((int_bonus + intel) * amp_per_int)+amp_bonus;


        if (GetComponent<PlayerEffect>().is_slow == false)
        {
            speed = Basespeed + speed_bonus;
        }




        switch(atribute)
        {
            case main_atribute.str:  { main_atri = (stre+stre_bonus);   break; }
            case main_atribute.agi: { main_atri = (agi+agi_bonus); break; }
            case main_atribute.intel: { main_atri = (intel+int_bonus); break; }
        }


        dmg = (main_atri * dmg_per_main_atri)+dmg_bonus+extra_bonus_dmg;

        





        //stre = Mathf.Round(stre);
        //agi = Mathf.Round(agi);
        //intel = Mathf.Round(intel);
       

    }



    public void lv_up()
    {
        //  curr_hp += percent_healing_hp * max_hp;
        //   curr_mana += percent_regeneration_mana * max_mana;
        last_max_hp = max_hp;
        last_max_mana = max_mana;
        stre += stre_per_lv;
        agi += agi_per_lv;
        intel += intel_per_lv;
        max_exp += 350;
        cal_stat();
        curr_hp = (max_hp * curr_hp) / last_max_hp;
        curr_mana = (max_mana * curr_mana) / last_max_mana;
        time_repick = 2;
     //   Debug.Log(max_hp);

        UI_manger.instance.manager_pause() ;
    }

    public void update_stat(float amount,main_atribute atri)
    {
        last_max_hp = max_hp;
        last_max_mana = max_mana;

        switch(atri)
        {
            case main_atribute.str: { stre_bonus += amount; break; }
            case main_atribute.agi: { agi_bonus += amount; break; }
            case main_atribute.intel: { int_bonus += amount; break; }
        }
        cal_stat();


        curr_hp = (max_hp * curr_hp) / last_max_hp;
        curr_mana = (max_mana * curr_mana) / last_max_mana;


    }


    public void use_mana(float mana_to_use)
    {
        curr_mana -= mana_to_use;
    }


    // Update is called once per frame
    void Update()
    {
        cal_stat();
        if (!UI_manger.instance.is_pause)
        {

            manager_hp_and_mana_overload();
            manager_hp();
            manager_exp();
            manager_regeneration();
        }
    }
}
