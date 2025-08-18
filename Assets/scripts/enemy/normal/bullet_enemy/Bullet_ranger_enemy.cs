using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_ranger_enemy : Bullet_enemy
{
    public Rigidbody2D rb;
    public float speed;
    public bool isfire;
    public int curr_pieces;
    public int max_pieces;

    public bool isStun;
    public float timeStun;
    public bool isSlow;
    public float timeSlow;
    public float rateSlow;
    public bool isPoision;
    public float DmgPosion;
    public float TimePosion;
    public float rateTimePosion;

    public bool Isdrawnmana;
    public float ManaDrawn;


    public override void set_speed_bullet()
    {



        if (isfire)
        {
            rb.linearVelocity = (this.transform.up +
               this.transform.right).normalized * (speed);


            //Debug.Log("fire"+ (controller.controller_player.arm.transform.up +
            //       controller.controller_player.arm.transform.right) * (speed));
            isfire = false;
        }


    }

    // Start is called before the first frame update
    void Start()
    {
        life_time = max_life_time;
        curr_pieces = max_pieces;
        rb = this.gameObject.GetComponent<Rigidbody2D>();
        isfire = true;
        //  set_speed_bullet();
    }

    public void set_time_life()
    {


        if (is_hide_bullet)
        {
            life_time = max_life_time;
            this.gameObject.SetActive(false);
            this.GetComponent<TrailRenderer>().Clear();
            curr_pieces = max_pieces;
            is_hide_bullet = false;
            isfire = true;
        }
        else
        {
           set_speed_bullet();
        }


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.GetComponent<controller>().take_dmg(dmg, type_dmg);

            if(isStun)
            {
                collision.GetComponent<PlayerEffect>().Stun(timeStun);
            }
            if(isSlow)
            {
                collision.GetComponent<PlayerEffect>().Slow(rateSlow, timeSlow);
            }
            if(isPoision)
            {
                collision.GetComponent<PlayerEffect>().DOT(dmg/3, rateTimePosion, TimePosion);
            }

            if(Isdrawnmana)
            {
                collision.GetComponent<PlayerEffect>().losemana(ManaDrawn);
            }

            curr_pieces -= 1;
            if (curr_pieces <= 0)
            {
                is_hide_bullet = true;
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
