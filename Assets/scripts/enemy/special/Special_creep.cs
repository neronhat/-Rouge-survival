using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Special_creep : Enemy
{
   // public GameObject target;
    public Vector3 dir;

    public float max_dis;

    public float dis;

    public float rate_fire;

    public float first_fire;

    public int ammo;
    public GameObject bullet;

    public float angle_bullet;
    public GameObject pool_bullet;


    public List<GameObject> list_bullet = new List<GameObject>();

    public bool IsRanger;

    public int indexfiresound;

    // Start is called before the first frame update
    void Start()
    {
        cal_power();
        curr_hp = max_hp;
        target = FindObjectOfType<controller>().gameObject;
        //  sprite_enemy = GetComponentInChildren<GameObject>();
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
            Spawn_manager.instance.list_of_enemy.Remove(this.gameObject);
            UI_manger.instance.add_killed(Money);
            UI_manger.instance.AddAmountSpecialCreep();
            Pooling_exp.instance.reload_exp(this.gameObject);
        }
        // target.GetComponent<Stat>().curr_exp += exp;
    }

    public override void move()
    {
        if (target == null)
            return;

        else
        {
            //  dir = target.transform.position;
            manager_turn();
            check_dis();

            Vector3 dir = this.gameObject.transform.position - target.transform.position;
            // dir.Normalize();


            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            angle_bullet = angle;

            this.transform.localRotation = Quaternion.Euler(0, 0, angle + 135);
            sprite_enemy.transform.localRotation = Quaternion.Euler(0, 0, -(angle + 135));
            Debug.DrawRay(this.transform.position, this.transform.right + this.transform.up, Color.red);

            // transform.Translate((Vector3.right + Vector3.up) * Time.deltaTime * speed);
          //  GetComponent<Rigidbody2D>().velocity = (transform.right + transform.up) * Time.deltaTime * speed;

            if (dis < max_dis)
            {
                fire();
                if (IsRanger)
                {
                    // transform.Translate(Vector3.zero);
                    GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                }
                 else
                {
                    GetComponent<Rigidbody2D>().linearVelocity = (transform.right + transform.up) * 0.02f * speed;
                }
               
                
            }
            else
            {
                GetComponent<Rigidbody2D>().linearVelocity = (transform.right + transform.up) * 0.02f * speed;
            }
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.tag == "bullet")
        {
            is_atked(collision.GetComponent<bullet>().dmg);
        }
    }

    //public void is_atked(float damage)
    //{
    //    curr_hp -= damage;
    //    UI_manger.instance.add_dmg(damage);
    //}

    public void manager_life()
    {
        if (curr_hp <= 0)
        {
            die();
        }
    }

    public void check_dis()
    {
        dis = Vector2.Distance(this.transform.position, target.transform.position);

    }

    public virtual void fire()
    {


        if ((Time.time - first_fire) > rate_fire)
        {
            reload_bullet();

            SettingMaingame.instance.Playfireenemy(indexfiresound);
            first_fire = Time.time;
        }

    }

    public GameObject reload_bullet()
    {
        GameObject a = list_bullet.Find(x => x.activeInHierarchy == false);
        if (a == null) //ko có obj nao ẩn
        {
            a = create_bullet();
            //   a.SetActive(true);
            //     Debug.Log("null");
        }

        //     Debug.Log("!null");
        a.GetComponent<Bullet_enemy>().dmg = bullet_dmg;
        a.SetActive(true);
        reset_pos(a);
        return a;
    }


    public void reset_pos(GameObject bl)
    {

        bl.transform.position = this.transform.position;
        bl.transform.localRotation = Quaternion.Euler(0, 0, angle_bullet + 135);
    }


    public void load_bullet()
    {
        for (int i = 1; i <= ammo; i++)
        {
            create_bullet();
        }
    }

    public virtual GameObject create_bullet()
    {
        GameObject a = Instantiate(bullet, this.transform.position, Quaternion.Euler(0, 0, angle_bullet + 135));

        a.GetComponent<Bullet_enemy>().dmg = bullet_dmg;

        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(pool_bullet.transform);
        return a;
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
        //check_dis();
       
            manager_life();

            move();
        

    }
}
