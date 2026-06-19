using System;
using UnityEngine;


public class HiddenItem : MonoBehaviour,IItem
{
    public int hidScore = 1;
    public static event Action<int> HiddenScoreItemCollect;
    public void Collect()
    {
        HiddenScoreItemCollect.Invoke(hidScore);  //ÉgÉäÉKÅ[Å@
        Destroy(gameObject);
    }

}
