using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public abstract class I_Skill_passive : Items
{

   

   




    public float max_time_using;
    public float time_using;

    public Vector2 trans_target;




    // Start is called before the first frame update


    private void Awake()
    {

        time_using = max_time_using;
        Curr_cd = Max_cd;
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
         set_use();
       
    }


    public override void use_item()
    {
      

        if (is_use == false && is_cd == false)
        {
           
             //   set_use();

            
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            pick_up_item();
        }
    }

   virtual public void set_use()
    {
      //  if (is_cd == false)
        {
            check_target();

            is_use = true;




        }
    }

    public void manager_use()
    {
        if (is_use)
        {

         //   time_using -= Time.deltaTime;
            active_item();

            // Debug.Log("skill");
            //controller.controller_player.GetComponent<Rigidbody2D>().velocity = ((controller.controller_player.arm.transform.right
            //    + controller.controller_player.arm.transform.up).normalized * force);



        }
        //if (time_using < 0)
        //{

        //    is_use = false;
        //    time_using = max_time_using;

        //    is_cd = true;

        //}



    }


    public abstract void active_item();


    public void manager_dash()
    {
        manager_use();

        
    }

 


    // Update is called once per frame
    void Update()
    {
        //   Debug.Log("ok");
        //  manager_dash();
        // manager_mana();

    }


}
