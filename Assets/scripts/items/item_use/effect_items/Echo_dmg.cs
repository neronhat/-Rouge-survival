using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Echo_dmg : effect_dmg_arena
{
    // Start is called before the first frame update
    void Start()
    {
        is_dmg = false;
        count_enemy = 0;
        count();
    }


    public void count()
    {
        if (Spawn_manager.instance.list_of_enemy != null)
        {
            foreach (var enemy in Spawn_manager.instance.list_of_enemy)
            {
                float dis = Vector3.Distance(enemy.transform.position, this.transform.position);
                if (dis <= this.GetComponent<CircleCollider2D>().radius)
                {
                    count_enemy++;
                }
            }
        }
    }






    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (!is_dmg)
        {
            if (collision.gameObject.tag == "enemy")
            {
            
                collision.gameObject.GetComponent<Enemy>().is_atked((dmg *count_enemy)+ ((dmg * count_enemy* controller.controller_player.GetComponent<Stat>().amp)/100));
              
                Debug.Log("dmg");
            }
           
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
