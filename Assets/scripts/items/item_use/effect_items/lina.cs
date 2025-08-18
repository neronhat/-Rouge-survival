using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lina : effect_dmg_arena
{
   public float stun_time;
   public float time_delay;
    void Start()
    {
       // is_dmg = true;
        StartCoroutine(delaytime(time_delay));
    }


   public IEnumerator delaytime(float delay)
    {
        this.GetComponent<CircleCollider2D>().enabled = false;
       // is_dmg = true;
        yield return new WaitForSeconds(delay);
      //  Debug.Log("xong ");
        this.GetComponent<CircleCollider2D>().enabled = true ;
        //  is_dmg = false;
    }





    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (!is_dmg)
        {
            if (collision.gameObject.tag == "enemy")
            {

                collision.gameObject.GetComponent<Enemy>().is_atked((dmg) + ((dmg * controller.controller_player.GetComponent<Stat>().amp) / 100));
                collision.gameObject.GetComponent<effect_manager>().Stun(stun_time);

            }

        }
    }


    // Update is called once per frame
    void Update()
    {

    }
}
