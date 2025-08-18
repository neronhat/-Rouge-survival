using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class upgrade_dmg : Upgrade_item
{
    public float dmg_up;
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
       // Debug.Log("dmg");
        base_item.GetComponent<effect_dmg_arena>().dmg += dmg_up;
    }


    public override void use_item()
    {
      
    }

   public override void detail_name()
    {
        name_item =  "Upgrade";
        name_detail = "+" + dmg_up+" Dmg (Base: "+ base_item.GetComponent<effect_dmg_arena>().dmg+")";
    }
  
    
    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
