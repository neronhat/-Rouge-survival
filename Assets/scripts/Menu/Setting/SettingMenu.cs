using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

public class SettingMenu : MonoBehaviour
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

    public AudioClip[] listvoice;

    public static SettingMenu instance;
    public int indexvoice;

    public int ranmusic=-1;

    public AudioClip[] listbetwin;
    public AudioClip[] listbetlose;

    public TMP_InputField inputreset;

    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
        ranmusic = Random.Range(0, listmusic.Length);
    }
    void Start()
    {
        setup();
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
       // slidermusic.value = (slidermusic.value / 1);
        Textvaluermusic.text = Mathf.RoundToInt((slidermusic.value / 1) * 100) + "%";
        musicsource.volume = slidermusic.value;
    }

    public void OnlicksetSound()
    {
      //  slidersound.value = (slidersound.value / 1);
       Textvaluesound.text = Mathf.RoundToInt((slidersound.value / 1) * 100) + "%";
        soundsource.volume = slidersound.value;
    }

    public void setup()
    {

       // var ranmusic = Random.Range(0, listmusic.Length);
      
        musicsource.clip=(listmusic[ranmusic]);
        musicsource.Play();

        slidersound.value = (DataManager.instance.getSound()/ 1);
        Textvaluesound.text = Mathf.RoundToInt((slidersound.value / 1) * 100) + "%";
        soundsource.volume = slidersound.value;

        slidermusic.value = (DataManager.instance.getMusic() / 1);
        Textvaluermusic.text = Mathf.RoundToInt((slidermusic.value / 1) * 100) + "%";
        musicsource.volume = slidermusic.value;



    }


    public void playButtonsound()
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

    public void playButtontab()
    {
        soundsource.PlayOneShot(listsound[3]);
    }

    public void playmatchpick()
    {
        musicsource.PlayOneShot(listsound[4]);
    }

    public void playselect()
    {
       // musicsource.Pause();
        musicsource.clip=(listsound[5]);
     //  musicsource.PlayOneShot(listsound[5]);
        musicsource.Play();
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

    public void Playvoicehero(int num)
    {
        if (indexvoice != num)
        {  
            soundsource.PlayOneShot(listvoice[num]);
            indexvoice = num;
        }
       
    }

    public void Playbetwin()
    {
        var ran = Random.Range(0, listbetwin.Length);
        soundsource.PlayOneShot(listbetwin[ran]);
    }

    public void Playbetlose()
    {
        var ran = Random.Range(0, listbetlose.Length);
        soundsource.PlayOneShot(listbetlose[ran]);
    }

    public void resetdata()
    {
        if (inputreset.text == "i want to delete")
        {
            DataManager.instance.ResetData();
            DataManager.instance.setupall();
            DataManager.instance.IndexScene = 1;
            SceneManager.LoadScene("Loading");
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
