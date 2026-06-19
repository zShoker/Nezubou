using UnityEngine;
using UnityEngine.UIElements;

public class InfinityPallet : MonoBehaviour
{
    public float scrollSpeed = 5f;
    public float tilemapWidth = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        if(transform.position.x<= -tilemapWidth)
        {
            Vector3 resetPosition=new Vector3 (tilemapWidth,transform.position.y,transform.position.z);
            transform.position += resetPosition;
        }
    }
}
