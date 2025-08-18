using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    // Start is called before the first frame update

    public float first_fire;
    public float rate_fire;
    public float base_rate_fire;
    public int ammo;
    public GameObject bullet;
    public int Line;
    public float dmg;


    void Start()
    {
        
    }

    public void set_atk_speed()
    {
        if (base_rate_fire - controller.controller_player.GetComponent<Stat>().atk_speed < 0.1)
            rate_fire = 0.1f;
        else if(base_rate_fire - controller.controller_player.GetComponent<Stat>().atk_speed>=0.1f)
        rate_fire =base_rate_fire- controller.controller_player.GetComponent<Stat>().atk_speed;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
