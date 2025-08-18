using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemFriend : MonoBehaviour
{
    // Start is called before the first frame update
    public string Nameplayer;
    public string Status;
    public Image imgava;
    public Sprite spriteava;
    [Header("text")]
    public TextMeshProUGUI TextName;
    public TextMeshProUGUI TextStatus;

    void Start()
    {
        
    }

    public void setData(string name,string status,Sprite spriteava)
    {
        this.Nameplayer = name;this.Status = status;this.spriteava = spriteava;
        showUI();
    }
    public void showUI()
    {
        TextName.text = Nameplayer;
        TextStatus.text = Status;
        switch(Status)
        {
            case "Play": { TextStatus.color = Color.green; break; }
            case "Online": { TextStatus.color = Color.cyan; break; }
            case "Offline": { TextStatus.color = Color.black; break; }
          
        }
        imgava.sprite = spriteava;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
