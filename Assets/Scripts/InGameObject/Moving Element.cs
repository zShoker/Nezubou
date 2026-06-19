
using UnityEngine;

public class MovingElement : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 5;
    public Vector3 nextPosition;

    public bool isPlatform;             //platformだったら乗れる
    public bool isCharacter;            //enemyCharacterだったら　Flip
    public bool isTrap;                 //trapだったらダメージを与える

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextPosition=pointA.position;    //ゲームが始まったらpointAに移動
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, Time.deltaTime * moveSpeed);　//nextPosまで移動する

        if (transform.position == nextPosition)                                                   //nextPosに付いたら　つまりpointAに着いたら
        {
            if (transform.position == pointA.position)
            {
                nextPosition = pointB.position;
                if(isCharacter)
                {
                    Flip();
                }
            }
            else
            {
                nextPosition = pointA.position;
                if (isCharacter)
                {
                    Flip();
                }
            }

            // nextPosition = (nextPosition == pointA.position) ? pointB.position : pointA.position; //ternary operator
            //()でConditionを確かめて次のポイントに移動　Trueなら前にあるpointB.position Falseなら後ろにあるpointA.

        }
    }
    public void Flip()
    {
        Vector3 ls = transform.localScale;
        ls.x *= -1;
        transform.localScale = ls;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(isPlatform && collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);                   //playerをplatformのchildren にする
        }

        if(isTrap && collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            health.TakeDamage(1);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (isPlatform && collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);                        //これ書かないとplayerがずっとplatformのchildrenになってしまう
        }
    }
   
}
