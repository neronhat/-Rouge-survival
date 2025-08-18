using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I_blink : I_Skill_active
{

    public float dis;

    public override void active_item()
    {


       
       // controller.controller_player.transform.position += (controller.controller_player.arm.transform.right + controller.controller_player.arm.transform.up)*dis;

        if (!controller.controller_player.GetComponent<PlayerEffect>().is_stun)
        {
            if (Application.isMobilePlatform)
            {
                controller.controller_player.transform.position += (new Vector3(controller.controller_player.TargetUI.joystick.Horizontal, controller.controller_player.TargetUI.joystick.Vertical
           )) * dis;
                Debug.Log(controller.controller_player.TargetUI.joystick.Vertical + " : " + controller.controller_player.TargetUI.joystick.Horizontal);
            }
            else
            {
                controller.controller_player.transform.position += (controller.controller_player.arm.transform.right + controller.controller_player.arm.transform.up) * dis;

            }

        }


    }

    public override void playsoundone()
    {
        SettingMaingame.instance.Playskill(indexsoundskill);
    }

    private void Start()
    {
      
        set_sprite();
    }
    public void draw()
    {
        Vector2 mouse_vec = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 dir = mouse_vec;

    }
    // Update is called once per frame
    void Update()
    {
        draw();
  
        manager_dash();

    }


}

