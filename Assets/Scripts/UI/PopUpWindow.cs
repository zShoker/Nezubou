using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PopUpWindow : MonoBehaviour
{
    public InGameUI UI;
    public GameObject notice1;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       if(UI == null)
        {
            UI = FindFirstObjectByType<InGameUI>();
        }
       if(UI != null && notice1 ==null)  //UIの下のSetActive(off)になってる中から探す方法    //ウェブから参考
        {
            InGameUI[] allChildren = UI.GetComponentsInChildren<InGameUI>(true);//offになってるゲームオブジェクトを引き出す
            Transform foundNotice = UI.transform.Find("In Game UI/NoticePanel1");　//hierachyの中に名前通り探す
            if (foundNotice != null)
            {
                notice1 = foundNotice.gameObject;
            }
            else{
                foreach(Transform child in UI.GetComponentsInChildren<Transform>(true))//上に書いた方法でも見つけないならこの書き方で書く
                {
                    if(child.name == "NoticePanel1")
                    {
                        notice1 = child.gameObject;
                        break;
                    }
                }
            }
        }
    }


    // Update is called once per frame
   

    private void OnTriggerEnter2D(Collider2D collision)      
    {
        if (collision.CompareTag("Player")) { 
            if (notice1 != null) { 
      notice1.SetActive(true);
            GameManager.instance.OnGamePause();
        }

        }

    }
}
