using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enigma : effect_dmg_arena
{
 
    public float force;
    public bool is_force;
    public float curr_time_force;
    public float rate_time_force;
    public float time_stun;
    public float maxTimeDmg;
    void Start()
    {
       
      
    }
   

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            //  Debug.Log("xuyen");

            if (is_dmg)
            {
                collision.gameObject.GetComponent<Enemy>().is_atked(dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);
        

            }
            else
            {
        
            }
            //if (is_force)
            //{
              
            //}
            collision.gameObject.GetComponent<effect_manager>().Stun(time_stun);
        
            collision.transform.position = Vector2.MoveTowards(collision.transform.position, this.gameObject.transform.position, Time.deltaTime*force);

        }
    }

    public void dmg_manager()
    {
        maxtime_dmg = Time.time;
        if ((maxtime_dmg - cur_time_dmg) >= rate_time_dmg)
        {
            is_dmg = true;

         //   Debug.Log(maxtime_dmg - cur_time_dmg);
            //  Debug.Log("dmg");

            cur_time_dmg = maxtime_dmg;
        }
        else
        {
            is_dmg = false;
        }



        //cur_time_dmg += Time.deltaTime;
        //if ((cur_time_dmg - maxtime_dmg) >= rate_time_dmg)
        //{
        //    is_dmg = true;


        //    Debug.Log("dmg");

        //    cur_time_dmg = 0;
        //    is_dmg = true;
        //}
        //else
        //{
        //    is_dmg = false;
        //}



        //if ((maxtime_dmg - curr_time_force) >= rate_time_force)
        //{
        //    is_force = true;


        //    curr_time_force = maxtime_dmg;
        //}
        //else
        //{
        //    is_force = false;
        //}




    }


    // Update is called once per frame
    void Update()
    {
        dmg_manager();

      
    }
}
