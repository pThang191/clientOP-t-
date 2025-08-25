using CharacterScript.Player;
using UnityEngine;

public class ChangeLayerMu : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Player"))
        {
            CharacterPlayer player = collision.GetComponent<CharacterPlayer>();
            if (player._Animation.GetLayer() == "Player")
            {
                player._Animation.ChangeLayer("Front4");
                player._Animation.isChange = false;
            }
            if (player._Animation.GetLayer() == "Front4")
            {
                player._Animation.ChangeLayer("Player");
                player._Animation.isChange = true;
            }
        }
    }
    
}
