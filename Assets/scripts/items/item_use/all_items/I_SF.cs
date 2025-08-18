using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_SF : I_Skill_passive
{

    
    

    public float Dmg;

    public bool is_break;

    public GameObject huska;


    public override void active_item()
    {
        huska.transform.position = controller.controller_player.transform.position;
        huska.SetActive(true);
        controller.controller_player.GetComponent<Stat>().extra_bonus_dmg = Dmg;
    }
    public void count_regen()
    {
        Dmg = RateBonusDmg*UI_manger.instance.amountspecialcreep;
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        count_regen();
        manager_dash();
      //  detail_item();
    }
}