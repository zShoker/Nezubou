using System;
using UnityEngine;

public class DashUnlockItem : MonoBehaviour,IItem
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public static event Action<bool> dashItemCollect;

    public void Collect()
    {
        dashItemCollect.Invoke(true);   //ƒgƒŠƒK[  //true‚ğ“n‚·
        Destroy(gameObject);
    }
}
