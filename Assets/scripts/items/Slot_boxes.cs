using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class Slot_boxes : MonoBehaviour
{

    public bool is_filled;
    public int number;
    public GameObject item;

    public TextMeshProUGUI text_numb;
    public GameObject image_skill_slot;
    public Image image_slot;
    public Button btn;

    public GameObject panel_stack;

    public GameObject target;
    public Image image_cd;

    // Start is called before the first frame update
    void Start()
    {
        btn = this.GetComponent<Button>();
        btn.onClick.AddListener(click_button);
        target = FindObjectOfType<controller>().gameObject;
    }

    public void use()
    {

        if (UI_manger.instance.IsEndgame == false)
        {
            if (UI_manger.instance.is_pause == false)
            {
                if (!target.GetComponent<PlayerEffect>().is_stun)
                {
                    if (Input.GetKeyDown(number.ToString()))
                    {
                        tweenButton();
                        item.GetComponent<Items>().use_item();
                    }
                        
                }
            }
        }
        
    }

     public void tweenButton()
    {
        Tween a = this.gameObject.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f);
        Tween b = this.gameObject.transform.DOScale(Vector3.one, 0.1f);
        Sequence tweensequence = DOTween.Sequence();
        tweensequence.Append(a);
        tweensequence.Append(b);
        tweensequence.Play();
    }


    public void show_image()
    {
       

        image_slot = this.image_skill_slot.GetComponent<Image>();


        if (item != null)
        {
            if (item.GetComponent<I_Skill_stack>() != null)
            {
                panel_stack.SetActive(true);
                panel_stack.GetComponentInChildren<TextMeshProUGUI>().text = "" + item.GetComponent<I_Skill_stack>().stack;
            }
            else panel_stack.SetActive(false);
        }
        else if (item == null) panel_stack.SetActive(false);

        //image_slot.fillAmount = item.GetComponent<Items>().Curr_cd
        //    / item.GetComponent<Items>().Max_cd;
    }
    public void show_cd()
    {
        if (item.GetComponent<I_Skill_passive>() == null)
        {

            if (item.GetComponent<I_Skill_turn_on>())
            {
                if (item.GetComponent<I_Skill_turn_on>().is_turn_on)
                {
                    image_slot.color = Color.red;
                }
                else
                {
                    image_slot.color = Color.white;
                }
            }


            else if(item.GetComponent<I_Skill_turn_on>()==null)

            if (item.GetComponent<Items>().mana_to_use > target.GetComponent<Stat>().curr_mana)
            {
                image_slot.color = Color.gray;
            }
           else
            {
                image_slot.color = Color.white;
            }               
                    }

        var colorcd = new Color(1, 1, 1, 0.2f);
        var colorcdend = new Color(1, 1, 1, 0f);
        if (item.GetComponent<Items>().Curr_cd < item.GetComponent<Items>().Max_cd)
        {
            image_cd.color = colorcd;
            image_cd.fillAmount = (item.GetComponent<Items>().Curr_cd /
               item.GetComponent<Items>().Max_cd);
        }
        else
        {
            image_cd.color = colorcdend;
        }

        //if (item.GetComponent<Items>().is_use == true)
        //    image_slot.color = Color.red;
        //else
        //    image_slot.color = Color.white;

    }

    public void click_button()
    {
        if (UI_manger.instance.IsEndgame == false)
        {
            if (UI_manger.instance.is_pause == false)
            {
                if (!target.GetComponent<PlayerEffect>().is_stun)
                {
                    if (item != null)
                        item.GetComponent<Items>().use_item();
                }
            }
        }
        
    }

        // Update is called once per frame
        void Update()
    {
        show_image(); 
        if(is_filled)
        {
          
                use();
                show_cd();
            

        }
    }
}
