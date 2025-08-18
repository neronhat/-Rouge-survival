using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Betmanager : MonoBehaviour
{
    public float maxpoint;
    public float minpoint;
    public float currpoint;
    public float ratepoint;
    public float percent;
    public float percentperpoint;
 
    public float midpoint1;
    public float midpoint2;

    public float targetpoint;

    public float Maxcalnumb;
    public float calnumb;

    public bool isrun;


    public Slider sliderobject;

    public TextMeshProUGUI textcurrpoint;

    public TextMeshProUGUI textmid1;

    public TextMeshProUGUI textmid2;

    public GameObject panellimit;


    public TextMeshProUGUI TextResult;

    public TextMeshProUGUI textMoney;


    public float currbetvalue;
    public TextMeshProUGUI textcurrbetvalue;

    public float ratebet=0;
    public bool iscanbet;

    public float percentrate;


    // Start is called before the first frame update
    void Start()
    {
        setupmoney();
        Maxcalnumb = Random.Range(5,10);
        calnumb = Maxcalnumb;
        textmid1.text = "?";
        textmid2.text = "?";
       
    }

    private void calpercent(float number)
    {
        percentperpoint = number / 2;     
    }

    private void calmidpoint()
    {
        float randompoint = Random.Range(minpoint + percentperpoint, maxpoint - percentperpoint);

        panellimit.GetComponent<RectTransform>().localPosition = new Vector3(randompoint, 0,0);
        panellimit.GetComponent<RectTransform>().sizeDelta= new Vector2 (percentperpoint*2, 1);

        midpoint1 = randompoint - percentperpoint;
        midpoint2 = randompoint + percentperpoint;
        textmid1.text = Mathf.Round(midpoint1).ToString();
        textmid2.text = Mathf.Round(midpoint2).ToString();
        Debug.Log(percentperpoint);
        Debug.Log(midpoint1 + " - " + midpoint2);
    }

    
    public void managerRun()
    {
        if(isrun)
        {

             calrunpoint(Time.deltaTime *10*calnumend(ref calnumb));
            sliderobject.value = (currpoint/100);
            textcurrpoint.text = Mathf.Round(currpoint).ToString();
        }
        else
        {
          
        }
    }


    private float calnumend(ref float cal)
    {
        if (cal >0)
            cal -= Time.deltaTime;
        else
        {
            cal = 0;
            Maxcalnumb = Random.Range(5,10);
            calnumb = Maxcalnumb;
            if (currpoint <= minpoint) currpoint = minpoint;
            if (currpoint >= maxpoint) currpoint = maxpoint;
            checkresult();
            
            isrun = false;
        }

        return cal;
    }



    public void calrunpoint(float number)
    {
       

        if (currpoint<targetpoint)
        {
     
            targetpoint = maxpoint;
            currpoint += number;
            

        }
        else if (currpoint >=targetpoint)
        {
       
            targetpoint = minpoint;
            currpoint -= number;
  
        }
    }



    public void checkresult()
    {
        if ((int)currpoint >= (int)midpoint1 && (int)currpoint <= (int)midpoint2)
        {
            TextResult.text = "You won !!!";
            DataManager.instance.setMoney((currbetvalue*ratebet)-currbetvalue);
            Prizemanager.instance.setprize((currbetvalue * ratebet) - currbetvalue);
            SettingMenu.instance.Playbetwin();
        }
        else
        {
            TextResult.text = "You lose...";
            DataManager.instance.setMoney(-currbetvalue);
            SettingMenu.instance.Playbetlose();
        }
        setupmoney();
    }

    public void checkcondition()
    {
        if (currbetvalue <= DataManager.instance.Money && ratebet != 0)
        {
            iscanbet = true;
        }
        else iscanbet = false;
    }

    public void onclickbet()
    {
        if (isrun == false)
        {
            //calpercent(10);
            //calmidpoint();
            checkcondition();
            if (iscanbet)
            {
                SettingMenu.instance.playButtonsound();
                isrun = true;
            }
        }

    }

    public void onlick55()
    {
        if (isrun == false)
        {
            calpercent(50);
            percentrate = 50;
            ratebet = 2f;
            TextResult.text = percentrate+"% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
            calmidpoint();
            SettingMenu.instance.playButtontab();
        }
    }

    public void onlick35()
    {
        if (isrun == false)
        {
            calpercent(35);
            percentrate = 35;
            ratebet = 3f;
            TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
            calmidpoint();
            SettingMenu.instance.playButtontab();
        }
    }

    public void onlick25()
    {
        if (isrun == false)
        {
            calpercent(20);
            percentrate = 20;
            ratebet = 4f;
            TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
            calmidpoint();
            SettingMenu.instance.playButtontab();
        }
    }


    public void onlick10()
    {
        if (isrun == false)
        {
            calpercent(10);
            percentrate = 10;
            ratebet = 5f;
            TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
            calmidpoint();
            SettingMenu.instance.playButtontab();
        }
    }



    public void increatebet()
    {
        
        if (DataManager.instance.Money > (currbetvalue)+100)
        {
            currbetvalue += 100;
            //  textcurrbetvalue.text = Mathf.Round(currbetvalue).ToString();
            SettingMenu.instance.playButtontab();
        }
        else
        {
            minbet();
        }
        textcurrbetvalue.text = Mathf.RoundToInt(currbetvalue).ToString();
        TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();


    }


    public void decreatebet()
    {
        if (DataManager.instance.Money >= currbetvalue && currbetvalue > 200)
        {
            currbetvalue -= 100;
            SettingMenu.instance.playButtontab();

            //  textcurrbetvalue.text = Mathf.Round(currbetvalue).ToString();
        }
        else
        {
            minbet();
        }
        textcurrbetvalue.text = Mathf.RoundToInt(currbetvalue).ToString();
        TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
    }

    public void maxbet()
    {
        if (DataManager.instance.Money >= 100)
        {
            currbetvalue = DataManager.instance.Money;
            textcurrbetvalue.text = Mathf.RoundToInt(currbetvalue).ToString();
            SettingMenu.instance.playButtontab();
        }
        TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
    }

    public void minbet()
    {
        if (DataManager.instance.Money >= 100)
        {
            currbetvalue = 100;
            textcurrbetvalue.text = Mathf.RoundToInt(currbetvalue).ToString();
            SettingMenu.instance.playButtontab();
        }
        TextResult.text = percentrate + "% win => " + (Mathf.RoundToInt(currbetvalue * ratebet)).ToString();
    }


    public void setupmoney()
    {
        textMoney.text = Mathf.RoundToInt(DataManager.instance.Money).ToString();
    }


    // Update is called once per frame
    void Update()
    {

        managerRun();
    }
}
