using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pistol_bullet : bullet
{
    public Rigidbody2D rb;
    public float speed;
    public bool isfire;
   

    

    public override void set_speed_bullet()
    {

      //  if (curr_pieces == max_pieces)
        {
            if (isfire)
            {


                rb.linearVelocity = (controller.controller_player.arm.transform.up +
                   controller.controller_player.arm.transform.right).normalized * (speed);

                this.transform.rotation = Quaternion.Euler(0, 0, controller.controller_player.arm.transform.localEulerAngles.z + 45f);
                int sign = 1;
                if (controller.controller_player.sprite_obj.transform.localScale.y <= 0) //sign = -1;
               // else if (controller.controller_player.sprite_obj.transform.localScale.y > 0) sign = 1;
                this.transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y * 1, this.transform.localScale.z);
                 else if (controller.controller_player.sprite_obj.transform.localScale.y > 0) //sign = 1;
                this.transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y * -1, this.transform.localScale.z);


                isfire = false;
            }
        }
        //else
        //{
           
        //    if (isfire)
        //    {


        //        rb.velocity = -(controller.controller_player.arm.transform.up +
        //           controller.controller_player.arm.transform.right).normalized * (speed);

        //        isfire = false;
        //    }
        //}

        

    }

    // Start is called before the first frame update
    void Start()
    {
        life_time = max_life_time;
        curr_pieces = max_pieces;
        rb = this.gameObject.GetComponent<Rigidbody2D>();
      
        isfire = true;
      //  set_speed_bullet();
    }

    public void set_time_life()
    {

        
        if (is_hide_bullet)
        {
            life_time = max_life_time;
            this.gameObject.SetActive(false);
            this.GetComponent<TrailRenderer>().Clear();
            curr_pieces = max_pieces;
            is_hide_bullet = false;
            isfire = true;
        }
        else
        {
            set_speed_bullet();
        }
     

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="enemy")
        {
           // collision.GetComponent<effect_manager>().Slow(0.3f, 1f);
          //  Debug.Log("xuyen");
            curr_pieces -= 1;
            isfire = true;
            
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(-(collision.gameObject.transform.right + collision.gameObject.transform.up) * force*Time.deltaTime);
            if (curr_pieces <= 0)
            {
                is_hide_bullet = true;
            }
        }
    }


    // Update is called once per frame
    void Update()
    {
       
            count_lifetime();

            set_time_life();
        }
       
    
}
