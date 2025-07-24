using Unity.VisualScripting;
using UnityEngine;

public class SetLayer : MonoBehaviour
{
    
    void Start()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        int sorting = Mathf.RoundToInt(-transform.position.y * 100);

        spriteRenderer.sortingLayerName = "Player";
        spriteRenderer.sortingOrder = sorting+50;
    }

   
}
