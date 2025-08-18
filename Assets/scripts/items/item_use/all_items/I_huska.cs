using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_huska : I_Skill_passive
{

    public float rate_regen_per_stre;
    public float rate_regen_hp;

    public float regen;

    public bool is_break;

    public GameObject huska;





   



    public override void active_item()
    {
        huska.transform.position = controller.controller_player.transform.position;
        huska.SetActive(true);
        controller.controller_player.GetComponent<Stat>().extra_bonus_regen = regen;
    }
    public void count_regen()
    {
        regen= ((controller.controller_player.GetComponent<Stat>().stre * rate_regen_per_stre) +
            ((controller.controller_player.GetComponent<Stat>().max_hp - controller.controller_player.GetComponent<Stat>().curr_hp) * rate_regen_hp));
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
     //   detail_item();
    }
}
