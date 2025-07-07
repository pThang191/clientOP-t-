using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OutlineGlowOnClick : MonoBehaviour
{
    public Outline outline;
    public Color glowColor = Color.cyan;
    public float glowDuration = 0.3f;

    private void Start()
    {
        if (outline != null)
        {
            outline.effectColor = Color.clear;

            // Lặp hiệu ứng phát sáng liên tục
            outline.DOColor(glowColor, glowDuration)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }
    }
}
