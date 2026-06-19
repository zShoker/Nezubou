using UnityEngine;

public class DoorSlide : MonoBehaviour
{
    public Vector2 colliderSize;
    public GameObject slideDoor;
    public float force = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

           slideDoor.transform.Translate(Vector2.left * force, 0);
        }
        GetComponent<Collider2D>().enabled = false;
    }

    public void OnDrawGizmos()                 //collider”ÍˆÍ‚ðŒ©‚½‚­‚Ä
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, colliderSize);
    }
}
