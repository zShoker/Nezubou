using UnityEngine;

public class PopUpWindow2 : MonoBehaviour
{
    public InGameUI UI;
    public GameObject notice2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (UI == null)
        {
            UI = FindFirstObjectByType<InGameUI>();
        }
        if (UI != null && notice2 == null)
        {
            InGameUI[] allChildren = UI.GetComponentsInChildren<InGameUI>(true);
            Transform foundNotice = UI.transform.Find("In Game UI/NoticePanel2");
            if (foundNotice != null)
            {
                notice2 = foundNotice.gameObject;
            }
            else
            {
                foreach (Transform child in UI.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == "NoticePanel2")
                    {
                        notice2 = child.gameObject;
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
            if (notice2 != null)
            {
                 notice2.SetActive(true);
                GameManager.instance.OnGamePause();
             }
        }


    }
}
