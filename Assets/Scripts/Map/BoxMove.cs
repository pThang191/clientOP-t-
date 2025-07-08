using UnityEngine;

public class BoxMove : MonoBehaviour
{
    public Collider2D Collider2D;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Player"))
        {
           //Collider2D.isTrigger = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Player"))
        {
            //Collider2D.isTrigger = false;
        }
    }
}
