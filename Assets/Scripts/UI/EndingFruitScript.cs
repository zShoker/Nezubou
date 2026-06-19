using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class EndingFruitScript : MonoBehaviour
{
    public float timer = 0;
   public  float spawninterval1 = 0.1f;
    int screen_left = 0;
    int screen_right = 2;
    int screen_top = 7;

    public GameObject fruitPrefab;
    public GameObject trophyPrefab;
    public GameObject abilityPrefab;

    public int spawnCount1 = 0;
    public int maxSpawn1 = 15;

    public int spawnCount2 = 0;
    public int hiddenScore=0;

    public int spawnCount3 = 0;
    public int maxSpawn3 = 2;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hiddenScore = PlayerPrefs.GetInt("trophy", 0);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 spawnPos;
        int xRandom = Random.Range(screen_left, screen_right);
        spawnPos = new Vector3(xRandom, screen_top, 0);
        timer += Time.deltaTime;

        if (spawnCount1 <= maxSpawn1)
        { 
          if (timer > spawninterval1)
          {
            
           
            GameObject appear = Instantiate(fruitPrefab);
            appear.transform.position = spawnPos;
            
                
            timer = 0f;
            spawnCount1++;

          }
            
        }
        if (spawnCount2 < hiddenScore)
        {
            if (timer > spawninterval1)
            {


                GameObject appear = Instantiate(trophyPrefab);
                appear.transform.position = spawnPos;


                timer = 0f;
                spawnCount2++;

            }

        }
        if (spawnCount3 < maxSpawn3)
        {
            if (timer > spawninterval1)
            {


                GameObject appear = Instantiate(abilityPrefab);
                appear.transform.position = spawnPos;


                timer = 0f;
                spawnCount3++;

            }

        }

    }
}
