using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_recipe : I_Skill_passive
{
    public override void active_item()
    {
        throw new System.NotImplementedException();
    }

    // Start is called before the first frame update
    void Start()
    {
        detail_item();
    }

    public override void detail_item()
    {
        // name_item = "Recipe: " + name_item;
        writing_detail = "Recipe: After purchasing this item, you will unlock additional stats in the following upgrades";
        name_detail = writing_detail;
       // name_detail += "(" + Max_cd + "s CD)";
    }


    // Update is called once per frame
    void Update()
    {
      //  detail_item();
    }
}
