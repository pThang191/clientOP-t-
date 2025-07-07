using UnityEngine;
using UIScripts.SystemUI;
public class FallingLeaf : MonoBehaviour
{
    public Rigidbody2D rb; 
    private bool hasLanded = false;
   

    void FixedUpdate()
    {
        if (rb != null&& !hasLanded)
        {
            MainLog.Log("Lá Dang rơi", "", ReadColor.Gold);
            rb.AddForce(Wind.WindDirection, ForceMode2D.Force);
        }
    }
   
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasLanded && collision.gameObject.CompareTag("Ground"))
        {
            hasLanded = true;         
            rb.linearVelocity = Vector3.zero;
            transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360)); // Góc xoay ngẫu nhiên

            MainLog.Log("Lá rơi", "", ReadColor.Gold);
            //Destroy(gameObject, 1);
        }
    }
    
}
