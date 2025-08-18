using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;


public class Tween_Ani : MonoBehaviour,
    ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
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

    }

    public void OnPointerExit(PointerEventData eventData)
    {

    }


    public void OnPointerDown(PointerEventData eventData)
    {
        //ManagerAll.instance.musicmanager.Clickbutton();
        Tween a = this.gameObject.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f);
        a.SetUpdate(true);
        a.Play();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Tween b = this.gameObject.transform.DOScale(Vector3.one, 0.1f);
        b.SetUpdate(true);
        b.Play();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
