using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    // Start is called before the first frame update

    public float max_hp;
    public float curr_hp;
    public float speed;
    public float exp;
    [Header("touching")]
    public float touch_dmg;
    public float first_touch;
    public float second_touch;
    public float rate_touch;
    public GameObject target;

    public GameObject sprite_enemy;

    public float bullet_dmg;

    public float rate_per_lv;

    public float Money;

    public abstract void atk();

    public abstract void die();

    public abstract void move();



    public void cal_power()
    {
        touch_dmg += (touch_dmg * rate_per_lv* controller.controller_player.GetComponent<Stat>().curr_lv);
        max_hp += (max_hp * rate_per_lv * controller.controller_player.GetComponent<Stat>().curr_lv);
        bullet_dmg += (bullet_dmg * rate_per_lv * controller.controller_player.GetComponent<Stat>().curr_lv);
       // speed += (controller.controller_player.GetComponent<Stat>().curr_lv)*4f;
    }



    public void manager_touch(GameObject target)
    {
      
            first_touch += Time.deltaTime;
            if (first_touch - second_touch >= rate_touch)
            {
            if (target != null)
            {
                target.GetComponent<controller>().take_dmg(touch_dmg, Dmg_type.type.physic_dmg);
                second_touch = first_touch;
            }
            }
        
    }


    public void is_atked(float damage)
    {
        curr_hp -= damage;
       // flash_effect();
       StartCoroutine(flash_effect());
        UI_manger.instance.add_dmg(damage);
    }

    public IEnumerator flash_effect()
    {
        this.sprite_enemy.GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(0.1f);
        this.sprite_enemy.GetComponent<SpriteRenderer>().color = Color.white;
     //   Debug.Log("red");
        //  this.GetComponent<SpriteRenderer>().color = Color.white;
    }

    //private void OnBecameInvisible()
    //{
    //    this.GetComponent<SpriteRenderer>().enabled = true;
    //    Debug.Log("bat");
    //}

    //private void OnBecameVisible()
    //{
    //    this.GetComponent<SpriteRenderer>().enabled = false;
    //    Debug.Log("tat");
    //}

    public void set_color()
    {
        this.sprite_enemy.GetComponent<SpriteRenderer>().color = Color.white;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
