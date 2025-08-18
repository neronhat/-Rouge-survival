using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Normal_enemy : Enemy
{
   // public GameObject target;
    public Vector3 dir;
    // Start is called before the first frame update
    void Start()
    {
      
        curr_hp = max_hp;
        target = FindObjectOfType<controller>().gameObject;

        if (target.GetComponent<Stat>().curr_lv >= 2)
        {
            cal_power();
        }
    }



    public override void atk()
    {
        throw new System.NotImplementedException();
    }

    public override void die()
    {
        if (FindObjectOfType<UI_manger>().IsEndgame == false)
        {
            this.gameObject.SetActive(false);
            Spawn_manager.instance.quantity -= 1;
            UI_manger.instance.add_killed(Money);
            Spawn_manager.instance.list_of_enemy.Remove(this.gameObject);    
            Pooling_exp.instance.reload_exp(this.gameObject);
        }
      //  target.GetComponent<Stat>().curr_exp += exp;
    }

    public override void move()
    {
        if (target == null)
            return;

        else
        {
            //  dir = target.transform.position;
            manager_turn();
            Vector3 dir = this.gameObject.transform.position - target.transform.position;
            // dir.Normalize();


            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            this.transform.localRotation = Quaternion.Euler(0, 0, angle + 135);
            sprite_enemy.transform.localRotation = Quaternion.Euler(0, 0, -(angle + 135));
            Debug.DrawRay(this.transform.position, this.transform.right + this.transform.up, Color.red);

            GetComponent<Rigidbody2D>().linearVelocity = (transform.right + transform.up) * 0.02f * speed;
            //   transform.Translate((Vector3.right+Vector3.up) *Time.deltaTime*speed);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="bullet")
        {
            is_atked(collision.GetComponent<bullet>().dmg);
        }
    }

    //public void is_atked(float damage)
    //{
    //    curr_hp -= damage;
    //    UI_manger.instance.add_dmg(damage);
    //}

    public  void manager_life()
    {
        if(curr_hp<=0)
        {
            die();
        }
    }

   
    


    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            manager_touch(target);
        }
    }
    public void manager_turn()
    {
        Vector2 vec_turn = this.transform.position - target.transform.position;
        if (vec_turn.x > 0)
        {
            sprite_enemy.transform.localScale = new Vector2(1, 1);
        }
        else if (vec_turn.x < 0)
        {
            sprite_enemy.transform.localScale = new Vector2(-1, 1);
        }
    }


   



    // Update is called once per frame
    void Update()
    {
        //manager_turn();
        manager_life();
        move();
    }
}
