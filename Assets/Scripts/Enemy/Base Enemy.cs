using NUnit.Framework;
using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public int damage = 1;                              //playerhearthÇ∆ëÂëÃìØÇ∂
    public int maxHealth = 3;
    public int currentHealth;

    public SpriteRenderer enemyRenderer;
    
    public Color originalColor;
    public float respawnTime = 5f;
    public bool isEnemyBoss;

    public GameObject bossDoor;
    

    

    public List<LootItem> lootTable;

    protected  void Start()                     
    {
        currentHealth = maxHealth;
        enemyRenderer = GetComponent<SpriteRenderer>();
        originalColor = enemyRenderer.color ;
        
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if(currentHealth <= 0 && isEnemyBoss)
        {
            
            BossDie();     //Ç±Ç§ï™ÇØÇ»Ç¢Ç∆É{ÉCÉXÇ™Ç»Ç≠Ç»Ç¡ÇΩÇÁëºÇÃìGÇ∆ìØÇ∂Ç≠ÇTïbå„Ç…åªÇÍÇƒÇ≠ÇÈÇ©ÇÁ
           
        }
        else if (currentHealth <= 0 && !isEnemyBoss)
        {
            Die();
        }
        StartCoroutine(MakeEnemyInvulnerable());
    }

    IEnumerator MakeEnemyInvulnerable()
    {
       

        //0.2s invi
        enemyRenderer.color = new Color(255, 255, 255, 0);Å@//StructÇ»ÇÃÇ≈newÇ≈Ç©Ç≠
        yield return new WaitForSeconds(0.2f);

        //0.2s appear
        enemyRenderer.color = originalColor;
       

        
    }
    public void DropLoot()
    {
        float randomChance=Random.Range(0f,100f);
       // Debug.Log($"Random chance number is{randomChance}");

        foreach (LootItem lootItem in lootTable)    // varÇ™autoÉçÇ◊
        {
            if (randomChance < lootItem.dropChance)
            {
                Instantiate(lootItem.itemPrefab, transform.position,Quaternion.identity);
                //Debug.Log($"Player gets the{lootItem.itemPrefab.name}!");
                break;
            }
        }
    }

    public void Die()
    {
        DropLoot();

        SetEnemyActive(false);
        StartCoroutine(RespawnRoutine());

        //enemy.SetActive(false);  //Ç±Ç§èëÇ≠Ç∆Å@ÇPÇOÇXçsñ⁄Ç÷Ç¢ÇØÇ»Ç≠Ç»ÇÈ

    }

    private void SetEnemyActive(bool active)
    {
        GetComponent<SpriteRenderer>().enabled = active;
        GetComponent<Collider2D>().enabled = active;
      Å@GetComponent<Rigidbody2D>().simulated = active;
        var childColliders= GetComponentsInChildren<Collider2D>();
        foreach(var col in childColliders)col.enabled = active;
    }

    public void BossDie()
    {
        DropLoot();
        Destroy(gameObject);

        //DoorScript door = GameObject.FindWithTag("Door1").GetComponent<DoorScript>();
        //door.DoorClosed();

        Destroy(bossDoor);
    }

    IEnumerator RespawnRoutine()
    {
        

        yield return new WaitForSeconds(respawnTime);

        currentHealth = maxHealth;
        SetEnemyActive(true);
        
        //enemyCollider.enabled=true;
        //enemyRenderer.enabled=true;
        //GetComponentInChildren<Collider2D>().enabled = true;


    }
}
