using UnityEngine;

public class EnemyHeadPlatform : MonoBehaviour
{
    public Transform HeadPCheck;
    //public LayerMask groundLayer;
    public Vector2 HeadPSize;
    public float bounceForce = 10.0f;

   
    public int damage = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(HeadPCheck.position, HeadPSize);
    }

    public void OnCollisionEnter2D(Collision2D collision) //playerhealthscript‚Ì’†‚É‚àcollider‘‚¢‚Ä‚ ‚é
    {                                           //OnTrigger‚Å‘‚¢‚Ä‚ ‚é‚Ì‚Å“¯‚É‚Íƒ_ƒ‚È‚İ‚½‚¢
        if (collision.gameObject.CompareTag("Player"))
        {
            HandlePlayerBounce(collision.gameObject);
        }

       // enemy = gameObject.GetComponent<BaseEnemy>();
       BaseEnemy enemy= GetComponentInParent<BaseEnemy>();
        enemy.TakeDamage(damage);

        //GetComponent<Collider2D>().enabled = false;
    }

    public void HandlePlayerBounce(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);  //ã•ûŒü‚Ö
        }
    }
}
