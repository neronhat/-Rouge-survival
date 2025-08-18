using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Bullet_enemy : MonoBehaviour
{
    public float max_life_time;
    public float life_time;
    public bool is_hide_bullet;
    public float dmg;
    public Dmg_type.type type_dmg;

    // Start is called before the first frame update
    void Start()
    {
        
        /// life_time = max_life_time;
        is_hide_bullet = false;
    }

    public void count_lifetime()
    {
        
        life_time -= Time.deltaTime;
        if (life_time <= 0)
        {
            //    Debug.Log("an");

            is_hide_bullet = true;
        }
    }

    public abstract void set_speed_bullet();



    // Update is called once per frame
    void Update()
    {
        

    }
}
