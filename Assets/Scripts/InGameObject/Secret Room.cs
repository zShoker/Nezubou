using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SecretRoom : MonoBehaviour
{
    public Tilemap hiddenTileMap;
    public float targetAlpha = 0f;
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
        if(collision.CompareTag("Player"))
        {
            if (hiddenTileMap != null)
            {
                SetTilemapAlpha(targetAlpha);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
            if (collision.CompareTag("Player"))
            {
            if (hiddenTileMap != null)
            {
                SetTilemapAlpha(1f);
            }
            }
    }

    private void SetTilemapAlpha(float alpha)
    {
        Color color =hiddenTileMap.color;
        color.a= alpha;
        hiddenTileMap.color = color;  
    }
}
