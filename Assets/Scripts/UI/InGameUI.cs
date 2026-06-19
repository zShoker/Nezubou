using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
    public int scoreAmount;
    public int hidScore;
    public int totalScoreAmount;
    public int totalLemon;
    //public Slider progressBar;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text hiddenScoreText;

    public float timer ;
    public int timerT=0;


    public GameObject inGamePanel;
    public GameObject pausePanel;
    public GameObject MissionPanel1;
    public GameObject MissionPanel2;

    public GameObject NoticePanel1;
    public GameObject NoticePanel2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.instance.OnGamePause();
        timer = 0;
        scoreAmount = 0;
        hidScore = 0;
        
        totalLemon = GameObject.FindGameObjectsWithTag("Lemon").Length;
        scoreText.text = ":" + (scoreAmount) + "/" + (totalLemon);
        //hiddenScoreText.text = ":" + (hidScore) + "/ ? ";
        ScoreItem.OnScoreItemCollect += ScoreText;
        HiddenItem.HiddenScoreItemCollect += HiddenScoreText;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        timerText.text = "Timer:" + (timer).ToString("F2");
        ShowGameWin();

        timerT = (int)(timer);
        PlayerPrefs.SetInt("timer", timerT);   //ï€ë∂ÇµÇƒÇÈ
        PlayerPrefs.SetInt("score", scoreAmount);//ï€ë∂ÇµÇƒÇÈ
        PlayerPrefs.SetInt("trophy", hidScore);
    }

    public void ShowGameWin()
    {
        if (scoreAmount >= totalLemon)
        {
           
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.GetComponent<PlayerMovementScript>().enabled = false;  //dead animationÇÃëOÇ…Å@PlayerÇìÆÇØÇ»Ç≠Ç»Ç¡ÇƒÇŸÇµÇ¢
                player.GetComponent<PlayerCombat>().enabled = false;
                player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                
                Animator playerAnim = player.GetComponent<Animator>();
                playerAnim.SetTrigger("Win");
            }
            StartCoroutine(GameWin());
        }
    }


    public void ScoreText(int score)
    {
        scoreAmount += score;
        AudioManager.instance.PlaySFX("FruitCollect");
        scoreText.text =  ":"+ (scoreAmount)+"/"+(totalLemon);
    }

    public void HiddenScoreText(int score)
    {
        hidScore += score;
        AudioManager.instance.PlaySFX("TrophyCollect");
        hiddenScoreText.text = ":" + (hidScore) + "/? ";
    }

    public void ShowGamePauseUI()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        inGamePanel.SetActive(false);
        pausePanel.SetActive(true);
        GameManager.instance.OnGamePause();

    }

    public void ShowGameResumeUI()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        pausePanel.SetActive(false);
        inGamePanel.SetActive(true);
        GameManager.instance.OnGameResume();
    }
    
    public void NoticeOff1()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        NoticePanel1.SetActive(false);
        inGamePanel.SetActive(true);
        GameManager.instance.OnGameResume();
    }

    public void NoticeOff2()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        NoticePanel2.SetActive(false);
        inGamePanel.SetActive(true);
        GameManager.instance.OnGameResume();
    }

    public void NextMissionUI()
   {
        AudioManager.instance.PlaySFX("ButtonPress");

        MissionPanel1.SetActive(false);
        MissionPanel2.SetActive(true);
   }

    public void BackMissionUI()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        MissionPanel2.SetActive(false);
        MissionPanel1.SetActive(true);
    }

    public void ShowInGamePanel()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        MissionPanel2.SetActive(false);
        inGamePanel.SetActive(true);
        GameManager.instance.OnGameResume();
    }

    public void MainMenuButton()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        GameManager.instance.LoadScene(0);
    }

    public void RestartButton()
    {
        AudioManager.instance.PlaySFX("ButtonPress");

        GameManager.instance.OnGameRestart();
    }

    IEnumerator GameWin()
    {
       
        yield return new WaitForSeconds(2);

        GameManager.instance.LoadScene(2);
    }
    

}
