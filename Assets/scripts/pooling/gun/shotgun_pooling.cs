using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shotgun_pooling : pooling
{
    public int line;
    public float deg;

    public float rate_x;
    public float rate_y;
    public float rate;
    

    // Start is called before the first frame update
    void Start()
    {
        load_bullet_shotgun();

       // pos_controller = FindObjectOfType<controller>().arm;

       // pos_controller = managerplayer.GetComponent<ManagerPlayer>().listplayer[DataManager.instance.IndexPlayer].GetComponent<controller>().arm;
    }
    public override GameObject create_bullet()
    {
        for (int i = 0; i < line; i++) { }

        GameObject a = Instantiate(bullet, pos_controller.transform.position, Quaternion.identity);

        a.GetComponent<bullet>().owner = this.gameObject;
        a.GetComponent<bullet>().dmg = dmg;

        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);

        return a;

    }

    
    public GameObject create_bullet_shotgun_2(float deg,float x, float y)
    {
        for (int i = 0; i < line; i++) { }

        GameObject a = Instantiate(bullet, pos_controller.transform.position, Quaternion.Euler(new Vector3(0, 0,deg)));

        dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
     
        a.GetComponent<bullet>().dmg = dmg;


        a.GetComponent<shotgun_bullet>().set_dir(x,y);
        a.GetComponent<bullet>().owner = this.gameObject;
        a.GetComponent<bullet>().dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);

        return a;
    }

    public GameObject create_bullet_shotgun_1(float deg, float x, float y)
    {
        for (int i = 0; i < line; i++) { }

        GameObject a = Instantiate(bullet, pos_controller.transform.position, Quaternion.Euler(new Vector3(0, 0, deg)));

        a.GetComponent<shotgun_bullet>().set_dir(x,y);
        a.GetComponent<bullet>().owner = this.gameObject;
        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);

        return a;
    }


    public GameObject create_bullet_shotgun_3(float deg, float x, float y)
    {
        for (int i = 0; i < line; i++) { }

        GameObject a = Instantiate(bullet, pos_controller.transform.position, Quaternion.Euler(new Vector3(0, 0, deg)));

        a.GetComponent<shotgun_bullet>().set_dir(x,y);
        a.GetComponent<bullet>().owner = this.gameObject;
        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);

        return a;
    }





    public  GameObject reload_bullet_shotgun(float deg,float rate)
    {
        GameObject a = list_bullet.Find(x => x.activeInHierarchy == false);

        if (a == null) //ko có obj nao ẩn
        {
            a = create_bullet_shotgun_2(deg,rate_x+(rate),rate_y+(rate));
            a.GetComponent<bullet>().owner = this.gameObject;
            a.GetComponent<bullet>().dmg =  FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
            // a.GetComponent<shotgun_bullet>().set_dir(rate_x + (rate), rate_y + (rate));
            //   a.SetActive(true);
            //     Debug.Log("null");
        }

        dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;

       

        //     Debug.Log("!null");
        a.GetComponent<bullet>().owner = this.gameObject;
        a.GetComponent<bullet>().dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        a.SetActive(true);
      //  a.GetComponent<shotgun_bullet>().set_dir(rate_x + (rate), rate_y + (rate));
        reset_pos(a);
        return a;
    }
    public void load_bullet_shotgun()
    {
        for (int i = 1; i < ammo; i++)
        {
          //  create_bullet_shotgun_2(0,rate_x,rate_y);
          //  create_bullet_shotgun_1(deg,0,0);
          //  create_bullet_shotgun_3(-deg,rate_y,rate_x);


        }
    }


    public override void fire()
    {
        if ((Time.time - first_fire) > rate_fire)
        {


            for(int i=1;i<=line;i+=1)
            {
                
               reload_bullet_shotgun(i, ((i + rate) / 10f));
              //  reload_bullet_shotgun(-i, -((i + rate) / 10f));

                // reload_bullet_shotgun(0, 0 / 10f);
                // reload_bullet_shotgun(-i, -((i + rate) / 10f));


            }
            SettingMaingame.instance.Playfire(ManagerPlayer.instance.indexplayer);
            //   reload_bullet_shotgun(0);
            //   reload_bullet_shotgun(-deg);
            //   reload_bullet_shotgun(deg);

            first_fire = Time.time;
        }

       
        
    }

    // Update is called once per frame
    void Update()
    {
        dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        set_atk_speed();
       
    }
}
