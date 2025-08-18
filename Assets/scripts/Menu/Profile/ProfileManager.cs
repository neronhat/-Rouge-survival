using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public class ProfileManager : MonoBehaviour
{
   public TextMeshProUGUI textAlltimeplay;
    public TextMeshProUGUI textmaxplaytime;
    public TextMeshProUGUI textMaxDmgDeal;
    public TextMeshProUGUI textMatch;

    // Start is called before the first frame update
    void Start()
    {
        setdata();
    }


    public void setdata()
    {

      var  curr_time = DataManager.instance.getallTimeplay();
       var curr_hr = (curr_time / (60 * 60));
       var curr_min = ((curr_hr - (int)curr_hr)) * 60;
       var curr_sec = (curr_min - (int)(curr_min)) * 60;

        var curr_time1 = DataManager.instance.getMaxTimeplay();
        var curr_hr1 = (curr_time1 / (60 * 60));
        var curr_min1 = ((curr_hr1 - (int)curr_hr1)) * 60;
        var curr_sec1 = (curr_min1 - (int)(curr_min1)) * 60;

        var MaxDmg = DataManager.instance.getMaxDmgDeal();

        var match= DataManager.instance.getMatch();


        textAlltimeplay.text ="Time Played: "+ (int)curr_hr +"h"+ (int)curr_min +"m"+ (int)curr_sec +"s";
        textmaxplaytime.text = "Best survival time: " + (int)curr_hr1 + "h" + (int)curr_min1 + "m" + (int)curr_sec1 + "s";
        textMaxDmgDeal.text = "Highest kill count: " + (int)MaxDmg;
        textMatch.text = "Matches: " + (int)match;

    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
