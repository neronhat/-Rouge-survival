using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Upgrade_item : Items
{
   [Header("upgrade")]
    public GameObject base_item;

    public GameObject base_image;

   
    public override void pick_up_item()
    {
      
    }

    public override void use_item()
    {
      //  base_item.GetComponent<effect_dmg_arena>().dmg += dmg_up;
    }
    public void set_upgrade_sprite()
    {
        base_image = this.transform.parent.GetComponentInParent<Items>().gameObject;
        this.sprite = base_image.GetComponent<Items>().sprite;
      //  this.name = "Upgrade" + base_item;
    }

    public virtual void detail_name()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
