using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_radius : Upgrade_item
{
    public float rate_radius;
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
       // Debug.Log("radius");
        base_item.transform.localScale*=(1 + rate_radius);
    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {
        name_item = "Upgrade";
        name_detail = "+" + rate_radius*100 + "% range";
    }


    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
