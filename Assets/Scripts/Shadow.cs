using CharacterScript.Player;
using UnityEngine;

public class Shadow : MonoBehaviour
{
    public Transform character; 
    public SpriteRenderer spriteRenderer;
    public CharacterPlayer player;
    public float offsetY = -0.1f;   
    public CharacterPlayer characterPlayer;
    void LateUpdate()
    {
        if (character == null||characterPlayer._Movment.isJumping) return;
        spriteRenderer.sortingOrder = player._Animation.GetSorting() - 1;
        transform.position = new Vector3(character.position.x, character.position.y + offsetY, character.position.z);
    }
}
