using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerPlayer : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject []listplayer;
    public pooling[] listWeapon;

    public Sprite[] listspritebullet;

    public static ManagerPlayer instance;

    public int indexplayer;
  
    void Start()
    {
      //  setup();
    }
    private void Awake()
    {
        instance = this;
        setup();
      //  listplayer[0].SetActive(true);
    }
    public void setup()
    {
       for(int i=0;i<listplayer.Length;i++)
        {
            if(i==DataManager.instance.IndexPlayer)
            {
                listplayer[i].SetActive(true);

                //if(DataManager.instance.IndexWeapon==2)
                //listplayer[i].GetComponent<controller>().pool = listWeapon[DataManager.instance.IndexWeapon].GetComponent<shotgun_pooling>();
                listWeapon[DataManager.instance.IndexWeapon].gameObject.SetActive(true);
                 listplayer[i].GetComponent<controller>().pool = listWeapon[DataManager.instance.IndexWeapon];
                listWeapon[DataManager.instance.IndexWeapon].pos_controller = listplayer[i].GetComponent<controller>().arm;

                listWeapon[DataManager.instance.IndexWeapon].bullet.GetComponent<SpriteRenderer>().sprite = listspritebullet[DataManager.instance.IndexPlayer];
                indexplayer = DataManager.instance.IndexPlayer;


            }
            else listplayer[i].SetActive(false);
        }

     
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
