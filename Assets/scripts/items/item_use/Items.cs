using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Items : MonoBehaviour
{
    public enum target_cast { self, enemy, cursor }
    public target_cast cast_in;

    public List<Upgrade_item> list_upgrade = new List<Upgrade_item>();  



    public string name_item;
    public string name_detail;
    public string writing_detail;
    public Sprite sprite;

    public float Curr_cd;
    public float Max_cd;

    public bool is_use;
    public bool is_cd;

    public bool is_pick_up;

    public int number;

    public float mana_to_use;

    public bool is_use_mana;

    [Header("stack_item")]
    public int max_stack;
    public int stack;
    [Header("rate_use_passvie")]
    public float rate_using;

    public float RateBonusDmg;

    public float ratedmgPhysic;

    public float rateAgilityDmg;

    public int indexsoundskill;

   // public float rateDmgasStre;

    public void rename()
    {
        this.gameObject.name = this.GetType().Name;
    }


    public virtual void detail_item()
    {
      name_detail = writing_detail+"\n";
        if(mana_to_use>0)
        name_detail += "Mana: " + mana_to_use+"\n";
        if (Max_cd > 0)
        name_detail += "(" + Max_cd + "s CD)\n";
      
    }


    public abstract void pick_up_item();



    public abstract void use_item();

    public void set_sprite()
    {
       // this.GetComponent<SpriteRenderer>().sprite= this.sprite;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }
}
