using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FriendManager : MonoBehaviour
{
    // Start is called before the first frame update

    public int number;
    public GameObject Content;
    public GameObject prefabsItemFriends;
    public float RateSpaceY;
    public float spaceY;

    public List<Sprite> listsprite = new List<Sprite>();
    public List<string> listName=new List<string>();
    public List<string> listStatus = new List<string>();

    public List<string> listName2 = new List<string>();

    [Header("Status")]
    public int numbPlay;
    public int maxnumbplay;
    public int numbOn;
    public int maxnumbOn;

   static public FriendManager instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
      

        numbPlay = Random.Range(1, maxnumbplay);

        numbOn = Random.Range(numbPlay+1, maxnumbOn);

        SetFriend();

        //Content.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 2000);
    }

    public void SetFriend()
    {
        for(int i=1;i<=number;i++)
        {
           
            spaceY = RateSpaceY;
            Content.GetComponent<RectTransform>().sizeDelta = new Vector2 (0, Content.GetComponent<RectTransform>().rect.height + spaceY);
            // Content.GetComponent<RectTransform>().rect.Set(0,0,0, Content.GetComponent<RectTransform>().rect.height+spaceY);
            GameObject a = Instantiate(prefabsItemFriends);
         //   int ranname = Random.Range(0,listName.Count);
            int ransprite = Random.Range(0,listsprite.Count);

            int numbstatus=0;

           // numbPlay = Random.Range(1, 5);

          //  numbOn = Random.Range(numbPlay, 13);


            if (i<=numbPlay)
            {
                numbstatus = 0;
            }
            else if (i>numbPlay&&i<numbOn)
            {
                numbstatus = 1;
            }
            else if(i>=numbOn)
            {
                numbstatus = 2;
            }

            a.GetComponent<ItemFriend>().setData(listName[ransprite], listStatus[numbstatus], listsprite[ransprite]);
            listName2.Add(listName[ransprite]);
            listName.RemoveAt(ransprite);
            listsprite.RemoveAt(ransprite);
            a.transform.position = Vector2.zero;
            a.transform.SetParent(Content.transform);
            a.transform.localScale = new Vector3(1, 1, 1);
        }

    }
        

    // Update is called once per frame
    void Update()
    {
        
    }
}
