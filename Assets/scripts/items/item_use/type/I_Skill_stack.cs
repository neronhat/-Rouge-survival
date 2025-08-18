using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public abstract class I_Skill_stack : Items
{





    public float max_time_using;
    public float time_using;

    public Vector2 trans_target;




    // Start is called before the first frame update


    private void Awake()
    {

        time_using = max_time_using;
        Curr_cd = Max_cd;
        stack = max_stack;
    }

    public void check_target()
    {

        if (cast_in == target_cast.cursor)
        {
            trans_target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        else if (cast_in == target_cast.enemy)
        {
            if (controller.controller_player.nearly_enemy != null)
                trans_target = controller.controller_player.nearly_enemy.transform.position;
            else
                trans_target = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        else if (cast_in == target_cast.self)
        {
            trans_target = controller.controller_player.transform.position;
        }

    }

    void Start()
    {
        is_use = false;
        is_cd = false;

    }



    public override void pick_up_item()
    {
        is_pick_up = true;
        this.gameObject.GetComponent<Collider2D>().enabled = false;
        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        if (Inventory.instance.quantity >= Inventory.instance.max_quantity)
            return;
        else

        {
            controller.controller_player.add_items(this.gameObject);

            

            Inventory.instance.quantity += 1;
            Slot_boxes a = Inventory.instance.list_slot.Find(x => x.is_filled == false);

            a.item = this.gameObject;



            a.GetComponent<Slot_boxes>().image_skill_slot.gameObject.GetComponent<Image>().sprite = this.gameObject.GetComponent<Items>().sprite;
            a.is_filled = true;

            PauseManager.instance.ListSkill[Inventory.instance.quantity - 1].GetComponent<PauseItem>().ImgItem.GetComponent<Image>().sprite
              = a.GetComponent<Slot_boxes>().image_skill_slot.gameObject.GetComponent<Image>().sprite;
            PauseManager.instance.ListSkill[Inventory.instance.quantity - 1].GetComponent<PauseItem>().detail
                          = this.GetComponent<Items>().writing_detail;
            PauseManager.instance.ListSkill[Inventory.instance.quantity - 1].GetComponent<PauseItem>().skill_name
                = this.GetComponent<Items>().name_item;
        }

    }


    public override void use_item()
    {
        Debug.Log("dung item" + gameObject.name);

        if (  stack > 0)
        {
            if ((FindObjectOfType<Stat>().curr_mana >= mana_to_use))
            {
                playsoundone();
                FindObjectOfType<Stat>().use_mana(mana_to_use);
                stack--;
                set_use();

            }
        }
    }

    public virtual void playsoundone()
    {

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            pick_up_item();
        }
    }

    public void set_use()
    {
      //  if (is_cd == false)
      //  {
            check_target();
            is_use = true;




     //   }
    }

    public void manager_use()
    {
        if (is_use)
        {

       
            active_item();
            is_use = false;



        }
        

        if(stack<max_stack)
        {
            is_cd = true;
        }




    }


    public abstract void active_item();


    public void manager_dash()
    {
        manager_use();

        if (is_cd)
        {

            Curr_cd -= Time.deltaTime;
        }
        if (Curr_cd <= 0)
        {
            is_cd = false;
            
            Curr_cd = Max_cd;
            stack++;
        }
    }

    public void manager_mana()
    {
        if (is_use_mana)
        {
            FindObjectOfType<Stat>().use_mana(mana_to_use);
            is_use_mana = false;

        }
    }


    // Update is called once per frame
    void Update()
    {
        //   Debug.Log("ok");
        //  manager_dash();
        // manager_mana();

    }


}

