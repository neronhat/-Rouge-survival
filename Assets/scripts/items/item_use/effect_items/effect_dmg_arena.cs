using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class effect_dmg_arena : MonoBehaviour
{

  

    public float dmg;
    public float cur_time_dmg;
    public float maxtime_dmg;
    public float rate_time_dmg;
    public int count_enemy;
    public bool is_dmg;
    public float rate_slow;

    public int count_pass;

    public float critdmg;

    public float rateDmg;

    public float rateAgilityDmg;

    public List<GameObject> l_enemy = new List<GameObject>();
    // Start is called before the first frame update
    void Start()
    {
     
        //is_dmg = false;
        //count_enemy = 0;
    }

   

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
        

    //    if (!is_dmg)
    //    {
    //        if (collision.gameObject.tag=="enemy")
    //        {
    //            count_enemy++;
               
    //           // count_enemy++;
    //            l_enemy.Add(collision.gameObject);
    //            collision.gameObject.GetComponent<Enemy>().curr_hp -= dmg * count_enemy;
    //            //  is_dmg = true;
    //        }
    //    }
    //}





    // Update is called once per frame
    void Update()
    {
       
    }
}
