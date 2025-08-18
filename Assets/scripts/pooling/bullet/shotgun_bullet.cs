using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shotgun_bullet : bullet
{
    public Rigidbody2D rb;
    public float speed;
    public bool isfire;
    

    public GameObject[] mini_bullets;

    public float rate_x;
    public float rate_y;

    public float min_rate;
    public float max_rate;
  


    public override void set_speed_bullet()
    {



        if (isfire)
        {
            //rb.velocity = (controller.controller_player.arm.transform.up +
            //   controller.controller_player.arm.transform.right).normalized * (speed);

            set_dir(rate_x, rate_y);


            this.transform.rotation = Quaternion.Euler(0, 0, controller.controller_player.arm.transform.localEulerAngles.z + 45f);

            int sign = 1;
            if (controller.controller_player.sprite_obj.transform.localScale.y <= 0) sign = -1;
            else if (controller.controller_player.sprite_obj.transform.localScale.y > 0) sign = 1;
            this.transform.localScale = new Vector3(this.transform.localScale.x, this.transform.localScale.y * -sign, this.transform.localScale.z);




            isfire = false;
        }


    }


    public void set_dir(float x,float y)
    {
        rate_x = x;
        rate_y = y;



        //  this.transform.localRotation = controller.controller_player.arm.transform.localRotation;









        rate_x = Random.Range(min_rate, max_rate);
        rate_y = Random.Range(min_rate, max_rate);
        if (rb != null)
        {
            // Transform transform_right = (controller.controller_player.arm.transform);


            //rb.velocity = ((controller.controller_player.arm.transform.up * rate_y) +
            //   (controller.controller_player.arm.transform.right * 1)) * (speed);

            //rb.velocity = (new Vector3(controller.controller_player.arm.transform.localRotation.x +
            //  controller.controller_player.arm.transform.localRotation.y,0)).normalized * (speed);


            //rb.velocity = ((controller.controller_player.arm.transform.localRotation.x*100) +
            //  (controller.controller_player.arm.transform.localRotation.y*100 ))* (speed);



            // rb.velocity = (new Vector3(0.2f,0.6f, 0)).normalized * (speed);


            rb.linearVelocity = ((controller.controller_player.arm.transform.up +
               controller.controller_player.arm.transform.right) + new Vector3(rate_x, rate_y, 0)).normalized * (speed);

         //   Debug.Log(rb.velocity+"  / "+rate_x+" - "+rate_y);
        }

      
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
        if (collision.gameObject.tag == "enemy")
        {
          //  Debug.Log("xuyen");
            curr_pieces -= 1;
           
            collision.gameObject.GetComponent<Rigidbody2D>().AddForce(-(collision.gameObject.transform.right + collision.gameObject.transform.up) * force * Time.deltaTime);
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
