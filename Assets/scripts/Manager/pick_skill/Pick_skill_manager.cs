using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Pick_skill_manager : MonoBehaviour
{
    public List<Items> list_items = new List<Items>();
    public int numslot1;
    public int numslot2;
    public int numslot3;

    public Slot_pick []slot;
    public static Pick_skill_manager instance;

    public Items money;

  
    // Start is called before the first frame update

    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        this.gameObject.SetActive(false);
    }

    public void random_iteam()
    {

        remove_item();
        fill_money();

        for (int j = 0; j <= 2;j++)
        {
            int i = Random.Range(0, list_items.Count);

            slot[j].contain = list_items.ElementAt(i).gameObject;
            slot[j].contain.GetComponent<Items>().detail_item();
           if ( slot[j].contain.GetComponent<Upgrade_item>()!=null)
            {
                slot[j].contain.GetComponent<Upgrade_item>().detail_name();
            }
            Debug.Log("random");

            list_items.RemoveAt(i);
        }


       // remove_item();


    }


    public void remove_item()
    {
        int num_filled = 0;
        for (int i = 0; i < Inventory.instance.list_slot.Count; i++)
        {
            if (Inventory.instance.list_slot[i].is_filled == true)
            {
                num_filled++;
            }
        }

        if (num_filled >= 6)
        {
            Debug.Log("day");

            foreach (var item in list_items.ToArray())
            {
                
                if (item.GetComponent<Upgrade_item>() || item.GetComponent<Money>())
                {

                }
                else
                {
                    list_items.Remove( item);
                }
               
            }
        }
    }


    public void repick_skill()
    {
        list_items.Add(slot[0].contain.GetComponent<Items>());
        list_items.Add(slot[1].contain.GetComponent<Items>());
        list_items.Add(slot[2].contain.GetComponent<Items>());
        random_iteam();
    }




    public bool remove_condition(Items item)
    {
       // if (item.GetComponent<Upgrade_item>() || item.GetComponent<Money>())
            return (!item.GetComponent<Upgrade_item>() || !item.GetComponent<Money>());
    }



    public void pick_slot1()
    {
        SettingMaingame.instance.Playbutton();
        fill_money();
        slot[0].contain.GetComponent<Items>().pick_up_item();
        list_items.AddRange(slot[0].contain.GetComponent<Items>().list_upgrade);
        slot[0].contain.GetComponent<Items>().list_upgrade.Clear();
        list_items.Add(slot[1].contain.GetComponent<Items>());
        list_items.Add(slot[2].contain.GetComponent<Items>());
       
        set_pause();
    }

    public void pick_slot2()
    {
        SettingMaingame.instance.Playbutton();
        fill_money();
        slot[1].contain.GetComponent<Items>().pick_up_item();
        list_items.AddRange(slot[1].contain.GetComponent<Items>().list_upgrade);
        slot[1].contain.GetComponent<Items>().list_upgrade.Clear();
        list_items.Add(slot[0].contain.GetComponent<Items>());
        list_items.Add(slot[2].contain.GetComponent<Items>());
       
        set_pause();
    }

    public void pick_slot3()
    {
        SettingMaingame.instance.Playbutton();
        fill_money();
        slot[2].contain.GetComponent<Items>().pick_up_item();
        list_items.AddRange(slot[2].contain.GetComponent<Items>().list_upgrade);
        slot[2].contain.GetComponent<Items>().list_upgrade.Clear();
        list_items.Add(slot[1].contain.GetComponent<Items>());
        list_items.Add(slot[0].contain.GetComponent<Items>());
        
        set_pause();
    }


    public void fill_money()
    {
       // 
        if (list_items.Count <= 3)
        {
            for (int i = 0; i <= 2; i++)
            {
                list_items.Add(money);
            }
        }
    }

    public void set_pause()
    {
        UI_manger.instance.manager_pause();
    }


    // Update is called once per frame
    void Update()
    {
       // remove_item();
    }
}
