using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    //public static effect_manager instance; 
    public GameObject target;
    public float speed;
    public float speedbonus;
    [Header("slow")]
    public float rate_slow;
    public float curr_time_slow;
    public float max_time_slow;
    public bool is_slow;
    public bool is_cd_slow;
    [Header("stun")]

    public float curr_time_stun;
    public float max_time_stun;
    public bool is_stun;
    public bool is_cd_stun;

    [Header("Dmg_over_time")]

    public float max_time_over_dot;
    public float curr_time_over_dot;
    public float curr_time_dot;
    public float max_time_dot;
    public bool is_dot;
    public bool is_cd_dot;
    public float dmg_dot;

    [Header("force_back")]
    public float force;



    // Start is called before the first frame update
    void Start()
    {
        if (this.GetComponent<controller>() != null)
        {
            target = this.GetComponent<controller>().gameObject;
        }
        else
        {
            target = this.GetComponent<controller>().gameObject;
            speed = target.GetComponent<Stat>().speed;
        }


        //   target = this.gameObject;

        //     instance = this;
    }

    public void Slow(float rate_slow, float time_slow)
    {
        if (is_slow == false)
        {
            this.rate_slow = rate_slow;
            this.max_time_slow = time_slow;
            curr_time_slow = this.max_time_slow;
            speed = target.GetComponent<Stat>().Basespeed;
            speedbonus = target.GetComponent<Stat>().speed_bonus;
            is_slow = true;
        }

    }

    public void manager_slow()
    {
        if (is_slow)
        {
            is_cd_slow = true;


            target.GetComponent<Stat>().speed_bonus= (target.GetComponent<Stat>().speed_bonus) * (1 - rate_slow);
            target.GetComponent<Stat>().Basespeed = (target.GetComponent<Stat>().Basespeed) * (1 - rate_slow);


            is_slow = false;


        }
        if (is_cd_slow)
        {
            curr_time_slow -= Time.deltaTime;
            if (curr_time_slow <= 0)
            {

                target.GetComponent<Stat>().Basespeed = speed;
                target.GetComponent<Stat>().speed_bonus = speedbonus;
                is_cd_slow = false;
            }
        }
    }

    //stun
    public void Stun(float time_stun)
    {
        if (is_stun == false)
        {

            this.max_time_stun = time_stun;
            curr_time_stun = this.max_time_stun;
            is_stun = true;
        }

    }

    public void manager_stun()
    {
        if (is_stun)
        {
            is_cd_stun = true;



             target.GetComponent<controller>().rb.linearVelocity = Vector2.zero;
          //  target.GetComponent<Stat>().target = null;
            is_stun = false;


        }
        if (is_cd_stun)
        {
            curr_time_stun -= Time.deltaTime;
            if (curr_time_stun <= 0)
            {

                // target.GetComponent<Enemy>().speed = speed;
              //  target.GetComponent<Enemy>().target = FindObjectOfType<controller>().gameObject;
                is_cd_stun = false;
            }
        }
    }



    public void DOT(float dmg, float time_dot, float time)
    {
        if (is_dot == false)
        {
            dmg_dot = dmg;
            this.max_time_dot = time_dot;
            curr_time_dot = this.max_time_dot;
            max_time_over_dot = time;
            curr_time_over_dot = max_time_over_dot;
            is_dot = true;
        }

    }

    public void manager_dot()
    {
        if (is_dot)
        {
            is_cd_dot = true;


            // target.GetComponent<Enemy>().speed = 0;

            //  is_dot = false;


        }
        if (is_cd_dot)
        {
            curr_time_over_dot -= Time.deltaTime;
            curr_time_dot -= Time.deltaTime;
            if (curr_time_dot <= 0)
            {
                this.GetComponent<controller>().take_dmg(dmg_dot,Dmg_type.type.magic_dmg);
                // target.GetComponent<Enemy>().speed = speed;
                curr_time_dot = max_time_dot;
                // is_cd_dot = false;
            }
            if (curr_time_over_dot <= 0)
            {
                is_cd_dot = false;
                is_dot = false;
            }
        }
    }


    public void force_back(float force)
    {
        this.GetComponent<controller>().gameObject.GetComponent<Rigidbody2D>().AddForce(-(gameObject.transform.right + gameObject.transform.up) * force * Time.deltaTime);
    }



    public void losemana(float rateamount)
    {
        if(target.GetComponent<Stat>().curr_mana>0)
        {
            target.GetComponent<Stat>().curr_mana -= (rateamount* target.GetComponent<Stat>().max_mana);

            if (target.GetComponent<Stat>().curr_mana <= 0)
            {
                target.GetComponent<Stat>().curr_mana = 0;
            }

        }
        else if(target.GetComponent<Stat>().curr_mana<=0)
        {
            target.GetComponent<Stat>().curr_mana -= 0;
        }
    }



    public void Reset_effect()
    {
        is_stun = false;
        is_slow = false;
        is_dot = false;
        is_cd_dot = false;
    }




    // Update is called once per frame
    void Update()
    {
        manager_slow();
        manager_stun();
        manager_dot();
    }
}
