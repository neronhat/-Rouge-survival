using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Root_dmg : effect_dmg_arena
{
   
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
       
      
       
            if (collision.gameObject.tag == "enemy"&&is_dmg)
            {

                collision.gameObject.GetComponent<Enemy>().is_atked(dmg+(dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);
            collision.gameObject.GetComponent<effect_manager>().Slow(rate_slow, rate_time_dmg);
            

        }
           
           
        
    }

    public void root_manager()
    {
        maxtime_dmg = Time.time;
        if ((maxtime_dmg - cur_time_dmg) >= rate_time_dmg)
        {
            is_dmg = true;
         
            controller.controller_player.take_dmg((dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100), Dmg_type.type.pure_dmg);
            cur_time_dmg = maxtime_dmg;
        }
        else
        {
            is_dmg = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        root_manager();
    }
}
