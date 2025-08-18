using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exp_rune : Runes
{
    public bool is_pick;
    public bool is_run;
   public List<GameObject> all_orb = new List<GameObject>();
    public override void pick_up_item()
    {
        is_pick = true;
        //// List<Exp_orb> all_orb = new List<Exp_orb>();
        ////  Exp_orb a = all_orb.Find(x => x.GetComponent<GameObject>().activeInHierarchy==true);
        //GameObject a = Pooling_exp.instance.list_exp.Find(x => x.GetComponent<GameObject>().activeInHierarchy == true);
        //all_orb.Add(a);

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void set_run()
    {
        if (is_pick)
        {
            //GameObject a = Pooling_exp.instance.list_exp.Find(x => x.GetComponent<GameObject>().activeInHierarchy == true);
           
            //a.transform.TransformPoint(controller.controller_player.transform.position);
        //    Destroy(this, 5f);
        }
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            pick_up_item();
        }
    }

    // Update is called once per frame
    void Update()
    {
       
        
        set_run();
    }
}
