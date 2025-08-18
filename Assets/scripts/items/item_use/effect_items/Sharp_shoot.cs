using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sharp_shoot : effect_dmg_arena
{

    // Start is called before the first frame update
    void Start()
    {

    }

    private void OnTriggerStay2D(Collider2D collision)
    {



        if (collision.gameObject.tag == "enemy")
        {
            if (is_dmg)
            {
                collision.gameObject.GetComponent<Enemy>().is_atked(dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);
                collision.gameObject.GetComponent<effect_manager>().Slow(rate_slow, rate_time_dmg);
             
            }
            is_dmg = false;

        }



    }

    public void sharp_shoot_manager()
    {
        cur_time_dmg += Time.deltaTime;
        if ((cur_time_dmg - maxtime_dmg) >= rate_time_dmg)
        {
            is_dmg = true;
            cur_time_dmg = 0;
            //is_dmg = true;
        }
        else
        {
           // is_dmg = false;
        }
    }

        // Update is called once per frame
        void Update()
    {
        sharp_shoot_manager();
    }
}
