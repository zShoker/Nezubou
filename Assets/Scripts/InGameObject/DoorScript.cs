using System.Collections;
using UnityEditor;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
   //ボイスの部屋で    playerが死んだらドアが閉ったままでまた入れなくなるのでタイマーを入れて数秒後にドアが自動的に開くようにこう書きました。
  
    public Vector2 colliderSize;

    public GameObject bossDoor;
    public bool isBossRoomActive = false;  
    public int doorOpenTimer = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    IEnumerator OpentheDoor()
    {
        yield return new WaitForSeconds(doorOpenTimer);
        if (bossDoor != null)
        {
            bossDoor.SetActive(false);
        }
        isBossRoomActive = false;
        
    }

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isBossRoomActive)
        {

            isBossRoomActive = true;
            if (bossDoor != null)
            {
                bossDoor.SetActive(true);
            }
            

            StartCoroutine(OpentheDoor());
        }
    }

    

    public void OnDrawGizmos()                 //collider範囲を見たくて
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position,colliderSize);
    }


}
