using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

public class PauseItem : MonoBehaviour   
    ,ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{

    public Image ImgItem;
    public string detail;
    public string skill_name;
    public GameObject panel_skill_detail;
    public GameObject prefab_panel;





    // Start is called before the first frame update
    void Start()
    {
        prefab_panel = Instantiate(panel_skill_detail, transform.position, Quaternion.identity);
        prefab_panel.transform.SetParent(( this.transform));
        //prefab_panel.transform.Translate(new Vector2(prefab_panel.transform.localPosition.x, prefab_panel.transform.localPosition.y));
        prefab_panel.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
    }

    public void OnSelect(BaseEventData eventData)
    {

    }

    public void OnDeselect(BaseEventData eventData)
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (skill_name != "")
        {
            prefab_panel.GetComponent<Pauseitem_Detail>().text_name.text = skill_name;
            prefab_panel.GetComponent<Pauseitem_Detail>().text_detail.text = detail;
            //ManagerAll.instance.musicmanager.Clickbutton();
            Tween a = this.gameObject.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f);
            a.SetUpdate(true);
            a.Play();

            prefab_panel.SetActive(true);
            Debug.Log("suc");
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (skill_name != "")
        {
            Tween b = this.gameObject.transform.DOScale(Vector3.one, 0.1f);
            b.SetUpdate(true);
            b.Play();
            prefab_panel.SetActive(false);
            Debug.Log("off");
        }
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        ////ManagerAll.instance.musicmanager.Clickbutton();
        //Tween a = this.gameObject.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f);
        //a.SetUpdate(true);
        //a.Play();
       
        //prefab_panel.SetActive(true);
        //Debug.Log("suc");


    }

    public void OnPointerUp(PointerEventData eventData)
    {
        //Tween b = this.gameObject.transform.DOScale(Vector3.one, 0.1f);
        //b.SetUpdate(true);
        //b.Play();
        //prefab_panel.SetActive(false);
        //Debug.Log("off");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
