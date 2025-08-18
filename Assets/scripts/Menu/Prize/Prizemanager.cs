using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public class Prizemanager : MonoBehaviour
{
    public Image imgbackgroundprize;
    public Image imgcurrprize;
    public TextMeshProUGUI textcurmoney;
    public float maxprize;
    public float currprize;
    public static Prizemanager instance;

    public float []listprize;
    public GameObject[] listobjectprize;

    // Start is called before the first frame update

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        setup();
        setlistprize();
    }
    public void setup()
    {
        currprize = DataManager.instance.getPrize();
        imgcurrprize.fillAmount = currprize / maxprize;
        textcurmoney.text = Mathf.Round(currprize) + "/" + maxprize;
        //setprize(currprize);
    }

    public void setprize(float value)
    {
        DataManager.instance.setPrize(value);
        currprize += value;
        textcurmoney.text = Mathf.Round(currprize) + "/" + maxprize;
        imgcurrprize.fillAmount = currprize / maxprize;
    }

    public  void setlistprize()
    {
        for(int i=0;i<listprize.Length;i++)
        {
            listobjectprize[i].transform.localPosition = new Vector3(imgbackgroundprize.GetComponent<RectTransform>().rect.width * (listprize[i] /maxprize)-(imgbackgroundprize.GetComponent<RectTransform>().rect.width/2), 87.5f, 0);
            Debug.Log("w: " + imgbackgroundprize.GetComponent<RectTransform>().rect.width + " rate: " + (listprize[i] / maxprize));
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
