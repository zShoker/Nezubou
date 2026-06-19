using System;
using UnityEngine;

public class DoubleJumpUnlockItem : MonoBehaviour,IItem
{
    int jumpCount = 2;
    public static event Action<int> doubleJumpItemCollect;

    public void Collect()
    {
        doubleJumpItemCollect.Invoke(jumpCount);   //ƒgƒŠƒK[  //’l‚ğ“n‚·
        Destroy(gameObject);
    }
}
