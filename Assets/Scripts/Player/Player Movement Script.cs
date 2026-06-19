using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class PlayerMovementScript : MonoBehaviour
{
    [SerializeField] float playerMoveSpeed=10.0f;
    public float playerSpeedMultiplier = 1f;
    public float horizontalMovement;
    public bool isFacingRight = true;
    
    public bool isOnPlatform=false;

    public float jumpForce=12.0f;
    public int totalJump = 1;
    public int remainingJump;
    public bool doubleJumpUnlock = false;


    public float dashSpeed = 10f;
    public float dashDuration=0.1f;
    public float dashCooldown = 5f;
    public bool isDashing=false;
    public bool canDash=true;
    public bool dashUnlock = false;
    public Slider dashBar;


    public bool isGrounded;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public Vector2 groundSize;

    public bool isWallSliding;
    public float wallSlidingSpeed=1f;

    public bool isWallJumping;
    public Vector2 wallJumpForce = new Vector2(5,10);
    public float wallJumpTime = 0.5f;
    public float wallJumpTimer;
    public float wallJumpDirection;


    public Transform wallCheck;
    public LayerMask wallLayer;
    public Vector2 wallSize;

    public float baseGravity = 2.0f;
    public float maxFallSpeed = 18f;
    public float fallSpeedMultipler = 2f;

    float currentMagnitude;


    

    TrailRenderer trailRenderer;

    Rigidbody2D rb;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb=GetComponent<Rigidbody2D>();
        anim=GetComponent<Animator>();
        trailRenderer=GetComponent<TrailRenderer>();
        SpeedBoostItem.onSpeedBoostItemCollect += BoostPlayerSpeed;  //Eventから値が送ってもらったらその値をBoostPlayerSpeed関数の中へ送る
       DoubleJumpUnlockItem.doubleJumpItemCollect += DoubleJumpUnlock;
        DashUnlockItem.dashItemCollect += DashUnlock;
        

    }

    // Update is called once per frame
    void Update()
    {
        currentMagnitude = rb.linearVelocity.magnitude;

        //if(currentMagnitude<0.01f)
        //{
        //    anim.SetFloat("magnitude", 0f);
        //}
        //else
        //{
        //    anim.SetFloat("magnitude", currentMagnitude);
        //}


            //anim.SetFloat("magnitude", Mathf.Abs(rb.linearVelocity.x));
            anim.SetFloat("magnitude", rb.linearVelocity.magnitude);　//プレイヤー移動アニメーション
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
       // Debug.Log("Current Y Velocity;" + rb.linearVelocity.y);//落ちる　アニメーション
        anim.SetBool("isWallSliding", isWallSliding);       //wallslide アニメーション

        if (isDashing) return;
        
            GroundChecker();
            ProcessGravity();
            ProcessWallSlide();
            ProcessWallJump();

            if (!isWallJumping)
            {
                MovePlayer();     //入れないと　x軸は間違ってしまう
                PlayerFlip();

            }
        
    }


    private void OnCollisionStay2D(Collision2D collision)       //playerと接する間
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)       //playerと接する間
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = false;
        }
    }

    public void ProcessGravity()　　　　　　　　　　　　　　　　//落下時に重みを出したので
    {
        if(rb.linearVelocity.y<0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultipler;            //maxFallSpeed(po kyee lay po myn myn kya ly)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(-maxFallSpeed, rb.linearVelocity.y));//minus 入れないとプレイヤーが飛び続ける
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }
    public void MovePlayer()
    {
        rb.linearVelocity = new Vector2(horizontalMovement*playerSpeedMultiplier * playerMoveSpeed,rb.linearVelocity.y);   //playerSpeedMultiplierってItemscriptのため
    }

    public void GroundChecker()
    {
        if (Physics2D.OverlapBox(groundCheck.position, groundSize, 0, groundLayer))
        {
            isGrounded = true;                  //地面に付いてる状態
            remainingJump = totalJump;          //ジャンプできるカウントを代入
        }
        else
        {
           isGrounded = false;
        }
    }

    public bool WallChecker()
    {
        return Physics2D.OverlapBox(wallCheck.position, wallSize, 0, wallLayer);
        //2つのcolliderが重なってる場合、return true
    }

    public void ProcessWallSlide()
    {
        if(!isGrounded && horizontalMovement!=0 && WallChecker())
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(-wallSlidingSpeed, rb.linearVelocity.y));
        }
        else
        {
            isWallSliding = false;
        }
    }

    public void ProcessWallJump()
    {
        if (isWallSliding)
        {   
            //isWallJumping = true;　//まだジャンプできる
            wallJumpDirection = -transform.localScale.x;
            wallJumpTimer = wallJumpTime;　//isWallSliding がtrueならまだ時間もらう
            CancelInvoke("CancelWallJump");　//このプロセスが続いてる限りCancelWallJump関数が入らないように
        }
        else
        {
            wallJumpTimer -= Time.deltaTime;
            if (wallJumpTimer <= 0 && isGrounded)
            {
                wallJumpTimer = -1f;
                isWallJumping = false;           //wallJump した後でエラーが発生して動けなくなるので　
            }
        }
    }
    public void CancelWallJump()
    {
        isWallJumping = false;
    }

    

    public void PlayerFlip()
    {
        if(isFacingRight == true && horizontalMovement < 0 || isFacingRight == false && horizontalMovement > 0)
        {
            isFacingRight = !isFacingRight;    //false
            Vector3 ls=transform.localScale;    //value1 を取得
            ls.x *= -1;                         
            transform.localScale = ls;          //valueを戻す

        }
    }
    public void Move(InputAction.CallbackContext context)   //inputSystemから受け取った値をcontextに入れる
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)   //inputSystemから受け取った値をcontextに入れる
    {
        // // if (remainingJump > 0) {
        //  if (context.performed && isGrounded)           //ボタンを長く押せば
        //  {
        //      rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        //  }
        //  if (context.canceled && rb.linearVelocity.y > 0)//一秒暗いだけ押せば
        //  {
        //      rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        //  }
        //      //remainingJump--;
        ////  }
        ///
        if (remainingJump > 0)
        {
            if (context.performed)                         //ボタンを長く押せば
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                remainingJump--;

                anim.SetTrigger("jump");　　//ジャンプアニメーション
            }
            else if(context.canceled)                      //一瞬だけ押せば
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                remainingJump--;
                anim.SetTrigger("jump");　　//ジャンプアニメーション

            }
        }

        if(context.performed && wallJumpTimer>0)
        {
            wallJumpTimer = 0f;
            isWallJumping =true;        //まだジャンプできるように

            rb.linearVelocity = new Vector2(wallJumpForce.x*wallJumpDirection, wallJumpForce.y);  //Vector x,y のvalue入れる
                                                                                                  //wallJumpDirectionで掛けないとエラーになってしまう
            anim.SetTrigger("jump");    //ジャンプアニメーション

            //Force Flip
            if (wallJumpDirection != transform.localScale.x)
            {
                
       
                    isFacingRight = !isFacingRight;    //false
                    Vector3 ls = transform.localScale;    //value1 を取得
                    ls.x *= -1;
                    transform.localScale = ls;          //valueを戻す

                
            }

            //Cancel WallJump
            Invoke(nameof(CancelWallJump),wallJumpTime+0.1f); //2秒くらい立ったらもうジャンプできなくなる
        }

    }

    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed && canDash && dashUnlock)
        {
            AudioManager.instance.PlaySFX("Dash");
            StartCoroutine(PlayerDash());
        }
    }

    IEnumerator PlayerDash()
    {   
        isDashing = true;               //ダッシュ中
        canDash = false;                //度々ダッシュしてしまう
        dashBar.value= 0f;              //dashBarUI のvalue

        
        float dashDirection = isFacingRight ? 1 : -1;   //　1カー1を条件式で得て  
        trailRenderer.emitting = true;  //active
        Physics2D.IgnoreLayerCollision(8, 9, true);　//layercollision

        rb.linearVelocity = new Vector2(dashDirection*dashSpeed,rb.linearVelocity.y);　//この行で代入する
       
        yield return new WaitForSeconds(dashDuration);

        trailRenderer.emitting = false;//
        isDashing = false;
        Physics2D.IgnoreLayerCollision(8, 9, false);  //layercollionを無視

        rb.linearVelocity=new Vector2(0,rb.linearVelocity.y); //dashを止めるため

        float localtimer = 0f;
        while (localtimer < dashCooldown)               
        {
            localtimer += Time.deltaTime;
            dashBar.value = localtimer / dashCooldown;//UIsliderでdashできる時間の表示
            yield return null;
        }
        
        dashBar.value = 1f;
        canDash = true;
    }

    public void DropDown(InputAction.CallbackContext context)
    {
        if(context.performed && isOnPlatform)
        {
            StartCoroutine(DropPlayer());
        }
    }

    IEnumerator DropPlayer()
    {
        gameObject.GetComponent<BoxCollider2D>().enabled = false; //Colliderを無効
        yield return new WaitForSeconds(0.5f);
        gameObject.GetComponent<BoxCollider2D>().enabled = true;　//

    }

    public void  BoostPlayerSpeed(float SpeedMultiplier,float speedBoostTimer)
    {
        StartCoroutine(BoostSpeedTimer(SpeedMultiplier, speedBoostTimer));
    }

    IEnumerator BoostSpeedTimer(float SpeedMultiplier, float speedBoostTimer)
    {
        playerSpeedMultiplier = SpeedMultiplier; //SpeedBoostItemScriptのeventから1.5というvalueをもらう

        if (trailRenderer != null)
        {
            trailRenderer.emitting = true;
            yield return new WaitForSeconds(speedBoostTimer);
            trailRenderer.emitting = false;
        }
        playerSpeedMultiplier = 1f;
    }

    public void DoubleJumpUnlock(int count)  //2という値が入ってくる　//doubleJumpUnlockItemというスクリプトから送ってもらう
    {
        totalJump *= count;                 //1*2=2; //2回ジャンプできようになる
        AudioManager.instance.PlaySFX("AbilityCollect");
    }

    public void DashUnlock(bool active)
    {
        dashUnlock = active;
        AudioManager.instance.PlaySFX("AbilityCollect");

    }





    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(groundCheck.position, groundSize);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(wallCheck.position, wallSize);
    }
}
