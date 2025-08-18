using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Money : Items
{
    public int gold;
    public override void pick_up_item()
    {
        Debug.Log("gold" + gold);
       
        // throw new System.NotImplementedException();
    }

    public override void use_item()
    {
        //throw new System.NotImplementedException();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
      //  detail_item();
    }
}
