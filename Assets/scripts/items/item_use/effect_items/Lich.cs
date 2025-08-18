using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class Lich : effect_dmg_arena
{
    public Rigidbody2D rb;
    public bool isfire;
    public GameObject first;
    public GameObject second;
    public GameObject target;
    public float dis;
    public float max_dis;
  //  public int count_pass;
    public float speed;
    public float time_slow;

    public List<GameObject> list_enemy= new List<GameObject>() ;
    // Start is called before the first frame update
    void Start()
    {
        rb = this.GetComponent<Rigidbody2D>();
        isfire = true;
        set_bullet();
    }

   


   
    private void OnTriggerEnter2D(Collider2D collision)
    {



        if (collision.gameObject.tag == "enemy")
        {
            list_enemy.Add(collision.gameObject);
            target = collision.gameObject;
            Debug.Log("them");
        }
       
    }
    
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
          
            {
                if (!list_enemy.Contains(collision.gameObject))
                {
                    list_enemy.Add(collision.gameObject);
                }
            }
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            list_enemy.Remove(collision.gameObject);

        }
    }
    public void set_bullet()
    {
        {
            if (isfire)
            {
               // this.transform.rotation = Quaternion.Euler(0, 0, controller.controller_player.arm.transform.localEulerAngles.z + 45f);


                int sign = 1;
                if (controller.controller_player.sprite_obj.transform.localScale.x <= 0) sign = 1;
                else if (controller.controller_player.sprite_obj.transform.localScale.x > 0) sign = -1;
                this.transform.localScale = new Vector3(this.transform.localScale.x * sign, this.transform.localScale.y, this.transform.localScale.z);

                rb.linearVelocity = (controller.controller_player.arm.transform.up +
                   controller.controller_player.arm.transform.right).normalized * (speed);

                isfire = false;
            }
            
           
            
        }
    }

   


    public void cal_dmg()
    {
       // if()
    }


    public void cal_point()
    {
         
            if (list_enemy.Count > 0)
            {
            

            target = list_enemy.ElementAt(0);
                
                dis = Vector2.Distance(this.transform.position, target.transform.position);
           
                {
                rb.linearVelocity = Vector3.zero;
                if (dis >= 0.1f)
                {
                    this.transform.position = Vector2.MoveTowards(this.transform.position, target.transform.position, Time.deltaTime * speed);
       
                }
                else if (dis < 0.1f)
                {

                  
                    target.gameObject.GetComponent<Enemy>().is_atked(dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);
                    target.gameObject.GetComponent<Enemy>().GetComponent<effect_manager>().Slow(rate_slow, time_slow);
                        count_pass--;
                    SettingMaingame.instance.Playskill(13);
                    Debug.Log("trung");
                    if (list_enemy.Count == 1)
                    {
                        Destroy(this.gameObject);
                    }
                    else
                    list_enemy.Remove(target);

                    if (target.transform.position.x <= this.transform.position.x) this.transform.localScale = new Vector3(-this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);
                    else if (target.transform.position.x > this.transform.position.x) this.transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y, this.transform.localScale.z);


                }



            }
            }
             


    }

    public void cal_turn()
    {
        if(list_enemy.Count>1)
        second = list_enemy.ElementAt(1);
    }



    // Update is called once per frame
    void Update()
    {
        if (list_enemy.Count > 0)
        {



            if (count_pass > 0)
            {
                cal_point();
            }
            else Destroy(this.gameObject);
           
        }
        
        
        

    }
}
