using System.Collections;
using TMPro;
using UnityEngine;

public class StartingTiltleUI : MonoBehaviour
{
    public TMP_Text spaceText;
    public float blinkSpeed = 0.5f;

    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public GameObject panel4;
    public GameObject panel5;
    public GameObject panel6;
    public GameObject panel7;
    public GameObject panel8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        GameManager.instance.OnGameResume();
        InvokeRepeating("ToggleText", 0f, blinkSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    void ToggleText()
    {
        spaceText.enabled=!spaceText.enabled;
    }

    public void ShowPanel2()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        GameManager.instance.OnGamePause();
        panel1.SetActive(false);
        panel2.SetActive(true);

    }

    public void ShowPanel3()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel2.SetActive(false);
        panel3.SetActive(true);

    }

    public void ShowPanel4()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel3.SetActive(false);
        panel4.SetActive(true);

    }

    public void ShowPanel5()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel4.SetActive(false);
        panel5.SetActive(true);

    }

    public void ShowPanel6()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel5.SetActive(false);
        panel6.SetActive(true);

    }

    public void ShowPanel7()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel6.SetActive(false);
        panel7.SetActive(true);

    }

    public void ShowPanel8()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        panel7.SetActive(false);
        panel8.SetActive(true);

    }
    public void ShowPanel1()
    {
        AudioManager.instance.PlaySFX("ButtonPress");
        GameManager.instance.OnGameResume();
        panel8.SetActive(false);
        panel1.SetActive(true);

    }
}
