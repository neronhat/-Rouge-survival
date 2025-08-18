using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Void : effect_dmg_arena
{

   
    public float time_stun;
    public float maxTimeDmg;
    void Start()
    {


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
           
            collision.gameObject.GetComponent<effect_manager>().Stun(time_stun);



        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        //if (collision.gameObject.tag == "enemy")
        //{
        //    //  Debug.Log("xuyen");

 
        //    collision.gameObject.GetComponent<effect_manager>().Stun(time_stun);

           

        //}
    }

 

  


    // Update is called once per frame
    void Update()
    {
      


    }
}