using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
public class SettingMaingame : MonoBehaviour
{

    public Slider slidermusic;
    public Slider slidersound;
    public float valuermusic;
    public float valuesound;
    public TextMeshProUGUI Textvaluermusic;
    public TextMeshProUGUI Textvaluesound;
    public GameObject panelsetting;


    public AudioSource musicsource;
    public AudioSource soundsource;
    public AudioClip[] listmusic;
    public AudioClip[] listsound;

    public static SettingMaingame instance;

    public int ranmusic = 0;

    public GameObject panelstats;

    public bool isstats;


    public AudioClip[] listskillmusic;

    public AudioClip[] listsoundfire;

    public AudioClip[] listsoundfireenemy;


    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
        ranmusic = Random.Range(0, listmusic.Length);
    }
    void Start()
    {
        setup();
        playbattle();
    }

    public void onclickopensetting()
    {
        panelsetting.SetActive(true);
        playButtonsetting();
    }

    public void onclickclosesetting()
    {
        panelsetting.SetActive(false);
        playButtonclose();
        DataManager.instance.setMusic(slidermusic.value);
        DataManager.instance.setSound(slidersound.value);
    }

    public void Onlicksetmusic()
    {
        slidermusic.value = (slidermusic.value / 1);
        Textvaluermusic.text = Mathf.RoundToInt((slidermusic.value / 1) * 100) + "%";
        musicsource.volume = slidermusic.value;
    }

    public void OnlicksetSound()
    {
        slidersound.value = (slidersound.value / 1);
        Textvaluesound.text = Mathf.RoundToInt((slidersound.value / 1) * 100) + "%";
        soundsource.volume = slidersound.value;
    }

    public void setup()
    {

        // var ranmusic = Random.Range(0, listmusic.Length);

        musicsource.clip = (listmusic[ranmusic]);
        musicsource.Play();

        slidersound.value = (DataManager.instance.getSound() / 1);
        Textvaluesound.text = Mathf.RoundToInt((slidersound.value / 1) * 100) + "%";
        soundsource.volume = slidersound.value;

        slidermusic.value = (DataManager.instance.getMusic() / 1);
        Textvaluermusic.text = Mathf.RoundToInt((slidermusic.value / 1) * 100) + "%";
        musicsource.volume = slidermusic.value;



    }


    public void playbattle()
    {
        soundsource.PlayOneShot(listsound[0]);
    }

    public void playButtonsetting()
    {
        soundsource.PlayOneShot(listsound[1]);
    }

    public void playButtonclose()
    {
        soundsource.PlayOneShot(listsound[2]);
    }

   

    public void Playbacktomenu()
    {

        musicsource.clip = (listmusic[ranmusic]);
       
        musicsource.Play();
    }

    public void Playvoicepick()
    {
        soundsource.PlayOneShot(listsound[6]);
    }

    public void onclickopenstats()
    {
        if (!isstats)
        {
            panelstats.SetActive(false);
            isstats = true;
        }
        else
        {
            panelstats.SetActive(true);
            isstats = false;
        }
    }


    public void Playskill(int num)
    {
        soundsource.PlayOneShot(listskillmusic[num]);
    }


    public void Playfire(int num)
    {
        soundsource.PlayOneShot(listsoundfire[num]);
    }

    public void Playlistskill()
    {
        soundsource.PlayOneShot(listsound[3]);
    }


    public void Playbutton()
    {
        soundsource.PlayOneShot(listsound[1]);
    }
    public void Playexp()
    {
        soundsource.PlayOneShot(listsound[4]);
    }

    public void Playdie()
    {
        soundsource.PlayOneShot(listsound[5]);
    }



    public void Playfireenemy(int num)
    {
        if (num < 0) return;
      else  soundsource.PlayOneShot(listsoundfireenemy[num]);
    }




    // Update is called once per frame
    void Update()
    {

    }
}