using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Buff_item : Upgrade_item
{
    [Header("Buff")]
    //public GameObject base_item;

    //public GameObject base_image;


    public float buff_regen_hp;
    public float buff_atk;
    public float buff_regen_mana;
    public float buff_atk_sp;
    public float buff_armor;
    public float buff_res_armor;
    public float buff_speed;
    public float BuffrateDmgasStre;


    public override void pick_up_item()
    {

    }

    public override void use_item()
    {
      
    }
    //public void set_upgrade_sprite()
    //{
    //    base_image = this.transform.parent.GetComponentInParent<Items>().gameObject;
    //    this.sprite = base_image.GetComponent<Items>().sprite;
      
    //}

    
}
