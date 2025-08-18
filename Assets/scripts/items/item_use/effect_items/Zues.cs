using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class Zues : effect_dmg_arena
{
    public Rigidbody2D rb;
public bool isfire;

public GameObject target;
public float dis;
public float max_dis;
//  public int count_pass;
public float speed;
public float time_slow;
    public int index_enemy;
    
public List<GameObject> list_enemy = new List<GameObject>();
// Start is called before the first frame update
void Start()
{
    rb = this.GetComponent<Rigidbody2D>();
        index_enemy = 0;
    isfire = true;
    set_bullet();
        if(list_enemy.Count>0)
            target = list_enemy.ElementAt(index_enemy);
    }





private void OnTriggerEnter2D(Collider2D collision)
{



    if (collision.gameObject.tag == "enemy")
    {
        list_enemy.Add(collision.gameObject);
            // target = collision.gameObject;
            if (list_enemy.Count > 0)
            {
                target = list_enemy.ElementAt(index_enemy);
                Debug.Log("them");
            }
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
                    if (list_enemy.Count < index_enemy)
                    {
                        index_enemy++;
                    }
                    count_pass--;
                    SettingMaingame.instance.Playskill(26);
                    Debug.Log("trung");

                    if (index_enemy+1>list_enemy.Count)
                    {
                        Destroy(this.gameObject);
                    }


                    if (list_enemy.Count == 1)
                    {
                        Destroy(this.gameObject);
                    }
                    else
                        list_enemy.Remove(target);

                 

                }



            }
        }

        else Destroy(this.gameObject);


    }


    public void check_list()
    {
        for(int i=0;i<list_enemy.Count;i++)
        {
            if (list_enemy.ElementAt(i) == null)
                list_enemy.RemoveAt(i);
        }
    }



// Update is called once per frame
void Update()
{
    if (list_enemy.Count > 0)
    {

            check_list();

        if (count_pass > 0)
        {
            cal_point();
        }
        else Destroy(this.gameObject);

    }




}
}

