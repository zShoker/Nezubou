using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public HealthUI healthUI;
    public PlayerDeadandRespawn spawnPoint;
    public SpriteRenderer sr;
    public Color originalColor;

    bool isInvulnerable = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        healthUI.SetHealthUI(currentHealth);
        sr= GetComponent<SpriteRenderer>();
        originalColor = sr.color;

        HealthItem.OnHealthItemCollect+= HealPlayer;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)      
    {
        
        BaseEnemy enemy = collision.gameObject.GetComponent<BaseEnemy>();
        if(enemy　&& !isInvulnerable)       //これがはいってないと　enemyじゃない壁か地面に　接したら　NullReferenceException Error になりそう
        {
            TakeDamage(enemy.damage);     //damage のvalueはBaseEnemy Class からもらう
        }

        Traps trap = collision.gameObject.GetComponent<Traps>();
        if(trap && !isInvulnerable)
        {   
            if(trap.damage>0)
            { 
            TakeDamage(trap.damage);
            }
        }


    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthUI.UpdateHealthUI(currentHealth);

        StartCoroutine(MakePlayerInvulnerable());

        if (currentHealth <= 0)
        {
            AudioManager.instance.PlaySFX("Faint");

            spawnPoint.PlayerRespawn();            //PlayerDeadandRespawnの中にある関数を呼び出す
            StartCoroutine(WaitFourSecondAndHeal());
        }
        

    }
    IEnumerator WaitFourSecondAndHeal()              //playerが亡くなってまた現れてくるタイミングと合わせてUIの表示をする
    {
        yield return new WaitForSeconds(4);
        currentHealth = maxHealth;
        healthUI.UpdateHealthUI(currentHealth);
    }
    public void HealPlayer(int healAmount)　//HealthItem Scriptから送ってもらった
    {
        AudioManager.instance.PlaySFX("CheckPoint");  //checkpointじゃなくて同じSFXを使ってます
        currentHealth += healAmount;　　　　//+1
        
        if (currentHealth > maxHealth)      
        {
            currentHealth= maxHealth;       
        }
        healthUI.UpdateHealthUI(currentHealth); //UI表示
       // healthUI.SetHealthUI(currentHealth);
    }

    IEnumerator MakePlayerInvulnerable()　　　　　//ダメージ当たったらぴかぴか
    {
        isInvulnerable = true;

        //0.2s invi
        sr.color = new Color(255, 255, 255, 0);　//Structなのでnewでかく
        yield return new WaitForSeconds(0.2f);

        //0.2s appear
        sr.color = originalColor;
        yield return new WaitForSeconds(0.2f);

        //0.2s invi
        sr.color = new Color(255, 255, 255, 0);　
        yield return new WaitForSeconds(0.2f);

        //0.2s appear
        sr.color = originalColor;
        yield return new WaitForSeconds(0.2f);

        //0.2s invi
        sr.color = new Color(255, 255, 255, 0);　
        yield return new WaitForSeconds(0.2f);

        //0.2s appear
        sr.color = originalColor;

        isInvulnerable = false;
    }
}
