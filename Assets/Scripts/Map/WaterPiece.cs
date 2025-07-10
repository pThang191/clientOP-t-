using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(SpriteRenderer))]
public class WaterPiece : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveAmount = 0.2f;
    [SerializeField] private float moveDuration = 2f;

    [Header("Scale")]
    [SerializeField] private Vector3 scaleTarget = new Vector3(1.05f, 0.95f, 1f);
    [SerializeField] private float scaleDuration = 3f;

    [Header("Fade")]
    [Range(0f, 1f)][SerializeField] private float targetAlpha = 0.6f;
    [SerializeField] private float fadeDuration = 4f;

    [Header("Rotation")]
    [SerializeField] private float rotateAngle = 5f;
    [SerializeField] private float rotateDuration = 5f;
    public int x;
    private SpriteRenderer spriteRenderer;
    private Vector3 startPos;
    public bool ismoveY;
    public float delay;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPos = transform.position;      
        if (ismoveY)
        {
            // Di chuyển lên xuống
            transform.DOMoveY(transform.position.y + moveAmount, moveDuration)
                     .SetLoops(-1, LoopType.Yoyo)
                     .SetEase(Ease.InOutSine)
                     .SetDelay(delay);
        }
       
        switch (x)
        {
            case 0:
                // Scale nhấp nhô nhẹ
                transform.DOScale(scaleTarget, scaleDuration)
                         .SetLoops(-1, LoopType.Yoyo)
                         .SetEase(Ease.InOutSine)
                         .SetDelay(delay + 0.3f);
                break;
            case 1:
                // Fade trong suốt nhẹ
                spriteRenderer.DOFade(targetAlpha, fadeDuration)
                              .SetLoops(-1, LoopType.Yoyo)
                              .SetEase(Ease.InOutSine)
                              .SetDelay(delay + 0.6f);
                break;
            case 2:
                // Xoay nhẹ quanh Z
                transform.DORotate(new Vector3(0, 0, rotateAngle), rotateDuration)
                         .SetLoops(-1, LoopType.Yoyo)
                         .SetEase(Ease.InOutSine)
                         .SetDelay(delay + 0.9f);
                break;

            case 3://nhấp nhô nhẹ
                transform.DOShakePosition(4f, new Vector3(0.1f, 0.1f, 0f), 5, 90f, false)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(delay + 0.5f);
                break;
            case 4://di chuyển nhẹ nhàng qua ngang
                transform.DOMoveX(transform.position.x + 0.3f, 5f)
                      .SetLoops(-1, LoopType.Yoyo)
                      .SetEase(Ease.InOutSine)
                      .SetDelay(delay);
                break;
            case 5:// nhấp nháy long lanh
                spriteRenderer.DOFade(1f, 0.5f)
              .SetLoops(-1, LoopType.Yoyo)
              .SetEase(Ease.InOutSine)
              .SetDelay(delay);

                break;
        }





    }
    void Update()
    {
        float wave = Mathf.Sin(Time.time * 1.5f) * 0.05f;
       transform.position = startPos + new Vector3(0, wave, 0);
    }
}
