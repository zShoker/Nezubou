using UnityEngine;
using UnityEngine.UIElements;

public class Bullet : MonoBehaviour
{
    public int damage = 1;
    public GameObject afterVFX;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if(rb.linearVelocity!=Vector2.zero)
        {
            float angle= Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;  

            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);    //gameObject を打つとき前にむいてほしくて
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        BaseEnemy enemy = collision.gameObject.GetComponent<BaseEnemy>();//BaseEnemy scriptを取得

        if (enemy)　　　//敵だったら
        {
            enemy.TakeDamage(damage);　//BaseEnemyスクリプトの中にある関数を呼び出す

            if (afterVFX != null)
                Instantiate(afterVFX, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }

        //これじゃなかったら　prefab出して
        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Confiner") && !collision.gameObject.CompareTag("Item") && !collision.gameObject.CompareTag("Door1")　&& !collision.gameObject.CompareTag("Lemon") && !collision.gameObject.CompareTag("Flag"))
        {
            if (afterVFX != null)
                Instantiate(afterVFX, transform.position, Quaternion.identity);

            Destroy(gameObject);


        }




    }
}
