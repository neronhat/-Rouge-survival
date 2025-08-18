using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;
public class Tween_scale : MonoBehaviour,
    ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public float in_ratio;
    public float out_ratio;
    public float time;
    // Start is called before the first frame update
    void Start()
    {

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

    public void OnSelect(BaseEventData eventData)
    {

    }

    public void OnDeselect(BaseEventData eventData)
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //ManagerAll.instance.musicmanager.Clickbutton();
        Tween a = this.gameObject.transform.DOScale(new Vector3(in_ratio, in_ratio, in_ratio), time);
        a.Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //ManagerAll.instance.musicmanager.Clickbutton();
        Tween a = this.gameObject.transform.DOScale(new Vector3(out_ratio, out_ratio, out_ratio), time);
        a.Play();
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        //ManagerAll.instance.musicmanager.Clickbutton();
      
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       
    }
    // Update is called once per frame
    void Update()
    {

    }

}
