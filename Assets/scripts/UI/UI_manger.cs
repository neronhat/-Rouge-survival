using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class UI_manger : MonoBehaviour
{
    public GameObject target;
    [Header("Status")]
    public Image img_curr_hp;
    public Image img_curr_hp2;
    public Image img_curr_mana;
    public Image img_curr_mana2;

    public TextMeshProUGUI text_hp;
    public TextMeshProUGUI text_mana;

    public Image img_curr_exp;
    public TextMeshProUGUI text_lv;



    public float rate_time_img2;
    public float max_rate_time_img2;
    public float rate_time;

    public float curr_hp_2;
    public float curr_mana_2;
    public float rate_curr_bg2;
    [Header("time")]
    public float curr_time;
    public float curr_sec;
    public float curr_min;
    public float curr_hr;
    public TextMeshProUGUI text_time;
    [Header("dmg_deal")]
    [Header("max_dmg")]
    public int killed;
    public float max_dmg;
    public float stack_max_dmg;
    public float time_max_dmg;
    public float max_time_max_dmg;

    [Header("dmg_per_time")]
    public bool start_cal_max_dmg_per_time;
    public float stack_dmg_per_time;
    public float max_dmg_per_time;
   // public float max_dmg_per_time;
    public float time_dmg_per_time;
    public float max_time_dmg_per_time;
    public float dmg_deal_per_time;

    [Header("dmg_curr")]
    public float dmg_curr;
    [Header("string_dmg")]
    public string string_killed;
    public string string_max_dmg;
    public string string_dmg_per_time;
    public string string_dmg_curr;

    public TextMeshProUGUI text_killed;
    public TextMeshProUGUI text_max_dmg;
    public TextMeshProUGUI text_dmg_per_time;
    public TextMeshProUGUI text_dmg_curr;

    public float dmg_deal;


    public GameObject panel_pick_skills;
    public int count_is_pause;
    public bool is_pause;

    public TextMeshProUGUI text_str;
    public TextMeshProUGUI text_agi;
    public TextMeshProUGUI text_intel;


    public static UI_manger instance;

    public Image avatar;

    public TextMeshProUGUI TextMoney;


    public int amountspecialcreep;


    // stop
    [Header("Pause")]
    public bool IsStop;

    public GameObject PanelPause;

    [Header("Endgame")]
    public bool IsEndgame;

    public GameObject panelendgame;


    public GameObject panelSetting;

    public bool isSetMoney;

    public GameObject panelExitMenu;

    public VariableJoystick joystick;

    public TextMeshProUGUI text_repick;

    [Header("platform")]
    public bool is_Mobile;


    private void Awake()
    {
        instance = this;

        if (Application.isMobilePlatform)
        {
            is_Mobile = true;
        }
        else is_Mobile = false;

      //  avatar.sprite = FindObjectOfType<Stat>().avatar;
    }


    // Start is called before the first frame update
    void Start()
    {

      //  avatar.sprite = FindObjectOfType<Stat>().avatar;
        target = FindObjectOfType<controller>().gameObject;
        FindObjectOfType<Canvas>().worldCamera = target.GetComponent<Camera>();
        avatar.sprite = target.GetComponent<Stat>().avatar;
        time_dmg_per_time = max_time_dmg_per_time;
        time_max_dmg = max_time_max_dmg;
      //  target = controller.controller_player.gameObject;
        curr_hp_2 = target.GetComponent<Stat>().curr_hp;

        SetTextMoney();
        text_repick.text = "Repick(2)";
        panelSetting.SetActive(false);

      //  instance = this;

    }
    public void show_hp_mana()
    {
        img_curr_hp.fillAmount = target.GetComponent<Stat>().curr_hp / target.GetComponent<Stat>().max_hp;
        img_curr_mana.fillAmount = target.GetComponent<Stat>().curr_mana / target.GetComponent<Stat>().max_mana;

        img_curr_hp2.fillAmount = curr_hp_2 / target.GetComponent<Stat>().max_hp;
        img_curr_mana2.fillAmount = curr_mana_2 / target.GetComponent<Stat>().max_mana;





        rate_time_img2 += Time.deltaTime;
        if(max_rate_time_img2-rate_time_img2>rate_time)
            {
            manager_curr_bg2();
            max_rate_time_img2 += rate_time_img2;
        }


    }
    public void show_lv()
    {
        img_curr_exp.fillAmount = target.GetComponent<Stat>().curr_exp / target.GetComponent<Stat>().max_exp;
    }



        public void manager_curr_bg2()
    {

        if (curr_hp_2 < target.GetComponent<Stat>().curr_hp)
        {
            curr_hp_2 += rate_curr_bg2;
        }
       else if (target.GetComponent<Stat>().curr_hp < curr_hp_2)
            {
                curr_hp_2 -= rate_curr_bg2;
            }

        if (curr_mana_2 < target.GetComponent<Stat>().curr_mana)
        {
            curr_mana_2 += rate_curr_bg2;
        }
        else if (target.GetComponent<Stat>().curr_mana < curr_mana_2)
        {
            curr_mana_2 -= rate_curr_bg2;
        }




    }

    public void show_text()
    {
        text_hp.text= Mathf.Round(target.GetComponent<Stat>().curr_hp) + "/"+ Mathf.Round(target.GetComponent<Stat>().max_hp);
        text_mana.text = Mathf.Round(target.GetComponent<Stat>().curr_mana) +"/"+ Mathf.Round(target.GetComponent<Stat>().max_mana);
        text_lv.text = target.GetComponent<Stat>().curr_lv.ToString();
       // text_time.text = (int)curr_hr + ":" + (int)curr_min + ":" + (int)curr_sec;

        text_time.text = (int)curr_min + ":" + (int)curr_sec;

        text_killed.text = string_killed + killed;
        text_max_dmg.text = string_max_dmg + Mathf.Round(max_dmg);
        text_dmg_per_time.text = string_dmg_per_time + Mathf.Round(max_dmg_per_time);
        text_dmg_curr.text = string_dmg_curr + Mathf.Round(dmg_curr);
        text_str.text =": "+ System.Math.Round((decimal)(controller.controller_player.GetComponent<Stat>().stre+ controller.controller_player.GetComponent<Stat>().stre_bonus),1);
        text_agi.text = ": " + System.Math.Round((decimal)(controller.controller_player.GetComponent<Stat>().agi + controller.controller_player.GetComponent<Stat>().agi_bonus), 1);
        text_intel.text = ": " +System.Math.Round ((decimal)( controller.controller_player.GetComponent<Stat>().intel + controller.controller_player.GetComponent<Stat>().int_bonus), 1);
        text_repick.text = "Repick(" + target.GetComponent<Stat>().time_repick + ")";
    }

    public void manager_time()
    {
         curr_time += Time.deltaTime;
        curr_hr = (curr_time / (60 * 60));
        curr_min = ((curr_hr-(int)curr_hr)) * 60;
        curr_sec = (curr_min- (int)(curr_min))*60;
    }



    public void add_dmg(float dmg)
    {
        if (!IsEndgame)
        {
            dmg_deal += dmg;
            dmg_deal_per_time += dmg;
        }
    }


    public void add_killed(float money)
    {
        if (!IsEndgame)
        {
            killed += 1;
            target.GetComponent<controller>().setMoney(money);
          
            SetTextMoney();
        }

    }




    public void manager_max_dmg()
    {
        stack_max_dmg = dmg_deal;

        dmg_curr = stack_max_dmg;
        if (stack_max_dmg!=0)
        {
            time_max_dmg -= Time.deltaTime;

           

            if (time_max_dmg > 0)
            {
                //stack_max_dmg = dmg_deal;

                //dmg_curr = stack_max_dmg;
                if (stack_max_dmg >= max_dmg)
                {
                    max_dmg = stack_max_dmg;
                }
            }
            else if (time_max_dmg <= 0)
            {


                time_max_dmg = max_time_max_dmg;
                dmg_deal = 0;
                stack_max_dmg = 0;
            }
        }
       
    }

    public void manager_max_dmg_per_time()
    {
        stack_dmg_per_time = dmg_deal_per_time;

        max_dmg_per_time = stack_dmg_per_time;
        if (stack_dmg_per_time!=0)
        {
            time_dmg_per_time -= Time.deltaTime;

            if (time_dmg_per_time > 0)
            {
                stack_dmg_per_time = dmg_deal_per_time;

                max_dmg_per_time = stack_dmg_per_time;

            }
            else if (time_dmg_per_time <= 0)
            {


                time_dmg_per_time = max_time_dmg_per_time;
                dmg_deal_per_time = 0;
                stack_dmg_per_time = 0;
            }
        }

    }


    public void manager_pause()
    {

        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
            if (is_pause == false)
            {
            //  Pick_skill_manager.instance.random_iteam();
          //  Pick_skill_manager.instance.random_iteam();
            panel_pick_skills.SetActive(true);
                Pick_skill_manager.instance.random_iteam();
            SettingMaingame.instance.Playlistskill();
                is_pause = true;
                Time.timeScale = 0;
            }
            else if (is_pause == true)
            {
                panel_pick_skills.SetActive(false);
                is_pause = false;
                Time.timeScale = 1;

            }

      //  }
       
    }




    public void StopPlaying()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SettingMaingame.instance.playButtonsetting();
            if (IsStop == false)
            {

                if(is_pause==false)
                {
                    Debug.Log("show");
                    PanelPause.SetActive(true);
                    PanelPause.GetComponent<PauseManager>().SetText();
                    Time.timeScale = 0;
                }
                else if (is_pause == true)
                {
                    PanelPause.SetActive(false);
                }
                    IsStop = true;
            }

           else if (IsStop == true)
            {

                if (is_pause == false)
                {
                    Time.timeScale = 1;
                    PanelPause.SetActive(false);
                }
                else if(is_pause==true)
                {
                    PanelPause.SetActive(true);
                }
                IsStop = false;
            }
        }
    }



    public void OnClickPause()
    {
        {
            if (IsStop == false)
            {

                if (is_pause == false)
                {
                    Debug.Log("show");
                    PanelPause.SetActive(true);
                    PanelPause.GetComponent<PauseManager>().SetText();
                    Time.timeScale = 0;
                  
                }
                else if (is_pause == true)
                {
                    PanelPause.SetActive(false);
                    Debug.Log("unshow");
                   
                }

                IsStop = true;
            }

            else if (IsStop == true)
            {

                if (is_pause == false)
                {
                    Time.timeScale = 1;
                    PanelPause.SetActive(false);
                }
                else if (is_pause == true)
                {
                    PanelPause.SetActive(true);
                }
                IsStop = false;
            }
        }
        SettingMaingame.instance.playButtonsetting();
    }





    public void manager_curr_dmg()
    {
        
    }



    

    public void SetTextMoney()
    {
        TextMoney.text = target.GetComponent<controller>().getMoney().ToString();
    }




    public void manager_all_time()
    {
       
          manager_max_dmg();
        manager_max_dmg_per_time();
    }

    public void AddAmountSpecialCreep()
    {
        amountspecialcreep++;
    }


    public void endgamemanager()
    {

        if(target.GetComponent<Stat>().curr_hp<=0)
        {
            IsEndgame = true;
        }


        if(IsEndgame)
        {
            panelendgame.SetActive(true);
            if (isSetMoney == false)
            {
                DataManager.instance.setMoney(target.GetComponent<controller>().getMoney());
                DataManager.instance.setalltimeplay(curr_time);
                DataManager.instance.setMaxtimeplay(curr_time);
                DataManager.instance.setMaxDmgDeal(killed);
                DataManager.instance.setMatch(1);
                SettingMaingame.instance.Playdie();

              isSetMoney = true;
            }
        }
        else
        {
            manager_time();
        }
    }


    public void onclickmenu()
    {
        DataManager.instance.IndexScene = 1;
        SceneManager.LoadScene("Loading");
    }


    public void onlickOpenSetting()
    {
        panelSetting.SetActive(true);
        SettingMaingame.instance.playButtonsetting();
    }

    public void onlickCloseSetting()
    {
        panelSetting.SetActive(false);
       // SettingMaingame.instance.playButtonsetting();
    }

    public void onlickOpenExit()
    {
       panelExitMenu.SetActive(true);
        SettingMaingame.instance.playButtonsetting();
    }

    public void onlickNoexit()
    {
        panelExitMenu.SetActive(false);
        SettingMaingame.instance.playButtonsetting();
    }

    public void onlickYesExit()
    {
        DataManager.instance.IndexScene = 1;
        Time.timeScale = 1;
        SceneManager.LoadScene("Loading");
    }

    public void on_click_repick()
    {


        if ( target.GetComponent<Stat>().time_repick > 0)
        {
           
            target.GetComponent<Stat>().time_repick -= 1;
           // text_repick.text = "Repick(" + target.GetComponent<Stat>().time_repick + ")";
            Pick_skill_manager.instance.repick_skill();
            SettingMaingame.instance.Playlistskill();
        }
      
    }

    public void controlplayer()
    {
      // controller
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsEndgame)
        {
            StopPlaying();
        }
       // manager_pause();
      //  manager_time();
        show_lv();
        show_hp_mana();
        show_text();
        manager_all_time();
        endgamemanager();
    }
}
