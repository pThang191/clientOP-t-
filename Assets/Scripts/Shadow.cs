using CharacterScript.Player;
using UnityEngine;

public class Shadow : MonoBehaviour
{
    [Header("Refs")]
    public Transform character;                 // Transform của nhân vật
    public SpriteRenderer spriteRenderer;       // SR của bóng/marker
    public CharacterPlayer player;              // Để lấy jumpPosition & sorting
    public CharacterPlayer characterPlayer;     // Để biết đang nhảy hay không

    [Header("Position")]
    public float offsetY = -0.1f;               // Hạ bóng xuống một chút so với mặt đất
                                                // (khi đang nhảy vẫn ghim ở jumpPosition.y)

    [Header("Scale by height")]
    [Tooltip("Scale khi chạm đất (1 = giữ nguyên kích thước gốc)")]
    public float maxScale = 1f;
    [Tooltip("Scale nhỏ nhất khi đạt đỉnh/xa mặt đất")]
    public float minScale = 0.6f;
    [Tooltip("Khoảng cách Y (so với jumpPosition.y) coi như 'đỉnh' để thu nhỏ tối đa")]
    public float maxDistance = 2.5f;

    [Tooltip("Đường cong 0..1 theo độ cao chuẩn hoá -> 0..1 intensity thu nhỏ")]
    public AnimationCurve scaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("Smoothing")]
    public float scaleSmoothTime = 0.05f;

    private Vector3 _baseScale;
    private float _scaleVel;     // dùng cho SmoothDamp
    private float _currentScale; // scale hiện tại đã làm mượt

    private void Awake()
    {
        _baseScale = transform.localScale;
        _currentScale = maxScale;
    }

    private void LateUpdate()
    {
        if (character == null || player == null || characterPlayer == null) return;

        bool isJumping = characterPlayer._Movment.isJumping;

        if (isJumping ) 
        {
            if( characterPlayer._Movment.jumpPosition == Vector3.positiveInfinity)return;
            float groundY = player._Movment.jumpPosition.y;
            transform.position = new Vector3(character.position.x, groundY + offsetY, character.position.z);

            
            float dy = Mathf.Abs(character.position.y - groundY);

            
            float t = Mathf.InverseLerp(0f, maxDistance, dy);     
            float shaped = Mathf.Clamp01(scaleCurve.Evaluate(t));
                                                                  
            var c = spriteRenderer.color;
            c.a = Mathf.Lerp(0.7f, 0.4f, shaped); 
            spriteRenderer.color = c;
            
            float targetScale = Mathf.Lerp(maxScale, minScale, shaped);            
            _currentScale = Mathf.SmoothDamp(_currentScale, targetScale, ref _scaleVel, scaleSmoothTime);
           
            transform.localScale = _baseScale * _currentScale;
        }
        else
        {           
            transform.position = new Vector3(character.position.x, character.position.y + offsetY, character.position.z);          
            _currentScale = Mathf.SmoothDamp(_currentScale, maxScale, ref _scaleVel, scaleSmoothTime);
            transform.localScale = _baseScale * _currentScale;
        }

       
        if (spriteRenderer != null)
            spriteRenderer.sortingOrder = player._Animation.GetSorting() - 1;
    }
}
