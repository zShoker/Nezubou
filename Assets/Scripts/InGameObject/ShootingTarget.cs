using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShootingTarget : MonoBehaviour
{
    public SurpriseSpring surSpring;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.CompareTag("Bullet"))　　//弾だったら
        {
            //Debug.Log("collider hit");
            //SurpriseSpring spring = GetComponent<SurpriseSpring>();
            //surSpring.ColliderOn(true);
            StartCoroutine(ColliderSwitch());
        }
    }

    IEnumerator ColliderSwitch()                //Colliderを開けて１秒後に閉める
    {
        surSpring.ColliderOn(true);             //SurpriseSpring スクリプトを院スぺで取得してあるので
        yield return new WaitForSeconds(1);
        surSpring.ColliderOn(false);
    }
}
