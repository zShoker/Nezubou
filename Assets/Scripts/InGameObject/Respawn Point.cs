using System.Collections;
using UnityEngine;

public class RespawnPoint : MonoBehaviour
{


    public Vector2 respawnPoint;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        respawnPoint = transform.position;
        anim = GetComponent<Animator>();
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player")) //playerÇ∆ê⁄Ç∑ÇÈÇ∆
        {
            //Flag Animation
            anim.SetTrigger("FlagAppear");     //checkPoint Flag animation

            
        }
    }

    
}
