using System;
using UnityEngine;

public class HealthItem : MonoBehaviour,IItem
{

    public int health=1;
    public static event Action<int> OnHealthItemCollect;



    public void Collect()
    {
        OnHealthItemCollect.Invoke(health);  //ÉgÉäÉKÅ[Å@
        Destroy(gameObject);
    }
}
