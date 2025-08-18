using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeRateAgility : Upgrade_item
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
        // Debug.Log("dmg");
        base_item.GetComponent<effect_dmg_arena>().rateAgilityDmg+=rateAgilityDmg;
    }


    public override void use_item()
    {

    }

    public void detail_name()
    {
        name_item = "Upgrade";
        name_detail = "+" + rateAgilityDmg + "rate agility dmg";
    }


    // Update is called once per frame
    void Update()
    {
        detail_name();
    }
}
