using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerDeadandRespawn : MonoBehaviour
{
    public Vector2 lastCheckPointPos;

   

    //public PlayerMovementScript player;
    public GameObject player;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        // player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovementScript>();　//script 取得
        player = GameObject.FindGameObjectWithTag("Player");
        anim =player.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void PlayerRespawn()
    {
        //Debug.Log("よびだされた！");　　　//チェック
        StartCoroutine(RespawnPlayer());



    }

    IEnumerator RespawnPlayer()
    {
        player.GetComponent<PlayerMovementScript>().enabled = false;  //dead animationの前に　Playerを動けなくなってほしい
        player.GetComponent<PlayerCombat>().enabled = false;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        anim.SetTrigger("dead");
        yield return new WaitForSeconds(3);
        RespawnPlayer(false);            //関数を呼び出す
        yield return new WaitForSeconds(1);//2秒　待ち
        RespawnPlayer(true);             //関数を呼び出す
        AudioManager.instance.PlaySFX("CheckPoint");
        transform.position = lastCheckPointPos;
        
        anim.Rebind();                   //最初からスタート
        anim.Update(0f);
    }

    public void RespawnPlayer(bool active)　　　　//trueとfalseでplayerが亡くなったようにする
    {
        player.GetComponent<SpriteRenderer>().enabled = active;
        player.GetComponent<BoxCollider2D>().enabled = active;
        player.GetComponent<Rigidbody2D>().simulated=active;
        PlayerGravity(active);                   //playerが死んだら上の行でcolliderをoffしたので地面を通して落ちたので　
        player.GetComponent<PlayerMovementScript>().enabled = true;
        player.GetComponent<PlayerCombat>().enabled = true;



    }

    public void  PlayerGravity(bool active)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (active==false)
        {
            
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        else
        {
            rb.simulated = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Flag"))
        {
            lastCheckPointPos=collision.GetComponent<RespawnPoint>().respawnPoint;　//接したゲームオブジェクトのrespawnPointを取得
        }
    }
}
