using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_dmgcrit :Upgrade_item
{
    public float critdmg;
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
    base_item.GetComponent<effect_dmg_arena>().critdmg += critdmg;


}


public override void use_item()
{

}

public override void detail_name()
{

    name_item = "Upgrade";
    name_detail = "+" + (critdmg*100) + "%CritDmg(base: "+(base_item.GetComponent<effect_dmg_arena>().critdmg * 100)+"%)" ;
}


// Update is called once per frame
void Update()
{
   // detail_name();
}
}
