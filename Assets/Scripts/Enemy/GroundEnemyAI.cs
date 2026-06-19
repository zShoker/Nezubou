using System.Collections;
using UnityEditor;
using UnityEngine;

public class GroundEnemyAI : BaseEnemyAI
{
    [Header("Jumping")]
    public float jumpForce = 10f;
    public float jumpCooldown = 3f;   //何秒ごとに一回ジャンプ
    public float jumpThreshold = 0.5f;　//高さ

    [Header("GroundCheck")]
    public Transform groundCheck;       //playerの時と同じ　overlapBox を使うため
    public Vector2 groundCheckSize;
    public LayerMask groundLayer;

    public bool CanJump = true;

    public override void Move(Vector2 direction)　//継承されてますのでovverrideでかく
    {
        rb.gravityScale = 2;
        float targetVelocityX=direction.x*speed*100*Time.deltaTime;
        float smoothVelocityX = Mathf.Lerp(rb.linearVelocityX,targetVelocityX,0.1f);                 //スムーズに動いてほしくてLerp を使う
                                                                                                     //speed が小さければ小さいほどもっと早くいく
        rb.linearVelocity = new Vector2(smoothVelocityX, rb.linearVelocity.y);

        Jump();

        Flip(direction);

    }                                                                               

    public void Jump()
    {
        if(CanJump && isGrounded())　//ジャンプ可能で 地面に接してるならば
        {
            float yDiff= path.vectorPath[currentWayPoint].y-transform.position.y;  //(target waypoint)行く先と今いる場所どのくらい遠いか
            //Debug.Log("yDiff" + yDiff);
            if (yDiff > jumpThreshold)                                             
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);    //ジャンプ

                StartCoroutine(JumpCooldown());            //度々ジャンプしないように  
            }

            
        }
    }

    public bool isGrounded()　//Overlapboxで地面に接してるかどうか確認する
    {
        return Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0, groundLayer);  //ground layerに接する場合、return true
    }

    IEnumerator JumpCooldown()
    {
        CanJump = false;
       // Debug.Log("wait 3 Seconds");
        yield return new WaitForSeconds(jumpCooldown);
       // Debug.Log("cooldown has been restored");
        CanJump = true;
    }

    public void Flip(Vector2 direction)
    {
        if (direction.x < -0.1 && isFacingRight || direction.x > 0.1 && !isFacingRight)
        {
            isFacingRight = !isFacingRight;
            Vector2 ls = transform.localScale;
            ls.x *= -1;
            transform.localScale = ls;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color= Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);
    }
}
