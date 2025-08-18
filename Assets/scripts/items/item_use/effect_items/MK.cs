using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MK : effect_dmg_arena
{
    public float stun_time;
    void Start()
    {
        is_dmg = false;
        this.transform.rotation = Quaternion.Euler(0, 0, controller.controller_player.arm.transform.localEulerAngles.z - 45f);
    }








    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (!is_dmg)
        {
            if (collision.gameObject.tag == "enemy")
            {

                collision.gameObject.GetComponent<Enemy>().is_atked(controller.controller_player.GetComponent<Stat>().dmg*critdmg);
                collision.gameObject.GetComponent<effect_manager>().Stun(stun_time);

            }

        }
    }


    // Update is called once per frame
    void Update()
    {

    }
}

