using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class I_force_staff : I_Skill_active
{


    public float force;

   
    public override void active_item()
    {
        if (!controller.controller_player.GetComponent<PlayerEffect>().is_stun)
        {
            if (Application.isMobilePlatform)
            {
                controller.controller_player.GetComponent<Rigidbody2D>().AddRelativeForce((
                                new Vector2(controller.controller_player.TargetUI.joystick.Horizontal, controller.controller_player.TargetUI.joystick.Vertical)) * force * 0.06f);
            }
            else
            {
                controller.controller_player.GetComponent<Rigidbody2D>().AddRelativeForce((new Vector2(controller.controller_player.x_move,controller.controller_player.y_move)) * force * 0.02f);
            }
           
        }
    }
    public override void playsoundone()
    {
        SettingMaingame.instance.Playskill(indexsoundskill);
    }

    private void Start()
    {
      //  cast_in = target_cast.self;
        set_sprite();
    }

    // Update is called once per frame
    void Update()
    {
      //  detail_item();
        rename();
        manager_dash();
       
    }

   
}
