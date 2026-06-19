using System;
using UnityEngine;

public class SpeedBoostItem : MonoBehaviour,IItem
{
    public float speedMultiplier = 1.5f;
    public float speedBoostTimer = 5f;
    public static Action<float, float> onSpeedBoostItemCollect;

    public void Collect()
    {
onSpeedBoostItemCollect.Invoke(speedMultiplier, speedBoostTimer);
        Destroy(gameObject);
    }
   
}
