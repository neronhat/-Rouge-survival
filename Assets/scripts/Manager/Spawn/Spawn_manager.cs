using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn_manager : MonoBehaviour
{
    public static Spawn_manager instance;

    public int wave;
    public int max_quantity;
    public int quantity;

    public int max_enemy_can_spawn;



    public pooling_enemy pool_normal_enemy;

    public pooling_enemy[] pool_tier1_enemy;

    public pooling_enemy[] pool_tier2_enemy;

    public pooling_enemy[] pool_special_enemy;





    public int quantity_rate;
    public bool is_set_quantity_rate;
    public int number_per_rate;
    int rate_number_per_kill_rank;


    public int rate_lv;



    public List<GameObject> list_of_enemy = new List<GameObject>();

    public List<pooling_enemy> list_type = new List<pooling_enemy>();

    public int number_type;

    public float rate_spawn_time;
    public float min_time_spawn;
    public float max_time_spawn;

    public bool is_can_spawn;

    public float time_to_up_tier2;

   // public float rate_spawn_special;




    // Start is called before the first frame update
    void Start()
    {
       
        //  number_type = Random.Range(0, pool_ranger_enemy.Length);
        instance = this;
        // spawn();
     //   StartCoroutine(Test_enum(5f));
    }

    public void spawn_normal_enemy()
    {

       // Debug.Log("start");
       for (int i = quantity; i < max_quantity; i++)
        {
          GameObject a=  pool_normal_enemy.reload();
          //  a = pool_normal_enemy.reload();
         //   Debug.Log("quanity" + quantity);
            quantity++;
            list_of_enemy.Add(a);
        }
    }

    public void spawn_tier1_enemy(int number)
    {

        // Debug.Log("start");
        //for (int i = quantity; i < max_quantity; i++)
        //{
            GameObject a = pool_tier1_enemy[number].reload();
            //  a = pool_normal_enemy.reload();
            //   Debug.Log("quanity" + quantity);
            quantity++;
            list_of_enemy.Add(a);
        //}
    }

    public void spawn_tier2_enemy(int number)
    {

        // Debug.Log("start");
        //for (int i = quantity; i < max_quantity; i++)
        //{
            GameObject a = pool_tier2_enemy[number].reload();
            //  a = pool_normal_enemy.reload();
            //   Debug.Log("quanity" + quantity);
            quantity++;
            list_of_enemy.Add(a);
        //}
    }

    public void spawn_special_enemy(int number)
    {

       
        GameObject a = pool_special_enemy[number].reload();
       
        quantity++;
        list_of_enemy.Add(a);
       
    }









    public void manager_spawn_type_enemy()
    {
       // if(controller.controller_player.GetComponent<Stat>().curr_lv>=rate_lv)
        {
            // spawn_ranger_enemy();
            //   spawn_normal_enemy();



            if (UI_manger.instance.curr_min < time_to_up_tier2 )
            {
                int random = Random.Range(0, pool_tier1_enemy.Length);
                spawn_tier1_enemy(random);
            }

           else if (UI_manger.instance.curr_min > time_to_up_tier2)
            {
                int random = Random.Range(0, pool_tier2_enemy.Length);
                spawn_tier2_enemy(random);
            }

            int random_rate_special = Random.Range(0,100);
            if ((int)UI_manger.instance.curr_min >= random_rate_special)
            {
               int random_special = Random.Range(0,pool_special_enemy.Length);
                spawn_special_enemy(random_special);
            }


        }
        //else if (controller.controller_player.GetComponent<Stat>().curr_lv < rate_lv)
        //{
        //    int random = Random.Range(0, pool_tier1_enemy.Length);
        //    spawn_tier1_enemy(random);
          
        //   
        //}
    }

    public void manager_quantity_rate()
    {
        
        int curr_lv = controller.controller_player.GetComponent<Stat>().curr_lv;
        if (UI_manger.instance.killed != 0)
        {
            if (max_quantity <= max_enemy_can_spawn)
            {
                if (UI_manger.instance.killed <= quantity_rate && !is_set_quantity_rate)
                {

                    is_set_quantity_rate = true;
                }
                else if (UI_manger.instance.killed > quantity_rate && is_set_quantity_rate == true)
                {

                    rate_number_per_kill_rank++;
                    quantity_rate += (rate_number_per_kill_rank * number_per_rate);
                    quantity_rate *= 2;
                    max_quantity += (rate_number_per_kill_rank * number_per_rate)*2;
                    is_set_quantity_rate = false;
                }
            }
        }


    }   
   

    // IEnumerator Test_enum(float time)
    //{
        
    //    yield return new WaitForSeconds(time);
    //    Debug.Log("test");
    //    manager_spawn_type_enemy();
    //}



  

    public void manager_rate_time_spawn()
    {
       
        if(quantity<max_quantity)
        {
            rate_spawn_time+= Time.deltaTime;
            if(rate_spawn_time>=max_time_spawn)
            {
                manager_spawn();
                rate_spawn_time = 0;
            }
        }
    }

    public void manager_spawn()
    {
     
        if(quantity<max_quantity)
        {
          //  Debug.Log("ok");
            
            manager_spawn_type_enemy();
        }
    }


    // Update is called once per frame
    void Update()
    {

        if (UI_manger.instance.IsEndgame == false)
        {
            manager_quantity_rate();

            manager_rate_time_spawn();
        }
      //  manager_spawn();
     
    }
}
