using System;
using UnityEngine;

public class ScoreItem : MonoBehaviour,IItem
{
    public int score = 1;
    public static event Action<int> OnScoreItemCollect;
   
    

    public void Collect()
    {
        
        OnScoreItemCollect.Invoke(score);  //ÉgÉäÉKÅ[Å@

        Destroy(gameObject);
    }
}
