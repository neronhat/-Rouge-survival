using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Techie : effect_dmg_arena
{
    // Start is called before the first frame update

    public float curr_time_exp;
    public float max_time_exp;
    public GameObject bomb;
    public bool is_plan;
    public float time_des;
    public bool is_count;
    void Start()
    {
        
    }
    public void cal_time()
    {
       
        if(is_plan)
        {
          GameObject a=  Instantiate(bomb, this.gameObject.transform.position, Quaternion.identity);
            SettingMaingame.instance.Playskill(24);
            a.SetActive(true);
            Destroy(a, time_des);
            is_plan = false;
            Destroy(this.gameObject);

        }
        if (is_count)
        {
            curr_time_exp += Time.deltaTime;
            if (curr_time_exp >= max_time_exp)
            {
                is_plan = true;
            }
        }
        else if(!is_count)
        {
            curr_time_exp = 0;
        }
    }



    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.tag=="enemy")
        {
            is_count = true;

           
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "enemy")
        {
            //   curr_time_exp = 0;
            is_count = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        cal_time();
    }
}
