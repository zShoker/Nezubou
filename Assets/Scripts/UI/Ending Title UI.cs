using TMPro;
using UnityEngine;


public class EndingTitleUI : MonoBehaviour
{
    public float timeCount;
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public TMP_Text hiddenScoreText;

    public int totalPlayedTimer;
    public int minute;
    public int second;

    public int score;
    public int hidScore;


   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeCount = 0f;
        totalPlayedTimer= PlayerPrefs.GetInt("timer", 0);   //保存してるデータを取得する
        score = PlayerPrefs.GetInt("score", 0);    //保存してるデータを取得する
        hidScore= PlayerPrefs.GetInt("trophy", 0);

        minute =(int)(totalPlayedTimer / 60f);
        second = (int)(totalPlayedTimer % 60f);

        AudioManager.instance.PlaySFX("GameWin");
    }

    // Update is called once per frame
    void Update()
    {
        timeCount += Time.deltaTime;

        if (timeCount >= 2) { TimerScore(); }
        if (timeCount >= 3) { TotalScore(); }
        if(timeCount >= 4) { TotalHiddenScore(); }
    }
    public void TimerScore()
    {
        timerText.text = "Timer:" + (minute) + "minutes" + (second) + "seconds";
    }

    public void TotalScore()
    {
        scoreText.text = "Score:" + (score)+" / 40";
    }

    public void TotalHiddenScore()
    {
        hiddenScoreText.text = "Hidden Trophy:" + (hidScore)+" / 6";
    }

    public void MainMenuButton()
    {
        GameManager.instance.LoadScene(0);
    }
}
