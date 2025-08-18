using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Newsmanager : MonoBehaviour
{
    // Start is called before the first frame update

    public List<Image> listimg = new List<Image>();

    public List<Sprite> listSprite = new List<Sprite>();

    void Start()
    {
        SetNEW();
    }  

    public void SetNEW()
    {   
        for(int i=0;i<listimg.Count;i++)
        {

            var ran = Random.Range(0, listSprite.Count);

            listimg[i].sprite = listSprite[Mathf.RoundToInt(ran)];
            listSprite.RemoveAt(ran);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
