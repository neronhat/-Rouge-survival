using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pooling : Gun
{
    //public int ammo;
    //public GameObject bullet;
  public  List<GameObject> list_bullet = new List<GameObject>();
    public GameObject pos_controller;

    public GameObject managerplayer;

    //public float first_fire;
    //public float rate_fire;


    private void Awake()
    {
       // pos_controller = FindObjectOfType<controller>().arm;
    }


    // Start is called before the first frame update
    void Start()
    {
      //  pos_controller = FindObjectOfType<controller>().arm;
        //  pos_controller = FindObjectOfType<controller>().transform.position;
        load_bullet();
    }

    
    public void set_dmg()
    {
        
    }



    public void load_bullet()
    {
        for(int i=1;i<=ammo;i++)
        {
            create_bullet();
        }
    }

    public virtual GameObject create_bullet()
    {
        GameObject a = Instantiate(bullet, pos_controller.transform.position, Quaternion.identity);

        dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        a.GetComponent<bullet>().owner = this.gameObject;
        a.GetComponent<bullet>().dmg = dmg;

        list_bullet.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);
        return a;
    }

    public virtual GameObject reload_bullet()
    {
        GameObject a = list_bullet.Find(x => x.activeInHierarchy == false);
        if (a == null) //ko có obj nao ẩn
        {
           a= create_bullet();
            //   a.SetActive(true);
       //     Debug.Log("null");
        }

        //     Debug.Log("!null");
        a.GetComponent<bullet>().owner = this.gameObject;
        a.GetComponent<bullet>().dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        a.SetActive(true);

        reset_pos(a);
        return a;
    }

    public void reset_pos(GameObject bl)
    {
        
        bl.transform.position = pos_controller.transform.position;
    }



    public virtual void fire()
    {
        for (int i = 0; i < 3; i++)
        {

            if ((Time.time - first_fire) > rate_fire)
            {
                reload_bullet();
                SettingMaingame.instance.Playfire(ManagerPlayer.instance.indexplayer);
                Debug.Log("ban");
                first_fire = Time.time;
            }
        }
    }

   


    // Update is called once per frame
    void Update()
    {dmg = FindObjectOfType<controller>().gameObject.GetComponent<Stat>().dmg;
        set_atk_speed();
       
        // pos_controller = FindObjectOfType<controller>().transform.position;
    }
}
