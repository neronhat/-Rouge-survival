using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Slot_pick : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject contain;

    public TextMeshProUGUI text_name;

    public TextMeshProUGUI text_detail;

    public Image img;

    void Start()
    {
        
    }

    public void set_data()
    {
        text_name.text=contain.GetComponent<Items>().name_item;
        text_detail.text = contain.GetComponent<Items>().name_detail;
        img.sprite = contain.GetComponent<Items>().sprite;
    }
    

    // Update is called once per frame
    void Update()
    {
        set_data();
    }
}
