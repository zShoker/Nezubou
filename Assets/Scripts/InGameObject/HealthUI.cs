using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using JetBrains.Annotations;

public class HealthUI : MonoBehaviour
{
    public Image healthImage;                   //for UI
    public Sprite fullHeartSprite;              //for game
    public Sprite emptyHeartSprite;
    public Color originalColor;
    public List<Image> healthImages;
    
    public void SetHealthUI(int health)        //game始まる前に　healthをセットする
    {
        foreach (var image in healthImages) 
        {
            Destroy(image.gameObject);         //残ってしまうので
        }

        healthImages.Clear();

        for(int i=0;i<health;i++)
        {
            Image newImage=Instantiate(healthImage,transform);    //healthUI の位置から表せる
            newImage.sprite = fullHeartSprite;　　　　　　　　　　//dat pone pone san layy pyit hte. payy
            healthImages.Add(newImage);                           //heartimages htel ko lae dat pone pone san layy hte, payy //後でダメージが与えられるとempty heart入れたりできる
        }
    }

    

    public void UpdateHealthUI(int currentHealth)
    {
        for(int i=0;i<healthImages.Count;i++)
        {
            if (i < currentHealth)
            {
                healthImages[i].sprite = fullHeartSprite;
                healthImages[i].color = originalColor;

            }
            else
            {
                healthImages[i].sprite = emptyHeartSprite;
                healthImages[i].color = Color.black;
            }
        }
    }
}
