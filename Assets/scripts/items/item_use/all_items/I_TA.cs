using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_TA : I_Skill_passive
{

   

    public bool is_break;

    public int Bounspieces;

    public float reduceDmg;

   // public GameObject huska;









    public override void active_item()
    {
       
       
    }


    


    public override void set_use()
    {
        base.set_use();

        controller.controller_player.GetComponent<controller>().pool.bullet.GetComponent<bullet>().max_pieces += Bounspieces;
         foreach (var item in controller.controller_player.GetComponent<controller>().pool.list_bullet)
        {
            item.GetComponent<bullet>().max_pieces += Bounspieces;
        }

        Debug.Log(controller.controller_player.GetComponent<Stat>().dmg);
        controller.controller_player.GetComponent<Stat>().dmg_bonus -=reduceDmg;
        Debug.Log(controller.controller_player.GetComponent<Stat>().dmg);
    }



    public void count_regen()
    {
       
    }
    // Start is called before the first frame update
    void Start()
    {

    }





    // Update is called once per frame
    void Update()
    {
        count_regen();
        manager_dash();
      //  detail_item();
    }
}