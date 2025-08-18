using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{

   public static DataManager instance;


    [Header("resource")]
    public float Money;
    public float Prize;
    [Header("loading")]
    public int IndexScene;
    [Header("GamePlay")]
    public int IndexPlayer;
    public int IndexMap;
    public int IndexWeapon;

    [Header("custom")]
    public int Indexavacustom;
    public string Nameplayer;
  

    [Header("setting")]
    public float Music;
    public float Sound;
    [Header("Profile")]
    public float AllSecPlay;
    public float Match;
    public float MaxDmgDeal;
    public float MaxSecPlay;

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(this.gameObject);

        // ResetData();
        //SetupIntdata("IndexPlayer", 0);
        //SetupIntdata("IndexWeapon", 0);
        //SetupIntdata("IndexMap", 0);
        //IndexPlayer = getIndexplayer2();
        //IndexWeapon = getIndexweapon2();
        //IndexMap = getIndexMap2();
        //SetupFloatdata("Money",0);
        //Money = getMoney();
        //Setupstringdata("Nameplayer", "User001");
        //Nameplayer = getnameplayer();

        //SetupFloatdata("Prize", 0);
        //Prize = getPrize();

        //SetupIntdata("Indexavacustom",0);
        //Indexavacustom = getIndexava();

        //SetupFloatdata("Music", 0.7f);
        //SetupFloatdata("Sound", 0.7f);
        //Music = getMusic();
        //Sound = getSound();

        //SetupFloatdata("AllSecPlay", 0f);
        //SetupFloatdata("MaxSecPlay", 0f);
        //SetupFloatdata("MaxDmgDeal",0f);
        //SetupFloatdata("Match", 0f);
        //AllSecPlay = getallTimeplay();
        //MaxSecPlay = getMaxTimeplay();
        //MaxDmgDeal = getMaxDmgDeal();
        //Match = getMatch();

        setupall();
    }


    public void setupall()
    {
        SetupIntdata("IndexPlayer", 0);
        SetupIntdata("IndexWeapon", 0);
        SetupIntdata("IndexMap", 0);
        IndexPlayer = getIndexplayer2();
        IndexWeapon = getIndexweapon2();
        IndexMap = getIndexMap2();
        SetupFloatdata("Money", 0);
        Money = getMoney();
        Setupstringdata("Nameplayer", "User001");
        Nameplayer = getnameplayer();

        SetupFloatdata("Prize", 0);
        Prize = getPrize();

        SetupIntdata("Indexavacustom", 0);
        Indexavacustom = getIndexava();

        SetupFloatdata("Music", 0.7f);
        SetupFloatdata("Sound", 0.7f);
        Music = getMusic();
        Sound = getSound();

        SetupFloatdata("AllSecPlay", 0f);
        SetupFloatdata("MaxSecPlay", 0f);
        SetupFloatdata("MaxDmgDeal", 0f);
        SetupFloatdata("Match", 0f);
        AllSecPlay = getallTimeplay();
        MaxSecPlay = getMaxTimeplay();
        MaxDmgDeal = getMaxDmgDeal();
        Match = getMatch();

    }




    public void ResetData()
    {
        PlayerPrefs.DeleteAll();
     
    }



    public void Setupdata(string name,float defaultvalue)
    {
        if (PlayerPrefs.GetString(name) == null) PlayerPrefs.SetString(name, defaultvalue.ToString());
        else PlayerPrefs.SetString(name, PlayerPrefs.GetString(name));

    }

    public void SetupIntdata(string name, int defaultvalue)
    {
        if (PlayerPrefs.GetInt(name) == 0) PlayerPrefs.SetInt(name,defaultvalue);
        else PlayerPrefs.SetInt(name, PlayerPrefs.GetInt(name));

    }

    public void SetupFloatdata(string name, float defaultvalue)
    {
        if (PlayerPrefs.GetFloat(name) == 0)
        {
            PlayerPrefs.SetFloat(name, defaultvalue);
             Debug.Log("null" + PlayerPrefs.GetFloat(name));
        }
        else
        {
            PlayerPrefs.SetFloat(name, PlayerPrefs.GetFloat(name));
             Debug.Log("not null"+ PlayerPrefs.GetFloat(name));
        }

    }

    public void Setupstringdata(string name, string defaultvalue)
    {
        if (PlayerPrefs.GetString(name) =="")
        {
            PlayerPrefs.SetString(name, defaultvalue);
        }
        else
        {
            PlayerPrefs.SetString(name, PlayerPrefs.GetString(name));
        }

    }



    public void setIndexPlayer(int value)
    {
        IndexPlayer = value;
        PlayerPrefs.SetString("IndexPlayer", value.ToString());
    
    }

    public int getIndexplayer()
    {
        IndexPlayer = int.Parse((PlayerPrefs.GetString("IndexPlayer"))); 
        int a = IndexPlayer;
      
        return a;
       
    }

    public void setIndexPlayer2(int value)
    {
        IndexPlayer = value;
        PlayerPrefs.SetInt("IndexPlayer", value);
  
    }

    public int getIndexplayer2()
    {
        IndexPlayer = PlayerPrefs.GetInt("IndexPlayer"); 
        int a = IndexPlayer;
       
        return a;

    }

    public void setIndexWeapon(int value)
    {
        IndexWeapon = value;
        PlayerPrefs.SetString("IndexWeapon", value.ToString());
    }

    public int getIndexweapon()
    {
        IndexWeapon = int.Parse(PlayerPrefs.GetString("IndexWeapon"));
        int a = IndexWeapon;
        return a;
    }



    public void setIndexWeapon2(int value)
    {
        IndexWeapon = value;
        PlayerPrefs.SetInt("IndexWeapon", value);
    }

    public int getIndexweapon2()
    {
        IndexWeapon = (PlayerPrefs.GetInt("IndexWeapon"));
        int a = IndexWeapon;
        return a;
    }



    public void setIndexMap(int value)
    {
        IndexMap = value;
        PlayerPrefs.SetString("IndexMap", value.ToString());
    }

    public int getIndexMap()
    {
        IndexMap = int.Parse(PlayerPrefs.GetString("IndexMap"));
        int a = IndexMap;
        return a;
    }


    public void setIndexMap2(int value)
    {
        IndexMap = value;
        PlayerPrefs.SetInt("IndexMap", value);
    }

    public int getIndexMap2()
    {
        IndexMap = PlayerPrefs.GetInt("IndexMap");
        int a = IndexMap;
        return a;
    }



    public float getMoney()
    {
        Money = PlayerPrefs.GetFloat("Money");
        float a = Money;

        return a;

    }
    public void setMoney(float value)
    {
        Money += value;
        PlayerPrefs.SetFloat("Money",Money);
      //  Debug.Log(PlayerPrefs.GetFloat("Money"));
    }

    


    public string getnameplayer()
    {
        Nameplayer = PlayerPrefs.GetString("Nameplayer");
        string a = Nameplayer;

        return a;

    }
    public void setnameplayer(string value)
    {
        Nameplayer =value;
        PlayerPrefs.SetString("Nameplayer",value);
    }


    public float getPrize()
    {
        Prize = PlayerPrefs.GetFloat("Prize");
        float a = Prize;
        return a;
    }
    public void setPrize(float value)
    {
        Prize += value;
        PlayerPrefs.SetFloat("Prize", Prize);
        Debug.Log(PlayerPrefs.GetFloat("Prize"));
    }


    public void setIndexava(int value)
    {
        Indexavacustom = value;
        PlayerPrefs.SetInt("Indexavacustom", value);
    }

    public int getIndexava()
    {
        Indexavacustom = PlayerPrefs.GetInt("Indexavacustom");
        int a = Indexavacustom;
        return a;
    }



    public float getMusic()
    {
        Music = PlayerPrefs.GetFloat("Music");
        float a = Music;
        return a;
    }
    public void setMusic(float value)
    {
        Music = value;
        PlayerPrefs.SetFloat("Music", Music);
        Debug.Log(PlayerPrefs.GetFloat("Music"));
    }

    public float getSound()
    {
        Sound = PlayerPrefs.GetFloat("Sound");
        float a = Sound;
        return a;
    }
    public void setSound(float value)
    {
        Sound = value;
        PlayerPrefs.SetFloat("Sound", Sound);
        Debug.Log(PlayerPrefs.GetFloat("Sound"));
    }


    public float getallTimeplay()
    {
        AllSecPlay = PlayerPrefs.GetFloat("AllSecPlay");
        float a = AllSecPlay;
        return a;
    }
    public void setalltimeplay(float value)
    {
        
            AllSecPlay += value;
            PlayerPrefs.SetFloat("AllSecPlay", AllSecPlay);
            Debug.Log(PlayerPrefs.GetFloat("AllSecPlay"));
        
    }


    public float getMaxTimeplay()
    {
        MaxSecPlay = PlayerPrefs.GetFloat("MaxSecPlay");
        float a = MaxSecPlay;
        return a;
    }
    public void setMaxtimeplay(float value)
    {
        if (value >= MaxSecPlay)
        {
            MaxSecPlay = value;
            PlayerPrefs.SetFloat("MaxSecPlay", MaxSecPlay);
            Debug.Log(PlayerPrefs.GetFloat("MaxSecPlay"));
        }
    }

    public float getMatch()
    {
        Match = PlayerPrefs.GetFloat("Match");
        float a = Match;
        return a;
    }
    public void setMatch(float value)
    {
        Match += value;
        PlayerPrefs.SetFloat("Match", Match);
        Debug.Log(PlayerPrefs.GetFloat("Match"));
    }
    public float getMaxDmgDeal()
    {
        MaxDmgDeal = PlayerPrefs.GetFloat("MaxDmgDeal");
        float a = MaxDmgDeal;
        return a;
    }
    public void setMaxDmgDeal(float value)
    {
        if (value >= MaxDmgDeal)
        {
            MaxDmgDeal = value;
            PlayerPrefs.SetFloat("MaxDmgDeal", MaxDmgDeal);
            Debug.Log(PlayerPrefs.GetFloat("MaxDmgDeal"));
        }
    }








    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
