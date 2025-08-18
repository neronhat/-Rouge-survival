using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public abstract class I_Skill_turn_on : Items
{


    public bool is_turn_on;

    public float max_time_using;
    public float time_using;


    public bool is_on_use_skill;




    // Start is called before the first frame update


    private void Awake()
    {
        time_using = max_time_using;
        Curr_cd = Max_cd;
    }


    void Start()
    {
        cast_in = target_cast.self;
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

            //is_pick_up = true;
            //this.gameObject.GetComponent<Collider2D>().enabled = false;
            //this.gameObject.GetComponent<SpriteRenderer>().enabled = false;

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
      //  playsoundonetime();
        //  if (is_use == false && is_cd == false)
        //   {

        if ((FindObjectOfType<Stat>().curr_mana >= mana_to_use))
        {

            //  FindObjectOfType<Stat>().use_mana(mana_to_use);
            //  is_use_mana = true;
            //   FindObjectOfType<Stat>().use_mana(mana_to_use);

            set_use();

           }
      //  }
    }

    public virtual void playsoundonetime()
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

        if (is_turn_on == false)
        {
            is_turn_on = true;
           
        }

         else if(is_turn_on==true)
        {
            is_turn_on = false;
         
        }
           
       
        

            
    }

    public void manager_use()
    {
        if (is_use)
        {
          //  Debug.Log("dung item" + gameObject.name);
            time_using -= Time.deltaTime;

            
            // Debug.Log("skill");
            //controller.controller_player.GetComponent<Rigidbody2D>().velocity = ((controller.controller_player.arm.transform.right
            //    + controller.controller_player.arm.transform.up).normalized * force);



        }
        else if (!is_use)
        {
            time_using = max_time_using;
        }
        if (time_using < 0)
        {

            
            FindObjectOfType<Stat>().use_mana(mana_to_use);
            Debug.Log("kich hoat dmg" + gameObject.name);
            active_item();
            time_using = max_time_using;
        

        }
        if (is_turn_on)
        {
            show_item();
            is_use = true;
        }

        else if (!is_turn_on)
        {
            unactive_item();
            is_use = false;
        }
        if ((FindObjectOfType<Stat>().curr_mana < mana_to_use))
        {
            is_turn_on = false;
        }



    }


    public abstract void active_item();

    public abstract void unactive_item();

    public abstract void show_item();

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
        manager_dash();
        // manager_mana();

    }


}
