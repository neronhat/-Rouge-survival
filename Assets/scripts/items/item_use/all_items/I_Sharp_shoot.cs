using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_Sharp_shoot : I_Skill_stack
{
    public GameObject sharp_shoot;
    public float time_des;
    public override void active_item()
    {
        GameObject a = Instantiate(sharp_shoot, trans_target, Quaternion.identity);
        a.SetActive(true);
        Destroy(a, time_des);
    }

    public override void playsoundone()
    {
        SettingMaingame.instance.Playskill(indexsoundskill);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
      //  detail_item();
       // rename();
        manager_dash();
    }
}
