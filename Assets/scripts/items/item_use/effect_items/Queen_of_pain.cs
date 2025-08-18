using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Queen_of_pain : effect_dmg_arena
{
    public bool isfire;
    public float force;
    public float speed;
    // Start is called before the first frame update
    public Rigidbody2D rb;
    
    void Start()
    {
        rb = this.GetComponent<Rigidbody2D>();
       
        this.transform.rotation = Quaternion.Euler(0,0, controller.controller_player.arm.transform.localEulerAngles.z+45f);

       
        int sign = 1;
        if (controller.controller_player.sprite_obj.transform.localScale.y <= 0) sign = -1;
       else if (controller.controller_player.sprite_obj.transform.localScale.y > 0) sign = 1;
        this.transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y*sign, this.transform.localScale.z);
        isfire = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            

                collision.gameObject.GetComponent<Enemy>().is_atked(dmg + (dmg * controller.controller_player.GetComponent<Stat>().amp) / 100);
              


            
        }
    }
  
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            //  Debug.Log("xuyen");

            collision.gameObject.GetComponent<effect_manager>().force_back(force);
            //collision.gameObject.GetComponent<Rigidbody2D>().AddForce(-(collision.gameObject.transform.right + collision.gameObject.transform.up) * 4 * Time.deltaTime);

        }
    }


    public void set_bullet()
    {
        {
            if (isfire)
            {
              //  this.transform.rotation = Quaternion.Euler(this.transform.localRotation.x, this.transform.localRotation.y, controller.controller_player.arm.transform.localRotation.z);

                rb.linearVelocity = (controller.controller_player.arm.transform.up +
                   controller.controller_player.arm.transform.right).normalized * (speed);

                isfire = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
      
       
        set_bullet();
    }
}
