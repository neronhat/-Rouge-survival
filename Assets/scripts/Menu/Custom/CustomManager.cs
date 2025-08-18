using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class CustomManager : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject panelccustom;
    public string nameplayer;
    public TextMeshProUGUI textname;
    public TextMeshProUGUI textnoti;
    public TMP_InputField textbox;
    public Image avatarplayer;

    public Image avatarplayerMenu;

    public int indexavaplayer;
    public int numberava;
    public List<Sprite> listsprite = new List<Sprite>();
    public GameObject preitemcustom;
    public GameObject parentcustom;

    public static CustomManager instance;
    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        setimg();
        textname.text = DataManager.instance.getnameplayer();
        avatarplayerMenu.sprite = listsprite[DataManager.instance.Indexavacustom];
        panelccustom.SetActive(false);
    }


    public void setimg()
    {
        for(int i=0;i<numberava;i++)
        {
            GameObject a = Instantiate(preitemcustom);
            a.transform.SetParent(parentcustom.transform);
            a.transform.localScale = Vector3.one;
            a.GetComponent<ItemCustom>().setdata(listsprite[i], i);

            if(i!=0&&i%4==0)
            {
                parentcustom.GetComponent<RectTransform>().sizeDelta = 
                    new Vector2(0, parentcustom.GetComponent<RectTransform>().rect.height +300);
                Debug.Log("go");
            }

        }
    }    





    public void setupinfo()
    {

        // textbox.text = nameplayer;
        avatarplayer.sprite = avatarplayerMenu.sprite;
    }

    public void setname(string nameinput)
    {
        if (nameinput.Length <= 20)
        {
            if (nameinput.Length < 1)
            {
                textnoti.text = "name cannot be null";
                textnoti.color = Color.red;
            }
            else
            {

                nameplayer = nameinput;
                textname.text = nameplayer;
                textbox.text = nameplayer;
                DataManager.instance.setnameplayer(nameplayer);

                textnoti.text = "saved successfully";
                textnoti.color = Color.green;
            }
        }
        else
        {
            textnoti.text = "name must be less than 20 characters";
            textnoti.color = Color.red;
        }
    }

    public void Onlicksavename()
    {
        setname(textbox.text);
        avatarplayerMenu.sprite = avatarplayer.sprite;
        SettingMenu.instance.playButtonsound();
    }

    public void Onclickclosecustom()
    {
        panelccustom.SetActive(false);
        textnoti.text = "";
        SettingMenu.instance.playButtonclose();
    }

    public void Onclickopencustom()
    {
        panelccustom.SetActive(true);
        SettingMenu.instance.playButtonsound();
        textnoti.text = "";
        textbox.text = DataManager.instance.getnameplayer();
       // avatarplayer.sprite = avatarplayerMenu.sprite;
        setupinfo();
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
