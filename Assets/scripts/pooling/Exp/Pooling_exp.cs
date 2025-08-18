using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pooling_exp : MonoBehaviour
{
    public int number;
    public GameObject prefabs_exp;
    public List<GameObject> list_exp=new List<GameObject>();

    public GameObject pool;
    public static Pooling_exp instance;

    public GameObject target;

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        pool = this.gameObject;
        load_exp();
        target = FindObjectOfType<controller>().gameObject;
    }

    public GameObject create_exp(GameObject father)
    {
        GameObject a = Instantiate(prefabs_exp, father.transform.position, Quaternion.identity);
        a.SetActive(false);
        a.transform.SetParent(pool.transform);
        list_exp.Add(a);
        return a;
    }

    public void load_exp()
    {
        for(int i=1;i<=number;i++)
        {
            create_exp(this.gameObject);

           
        }
    }


    public GameObject reload_exp(GameObject father)
    {
       
            GameObject a = list_exp.Find(x => x.activeInHierarchy == false);
        if (target.GetComponent<Stat>().curr_lv < target.GetComponent<Stat>().Max_lv)
        {
            if (a != null)
            {
                a.SetActive(true);
                a.transform.position = father.transform.position;
                a.GetComponent<Exp_orb>().exp_point = father.GetComponent<Enemy>().exp;
            }
            else if (a == null)
            {
                a = create_exp(father);
                a.SetActive(true);
                a.GetComponent<Exp_orb>().exp_point = father.GetComponent<Enemy>().exp;
            }
        }
            return a;
        

    }

   



    // Update is called once per frame
    void Update()
    {
        
    }
}
