using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public class controller : MonoBehaviour
{
    // Start is called before the first frame update

    public float x_move;
    public float y_move;
    public float speed;
    public Rigidbody2D rb;

    public float x_mouse;
    public float y_mouse;
    public float sensi;
    public GameObject arm;

    public GameObject cursor_arm;

    public Vector3 mouse_vec;


    public pooling pool;

    public GameObject sprite_obj;

    public static controller controller_player;

    [Header("fire_triple")]
    public float first_fire;
    public float rate_fire;
    public float curr_fire;

    [Header("Items")]
    public List<GameObject> items_in_game = new List<GameObject>();

    [Header("auto_fire")]
    
    public List<Enemy> a = new List<Enemy>();
    public float ranger_auto_fire;
    public GameObject nearly_enemy;

    public bool is_dmg;


    public float Money;

    public SpriteRenderer spriteHero;

    public UI_manger TargetUI;

    GameObject locktarget;

    private void Awake()
    {
       // pool = FindObjectOfType<pooling>();
    }

    void Start()
    {
        cursor_arm.transform.localPosition = new Vector3(0, 0, 0);
        cursor_arm.transform.SetParent(arm.transform);
        cursor_arm.transform.localPosition = new Vector3(0.75f, 0.75f, 0);
        cursor_arm.transform.Rotate(0, 0, -90);
        
        // pool = FindObjectOfType<pooling>();
        //  speed = GetComponent<Stat>().speed/300;
        controller_player = this;
        rb = this.GetComponent<Rigidbody2D>();
        //  items_in_game.Add(arm);
        TargetUI = FindObjectOfType<UI_manger>();
      
    }


    public void check_input()
    {
        if (TargetUI.is_Mobile)
        {

            moving2(TargetUI.joystick.Horizontal, TargetUI.joystick.Vertical,0.015f);
        }
        else
        {
            
            moving(0.015f);
        }
    }

    public void moving(float ratio)
    {
      //  Debug.Log(new Vector2(x_move, y_move).magnitude);
        x_move = Input.GetAxis("Horizontal");
        y_move = Input.GetAxis("Vertical");
        Vector2 vec_move = new Vector2(x_move, y_move).normalized;
        rb.linearVelocity = vec_move*(GetComponent<Stat>().speed/2)* ratio;

        //  rb.AddForce(new Vector3(x_move, y_move) * speed)

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
          //  Debug.Log("fire");
        }

    }


    public void moving2(float x,float y,float ratio)
    {
        //  Debug.Log(new Vector2(x_move, y_move).magnitude);
        x_move = x;
        y_move = y;
        Vector2 vec_move = new Vector2(x_move, y_move).normalized;
        rb.linearVelocity = vec_move * (GetComponent<Stat>().speed / 2) * ratio;

        //  rb.AddForce(new Vector3(x_move, y_move) * speed)

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            //  Debug.Log("fire");
        }

    }




    public void get_mouse()
    {
     //  mouse_vec =  Camera.main.ScreenToWorldPoint(Input.mousePosition);



        x_mouse += Input.GetAxis("Mouse X");
        y_mouse += Input.GetAxis("Mouse Y");

        Vector3 dir =  mouse_vec- this.gameObject.transform.position ;
       // dir.Normalize();


        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        arm.transform.localRotation = Quaternion.Euler(0, 0, angle-45);


        float angle2 = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;


        Debug.DrawRay(this.transform.position, arm.transform.right+arm.transform.up, Color.red );

        if((angle2) >0 )
        {
            sprite_obj.transform.localScale = new Vector3(-1,1,1);
        }
        else if ((angle2 ) <=0 )
        {
            sprite_obj.transform.localScale = new Vector3(1, 1, 1);
        }

       // Debug.Log("deg" + Input.GetAxisRaw("Mouse X") * Input.GetAxisRaw("Mouse Y"));
       
      //  Cursor.lockState = CursorLockMode.Locked;



    }

    public void fire()
    {
       
       
            GameObject a= pool.reload_bullet();
        


        //a.transform.Translate(arm.transform.forward + arm.transform.right);
      //  a.GetComponent<Rigidbody2D>().velocity = arm.transform.up + arm.transform.right;
    }

    public void add_items(GameObject a)
    {
        items_in_game.Add(a);
     //   Debug.Log("add: " + a.gameObject.name);
    }



    public void fire_triple()
    {
        
        GameObject[] b = new GameObject[3];
        //for (int i = 0; i < 3; i++)
        //{
          
        //    if ((Time.time - first_fire) > rate_fire)
        //    {
        //        b[i] = pool.reload_bullet();
        //        first_fire = Time.time;
        
        //    }
           
        
        //}

        for (int i = 0; i < 3; i++)
        {
            
            if ((Time.time - first_fire) > rate_fire)
            {   
                fire();
                Debug.Log("fire");

                first_fire = Time.time;
            }
        }


               
            }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag== "bullet_enemy")
        {
          //  take_dmg(collision.GetComponent<Bullet_enemy>().dmg);
          
            
        }
    }


    public void take_dmg(float dmg,Dmg_type.type dmg_type)
    {
       
        switch (dmg_type)
        {
            case Dmg_type.type.magic_dmg: { GetComponent<Stat>().curr_hp -= (dmg * (100 - GetComponent<Stat>().res_magic) / 100) ; break; }

            case Dmg_type.type.physic_dmg: { GetComponent<Stat>().curr_hp -= (dmg * (100 - GetComponent<Stat>().armor) / 100); is_dmg = true ; break; }
            case Dmg_type.type.pure_dmg: { GetComponent<Stat>().curr_hp -= (dmg); break; }
        }
       
        //  GetComponent<Stat>().curr_hp -= dmg;
    }


    public void auto_fire()
    {
         nearly_enemy = Spawn_manager.instance.list_of_enemy
       .Where(x => x.gameObject != null && Vector2.Distance(x.gameObject.transform.position, this.gameObject.transform.position) < 50f)
       .OrderBy(x => Vector2.Distance(x.gameObject.transform.position, this.gameObject.transform.position))
       .FirstOrDefault();
        locktarget = nearly_enemy;
       
        // nearly_enemy = Spawn_manager.instance.list_of_enemy.Find(x => x.gameObject && Vector2.Distance(x.locktarget = nearly_enemy;
        if (locktarget != null && Vector2.Distance(this.gameObject.transform.position, locktarget.transform.position) < 10f)
        {
            //locktarget = nearly_enemy;
           mouse_vec = locktarget.transform.position;
            pool.fire();
        }

      

    }


    public float getMoney()
    {
        return Money;
    }

    public void setMoney(float amount)
    {
        Money += amount;
    }


    // Update is called once per frame
    void Update()
    {
        Debug.Log(controller.controller_player.TargetUI.joystick.Vertical + " : " + controller.controller_player.TargetUI.joystick.Horizontal);
        if (!UI_manger.instance.IsEndgame)
        {

            if (!this.GetComponent<PlayerEffect>().is_cd_stun)
            {
                check_input();
               // moving2(TargetUI.joystick.Horizontal, TargetUI.joystick.Vertical);
                //moving();
                get_mouse();


                if (Input.GetMouseButton(0))
                {

                  //  pool.fire();

                }

                 auto_fire();

            }
        }
        else if (UI_manger.instance.IsEndgame)
        {
            rb.linearVelocity = Vector2.zero;
        }
       
    }

    
}
