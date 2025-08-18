using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Axe : effect_dmg_arena
{
    // Start is called before the first frame update
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            if (collision.gameObject.tag == "enemy")
            {

                collision.gameObject.GetComponent<Enemy>().is_atked(dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);



            }
        }

        // Update is called once per frame
       
    }
}