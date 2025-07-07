using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class TextPopup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textField;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform rectTransform;

    public void Show(string text, string hexColor, float duration = 1.5f)
    {
        textField.text = $"<color={hexColor}>{text}</color>";
        canvasGroup.alpha = 1f;
        PlayEffect(duration);
    }
    public void SetPos(Transform transform1)
    {
        Vector3 worldPos = transform1.position + Vector3.up * 2f;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        Vector2 uiPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            GameController.Instance._rectTransformcanvas,
            screenPos,
            Camera.main,
            out uiPos);
        transform.SetParent(GameController.Instance._CanvasTextPopUp.transform, false);
        rectTransform.anchoredPosition = uiPos;
    }

    private void PlayEffect(float duration)
    {
       
        transform.localScale = Vector3.one;
        transform.DOKill();
        canvasGroup.DOKill();      
        transform.DOMoveY(transform.position.y + 1f, duration).SetEase(Ease.OutCubic);
        canvasGroup.DOFade(0f, duration).OnComplete(() =>
        {
            PoolingContronller.Instance.Despawn(gameObject);
        });
    }
}
