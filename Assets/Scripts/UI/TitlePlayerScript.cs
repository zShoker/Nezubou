using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Processors;
using UnityEngine.UI;

public class TitlePlayerScript : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;
    public float jumpForce = 10f;
    public float WalkSpeed = 1.5f;
    bool isArrived = false;
    bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

       
    }

    // Update is called once per frame
    void Update()
    {
        if (!isArrived)
        {
            if (transform.position.x < -4.5f)
            {
                transform.Translate(Vector3.right * WalkSpeed * Time.deltaTime);
            }
            if (transform.position.x >= -4.5f)
            {
                Vector2 pos = transform.position;
                pos.x = -4.5f;
                transform.position = pos;
                isArrived = true;
            }
        }

        if (isDead)
        {
            transform.Translate(Vector3.left * WalkSpeed * Time.deltaTime);
        }

        ChangeAnimation();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isDead)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // public void OnButtonClick()
    //{
    //    isDead = true;
    //    anim.SetTrigger("Dead");
    //}

    public void ChangeAnimation()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isDead = true;
            AudioManager.instance.PlaySFX("Fall");
            anim.SetTrigger("Dead");
            StartCoroutine(GameSceneButton());
        }
    }

    IEnumerator GameSceneButton()
    {
        yield return new WaitForSeconds(2);
        GameManager.instance.LoadScene(1);
        

    }
}
