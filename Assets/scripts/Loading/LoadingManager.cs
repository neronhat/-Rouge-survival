using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
public class LoadingManager : MonoBehaviour
{
    // Start is called before the first frame update

    public float currTimeLoading;
    public float valueLoading;

    public float TimeLoading;

    public float MaxTimeLoading;

    public float MinTimeLoading;

    public string []ListName;

    public int index;
    public bool isLoading;

    public Slider Sli;
    public TextMeshProUGUI textloading;
    public GameObject[] dot;
    

    private void Awake()
    {
        index = DataManager.instance.IndexScene;
        Time.timeScale = 1;
    }
    void Start()
    {
        tween();
         valueLoading = Time.deltaTime/2;
        TimeLoading = Random.Range(MinTimeLoading, MaxTimeLoading);
        StartCoroutine(Loadsceneasync());
    }







    IEnumerator Loadsceneasync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(ListName[index].ToString());
        operation.allowSceneActivation = false;
        float pro = 0f;
        //while(operation.progress<0.9f)
        //{
        //    yield return null;
        //}

        while(pro<TimeLoading)
        {
            pro += Time.deltaTime;
            Sli.value = pro / TimeLoading;
            textloading.text = "LOADING";
            yield return null;
        }
      
            operation.allowSceneActivation = true;
        
        
    }

    public void tween()
    {
        Tween a = this.dot[0].transform.DOScale(1.3f, 0.5f).SetEase(Ease.InOutSine);
        Tween a1 = this.dot[0].transform.DOScale(1f, 0.5f).SetEase(Ease.InOutSine);

        Tween b = this.dot[1].transform.DOScale(1.3f, 0.5f).SetEase(Ease.InOutSine);
        Tween b1 = this.dot[1].transform.DOScale(1f, 0.5f).SetEase(Ease.InOutSine);

        Tween c= this.dot[2].transform.DOScale(1.3f, 0.5f).SetEase(Ease.InOutSine);
        Tween c1 = this.dot[2].transform.DOScale(1f, 0.5f).SetEase(Ease.InOutSine);

        Sequence tweensequence = DOTween.Sequence();
        Sequence tweensequence2 = DOTween.Sequence();
        Sequence tweensequence3 = DOTween.Sequence();

        tweensequence.Append(a);
        tweensequence.Append(a1);
       
        tweensequence2.Append(b);
        tweensequence2.Append(b1);
 

        tweensequence3.Append(c);
        tweensequence3.Append(c1);
     

        Sequence master = tweensequence.Join(tweensequence2.Join(tweensequence3));
        master.SetLoops(-1);
        master.Play();
    }



    public void loadingscene()
    {
        SceneManager.LoadScene(ListName[index]);
    }

    // Update is called once per frame
    void Update()
    {
        
        //RunLoading();
       // RunUI();
    }
}
