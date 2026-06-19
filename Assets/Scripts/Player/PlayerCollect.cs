using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        IItem item = other.GetComponent<IItem>();     //IItemというスクリプトを取得
        if(item!=null)
        {
            item.Collect();                          //ScoreItem scriptの中に書いてある
        }
    }
}
