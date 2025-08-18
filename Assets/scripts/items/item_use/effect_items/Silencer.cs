using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Silencer : effect_dmg_arena
{
   
    public float dot;
    public float rate_per_int;
    public float time;
    public float rate_time_per_dot;
    public float final_dmg;
    void Start()
    {
        is_dmg = false;
      
        
    }








    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (!is_dmg)
        {
            if (collision.gameObject.tag == "enemy")
            {
                dot = rate_per_int * controller.controller_player.GetComponent<Stat>().intel;
                final_dmg = (dot) + ((dot * controller.controller_player.GetComponent<Stat>().amp) / 100);

                collision.gameObject.GetComponent<effect_manager>().DOT(final_dmg, rate_time_per_dot, time);
                collision.gameObject.GetComponent<effect_manager>().Slow(rate_slow, time);
            }

        }
    }


    // Update is called once per frame
    void Update()
    {
        dot = rate_per_int * controller.controller_player.GetComponent<Stat>().intel;
        final_dmg = (dot) + ((dot * controller.controller_player.GetComponent<Stat>().amp) / 100);
    }
}
