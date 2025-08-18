using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_cd :Upgrade_item
{
    public float rate_cd;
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
        base_item.GetComponent<Items>().Max_cd *= (1-rate_cd);
        base_item.GetComponent<Items>().Curr_cd *= (1 - rate_cd);

    }


    public override void use_item()
    {

    }

    public override void detail_name()
    {

        name_item = "Upgrade";
        name_detail = "-" + rate_cd * 100 + "% Cooldown(base CD: "+ base_item.GetComponent<Items>().Max_cd+"s)";
    }


    // Update is called once per frame
    void Update()
    {
       // detail_name();
    }
}
