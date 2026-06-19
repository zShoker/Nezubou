using UnityEngine;

public class AfterVFX : MonoBehaviour
{
    public float dissAppearTIme=1;
    void Start()
    {
        Destroy(gameObject,dissAppearTIme);
    }

   
}
