using Unity.Hierarchy;
using UnityEngine;

public class Traps : MonoBehaviour
{
    public float bounceForce = 10.0f;
    public int damage = 0;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }
    public void OnCollisionEnter2D(Collision2D collision) //playerhealthscriptの中にもcollider書いてある
    {                                           //OnTriggerで書いてあるので同時にはダメなみたい
        if (collision.gameObject.CompareTag("Player"))　//当たるobjがplayerだったら
        {

            HandlePlayerBounce(collision.gameObject);
        }

    }

    

    public void HandlePlayerBounce(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();　//playerのrigidbodyを取得

        if(rb)　
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x,0f);
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);  //上方向へ
        }
    }
}
