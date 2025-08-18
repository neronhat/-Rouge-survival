using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_slow : Upgrade_item
{
    
    public float slow;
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
       // Debug.Log("slow");
        base_item.GetComponent<effect_dmg_arena>().rate_slow += slow;

    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {

        name_item = "Upgrade";
        name_detail = "+" + slow * 100 + "% speed slow(base: "+ (base_item.GetComponent<effect_dmg_arena>().rate_slow*100)+"%)";
    }


    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
