using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_Root : I_Skill_turn_on
{
    public GameObject player;
    public GameObject skill;



    public override void active_item()
    {
     //   Debug.Log("kich hoat");
        skill.SetActive(true);
        SettingMaingame.instance.Playskill(indexsoundskill);
    }
    public override void playsoundonetime()
    {
       // SettingMaingame.instance.Playskill(18);
    }

    public override void show_item()
    {
      //  Debug.Log("dot mana");
        skill.transform.position = player.transform.position;
    }

    public override void unactive_item()
    {
        skill.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<controller>().gameObject;
        set_sprite();
    }

    // Update is called once per frame
    void Update()
    {
        // detail_item();
        // rename();
        if (!UI_manger.instance.IsEndgame)
        {
            manager_dash();
        }
    }
}
