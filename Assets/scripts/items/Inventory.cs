using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // Start is called before the first frame update

    public int quantity;
    public int max_quantity;
    public static Inventory instance;
    public GameObject slot_boxes;
    public List<Slot_boxes> list_slot = new List<Slot_boxes>();
    public bool[] is_equiped;

    void Start()
    {
       // quantity = max_quantity;
        is_equiped = new bool[quantity];
        instance = this;
        set_inventory();
    }

    public void set_inventory()
    {
        
        for(int i=0;i<max_quantity;i++)
        {
            GameObject a = Instantiate(slot_boxes, this.transform.position, Quaternion.identity);

            a.GetComponent<Slot_boxes>().number = i+1;
            a.transform.SetParent(this.gameObject.transform);
            a.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
            a.GetComponent<Slot_boxes>().text_numb.text = (a.GetComponent<Slot_boxes>().number).ToString();
            list_slot.Add(a.GetComponent<Slot_boxes>());
        }

    }




    // Update is called once per frame
    void Update()
    {
       
    }
}
