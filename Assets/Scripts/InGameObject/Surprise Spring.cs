using UnityEngine;

public class SurpriseSpring : MonoBehaviour
{
   
    public float bounceForce = 10f;
    public Collider2D springCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        // springCollider = GetComponent<Collider2D>();
        ColliderOn(false);
    }
    public void OnCollisionEnter2D(Collision2D collision) //playerhealthscriptの中にもcollider書いてある
    {                                           //OnTriggerで書いてあるので同時にはダメなみたい
        if (collision.gameObject.CompareTag("Player"))
        {
            HandlePlayerBounce(collision.gameObject);
        }
    }

    public void HandlePlayerBounce(GameObject player)　//当たったgameobjがプレイヤーだったら
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();　//playerのrigidbody を取得して

        if (rb)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);  //上方向へ
        }
    }

    public void ColliderOn(bool active)　　　//Colliderスイッチ
    {
        springCollider = GetComponent<Collider2D>();
       springCollider.enabled = active;
    }

   

}
