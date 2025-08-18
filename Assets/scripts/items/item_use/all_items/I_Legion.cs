using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_Legion : I_Skill_buff
{



    private void Awake()
    {
        //target = FindObjectOfType<controller>().gameObject;
        //time_using = max_time_using;
        //Curr_cd = Max_cd;
    }

    public override void active_item()
    {
        target = FindObjectOfType<controller>().gameObject;
        time_using = max_time_using;
        Curr_cd = Max_cd;
        controller.controller_player.GetComponent<Stat>().atk_bonus += buff_speed_atk;
        controller.controller_player.GetComponent<Stat>().hp_regen_bonus += buff_hp_regen;
        skill.SetActive(true);
        skill.transform.SetParent(target.transform);
        skill.transform.position = target.transform.position;
        Debug.Log("buff");
    }

    public override void unactive_item()
    {
        controller.controller_player.GetComponent<Stat>().atk_bonus -= buff_speed_atk;
        controller.controller_player.GetComponent<Stat>().hp_regen_bonus -= buff_hp_regen;
        skill.SetActive(false);
        Debug.Log("debuff");
    }

    private void Start()
    {
        //  cast_in = target_cast.self;
        set_sprite();
    }

    // Update is called once per frame
    void Update()
    {
       // detail_item();
        rename();
        manager_dash();

    }

}
