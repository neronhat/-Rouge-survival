using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_stack : Upgrade_item
{
    public int stack_up;
    // Start is called before the first frame update
    void Start()
    {
        set_upgrade_sprite();
    }

    public override void pick_up_item()
    {
        base_item.GetComponent<Items>().max_stack += stack_up;
        base_item.GetComponent<Items>().stack += stack_up;

    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {

        name_item = "Upgrade";
        name_detail = "+" + stack_up+ " stack";
    }


    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
