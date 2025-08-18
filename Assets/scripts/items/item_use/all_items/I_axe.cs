using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_axe : I_Skill_passive
{

   

   // public float rate_using;
    public float curr_rate;

    public GameObject axe;


    public override void active_item()
    {
        if (controller.controller_player.is_dmg == true)
        {


            curr_rate = Random.Range(0, 100);
            if ((curr_rate / 100f) <= rate_using)
            {
                SettingMaingame.instance.Playskill(0);
                GameObject a = Instantiate(axe, trans_target, Quaternion.identity);
                a.SetActive(true);
                Destroy(a, 0.3f);
               
            }
            controller.controller_player.is_dmg = false;
        }
    }

    public void manager_axe()
    {
       
        if (controller.controller_player.is_dmg == true)
        {
            Debug.Log("ok");
            //GameObject a = Instantiate(axe, trans_target, Quaternion.identity);
            //a.SetActive(true);

          //  curr_rate = Random.Range(0, 100);
           // if ((curr_rate / 100f) <= rate_using)
            {

                GameObject a = Instantiate(axe, trans_target, Quaternion.identity);
                a.SetActive(true);
                Destroy(a, 0.3f);
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (controller.controller_player.is_dmg == true)
        //{
        //    Debug.Log("use axe");
        //    controller.controller_player.is_dmg = false;

        //}
        //  manager_axe();

        if (!UI_manger.instance.IsEndgame)
        {
            check_target();
            manager_dash();
        }
    }
}
