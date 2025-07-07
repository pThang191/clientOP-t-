using DG.Tweening;
using TMPro;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.UI;

namespace UIScripts.Items
{
    public class ItemTime : MonoBehaviour
    {
        public int id;
        public Image _icon;
        private Tween tween;
        public TextMeshProUGUI timerText;

        private float currentTime; 

        public void Set(int _id, int time)
        {
            id = _id;
            currentTime = time;
            StartCountdown(time);
            _icon.sprite = Resources.Load<Sprite>("Item/" + _id);
        }

        void StartCountdown(int seconds)
        {
            DOTween.Kill(this); 

            tween = DOTween.To(() => currentTime, x => currentTime = x, 0f, seconds)
                .SetEase(Ease.Linear)
                .SetId(this)
                .OnUpdate(() =>
                {
                    timerText.text = FormatTime(Mathf.CeilToInt(currentTime)); 
                })
                .OnComplete(() =>
                {
                    timerText.text = "00:00";
                    GameEvent.Instance.Trigger<ItemTime>(ListEvent.RemoveItemTime.ToString(), this);
                });
        }

        string FormatTime(int totalSeconds)
        {
            int days = totalSeconds / 86400;
            int hours = (totalSeconds % 86400) / 3600;
            int minutes = (totalSeconds % 3600) / 60;
            int seconds = totalSeconds % 60;
            if (days > 0)
            {
                return $"{days:D2}:{hours:D2}";
            }
            if (hours > 0)
            {
                return $"{hours:D2}:{minutes:D2}";

            }
            return $"{minutes:D2}:{seconds:D2}";

        }


        private void OnDestroy()
        {
            DOTween.Kill(this);
        }
    }
}
