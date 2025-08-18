using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hell_bear_slap : Bullet_enemy
{
    public bool is_damaged;



    public override void set_speed_bullet()
    {
       // throw new System.NotImplementedException();
    }


    // Start is called before the first frame update
    void Start()
    {
        
        life_time = max_life_time;
    }

    public void set_time_life()
    {
       

        if (is_hide_bullet)
        {
            life_time = max_life_time;
            this.gameObject.SetActive(false);
          //  this.GetComponent<TrailRenderer>().Clear();
           
            is_hide_bullet = false;
            is_damaged = false;
          
        }
        else
        {
           // set_speed_bullet();
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            
            
           if(is_damaged==false)
            {

               
                collision.gameObject.GetComponent<controller>().take_dmg(this.dmg,type_dmg);
                is_damaged = true;
            }
           
        }
    }


    // Update is called once per frame
    void Update()
    {
        set_speed_bullet();
        count_lifetime();

        set_time_life();

    }

   
}

