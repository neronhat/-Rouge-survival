using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pooling_enemy : MonoBehaviour
{

    public int number_type;

    public int number_enemy;
    public GameObject []pre_enemy;


    public List<GameObject> list_enemy =new List<GameObject>();

    public Vector3 vec_spawn;


    [Header("spawn_location")]
    public GameObject player;




    public float distance_to_player;

    public float min_x;
    public float max_x;
    public float min_y;
    public float max_y;

    public float X_spawn;
    public float Y_spawn;

    



    private void Awake()
    {
        this.number_enemy = FindObjectOfType<Spawn_manager>().max_quantity;

      //  player = FindObjectOfType<controller>().gameObject;
    }
    // Start is called before the first frame update
    void Start()
    {
       
        load_enemy();
        player = FindObjectOfType<controller>().gameObject;
    }


    public void load_enemy()
    {
        for(int i=0;i<number_enemy; i++)
        {
            create_enemy();
        }
    }

    public void set_vec_spawn()
    {
          int random_x=Random.Range(0,10);
        int random_y = Random.Range(0, 10);
        X_spawn = player.transform.position.x  + Random.Range(min_x, max_x) ;
        Y_spawn = player.transform.position.y + Random.Range(min_y, max_y) ;
       // if (X_spawn > 0) X_spawn += distance_to_player;
       //else if (X_spawn < 0) X_spawn -= distance_to_player;
       // if (Y_spawn > 0) Y_spawn += distance_to_player;
       // else if (Y_spawn < 0) Y_spawn -= distance_to_player;
       if(random_x>=5) X_spawn += distance_to_player;
       else if (random_x < 5) X_spawn -= distance_to_player;
        if (random_y >= 5) Y_spawn += distance_to_player;
        else if (random_y < 5) Y_spawn -= distance_to_player;

        vec_spawn = new Vector3(X_spawn, Y_spawn, 0);
    }




    public GameObject create_enemy()
    {
        set_vec_spawn();

        int random = Random.Range(0, pre_enemy.Length);
        GameObject a = Instantiate(pre_enemy[random], vec_spawn, Quaternion.identity);
        list_enemy.Add(a);
        a.SetActive(false);
        a.transform.SetParent(this.transform);
        return a;

    }

    public GameObject reload()
    {
        GameObject a = list_enemy.Find(x => x.activeInHierarchy==false);
        if (a == null)
        {
            a = create_enemy();
            a.SetActive(true);
        }
        else
        {
            reset_pool(a);
            a.SetActive(true);
        }

        return a;
    }

    public void reset_pool(GameObject a)
    {
       
        set_vec_spawn();
        a.GetComponent<Enemy>().set_color();
        a.GetComponent<Enemy>().curr_hp = a.GetComponent<Enemy>().max_hp;
        a.transform.position = vec_spawn;
        a.GetComponent<effect_manager>().Reset_effect();

     //   a.transform.position = vec_enemy;

    }


    // Update is called once per frame
    void Update()
    {
        this.number_enemy = FindObjectOfType<Spawn_manager>().max_quantity;
    }
}
