using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ManagerPick : MonoBehaviour
{
    // Start is called before the first frame update

    public static ManagerPick instance;
    public Image imgchacplay;
    public TextMeshProUGUI namechacplay;
    public TextMeshProUGUI attribute;
    public Image imgWeapon;
    public TextMeshProUGUI detailWeapon;

    public Image imgMap;

    public List<PickButton> listpick = new List<PickButton>();

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        
    }

    public void setinfo(Sprite spriteplayer,string nameplayer,string attributetype)
    {
        imgchacplay.sprite = spriteplayer;
        namechacplay.text = nameplayer;
        attribute.text = attributetype;
        if (attribute.text == "str") attribute.color = Color.red;
        else if (attribute.text == "agi") attribute.color = Color.green;
        else if (attribute.text == "intel") attribute.color = Color.cyan;


    }

    public void setinfoWeapon(Sprite spriteWeapon,string piece,string line,string atkspeed)
    {
        imgWeapon.sprite = spriteWeapon;
        detailWeapon.text = "Piece: " + piece + "\n" +
        "Line: " + line + "\n" +
        "Atk speed: " + atkspeed;
    }

    public void setunclock()
    {
        for(int i=0;i<listpick.Count;i++)
        {

            listpick[i].setspritestatus();
        }
        Debug.Log("check");
    }


    public void setMap(Sprite spritemap)
    {
        imgMap.sprite = spritemap;
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
