using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exp_orb : MonoBehaviour
{
    public float speed;
    public float max_dis;
    public float dis;
    public float exp_point;
    public GameObject target;
    // Start is called before the first frame update
    void Start()
    {
        target = FindObjectOfType<Stat>().gameObject;
    }

    public void set_exp(float point)
    {
        exp_point = point;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            be_taken();
            SettingMaingame.instance.Playexp();
        }
    }
    public void be_taken()
    {
        target.GetComponent<Stat>().curr_exp += exp_point;
        this.gameObject.SetActive(false);

    }

    public void cal_dis()
    {
       dis = Vector2.Distance(this.transform.position, controller.controller_player.transform.position);
        if(dis<=max_dis)
        {
            this.transform.position=Vector2.MoveTowards(this.transform.position,controller.controller_player.transform.position,Time.deltaTime*speed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        cal_dis();
    }
}
