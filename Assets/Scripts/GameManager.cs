using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;  //thsi so ter d Class ko pyw tr GameManager
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);   //scene pyg lae tae. a chain mhr d class ko destroy ma loke pho.
    }
    void Start()
    {
        AudioManager.instance.PlayMusic("BGM");
    }

    // Update is called once per frame
    void Update()
    {
        GameQuit();
    }

    public void OnGameRestart()
    {
       
        OnGameResume();
       LoadScene(1);

    }

    public void LoadScene(int sceneIndex)                          //LoadScene
    {
        // OnGameResume();
        SceneManager.LoadScene(sceneIndex);
    }
    public void OnGamePause()
    {
       

        Time.timeScale = 0;             //pause the game
    }

    public void OnGameResume()
    {
       

        Time.timeScale = 1;             //resume the game
    }

    public void GameQuit()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {   
            Application.Quit();
        }
    }
}
