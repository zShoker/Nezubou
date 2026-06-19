using UnityEngine;
[System.Serializable]

public class LootItem
{   // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject itemPrefab;               //
    [Range(0, 100)] public float dropChance;    //Inspector‚Åitem‚Ìdroprate‚ğ’²®‚µ‚½‚­‚Ä
}
