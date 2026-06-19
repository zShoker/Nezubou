using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 10;
    Rigidbody2D rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))　　//マウスのleft clickを押せば
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        Vector3 mousePosition=Camera.main.ScreenToWorldPoint(Input.mousePosition); //mouse dir 取得
        Vector3 shootDirection = (mousePosition-transform.position).normalized;   //dir=target-origin
                                                                                  //normalized -> -1_1
        
       

        GameObject bullet =Instantiate(bulletPrefab,transform.position,Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity= new Vector2(shootDirection.x,shootDirection.y)*bulletSpeed;
        Destroy(bullet,3);

    }
}
