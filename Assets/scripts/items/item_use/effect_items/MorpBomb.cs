using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MorpBomb : effect_dmg_arena
{

    // Start is called before the first frame update

    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {


            collision.gameObject.GetComponent<Enemy>().is_atked(rateAgilityDmg*controller.controller_player.GetComponent<Stat>().agi);




        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}

