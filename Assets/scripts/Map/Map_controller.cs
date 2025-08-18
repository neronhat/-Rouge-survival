using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map_controller : MonoBehaviour
{
    // Start is called before the first frame update
    public Material m;
    public float sp;
    public float rate_sp;
    public Rigidbody2D rb;
    public List<Texture> listmap = new List<Texture>();
    void Start()
    {
        rb = FindObjectOfType<controller>().GetComponent<Rigidbody2D>();
        m.mainTexture = listmap[DataManager.instance.IndexMap];
    }

    // Update is called once per frame
    void Update()
    {
        
        this.transform.position = controller.controller_player.transform.position;
       sp += Time.deltaTime * rate_sp;
        m.SetTextureOffset("_MainTex", new Vector2(m.mainTextureOffset.x+rb.linearVelocity.x*rate_sp*Time.deltaTime, m.mainTextureOffset.y+ rb.linearVelocity.y*rate_sp*Time.deltaTime));
        
    }
}
