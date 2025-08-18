using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_count : Upgrade_item
{
    public int count;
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
        //  Debug.Log("CD");
        base_item.GetComponent<effect_dmg_arena>().count_pass += count;
       

    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {

        name_item = "Upgrade";
        name_detail = "+" + count  + "bounces(base: "+ base_item.GetComponent<effect_dmg_arena>().count_pass+")";
    }


    // Update is called once per frame
    void Update()
    {
        //detail_name();
    }
}
