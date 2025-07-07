using DG.Tweening;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UIScripts.UIOverlay
{
    public class UINoti : UIBase
    {
        public TextMeshProUGUI _des;
        public RectTransform target; 
        private Vector2 startPos;      // Vị trí bắt đầu (trên khung hình)
        private Vector2 midPos;        // Vị trí giữa màn hình
        private Vector2 endPos;        // Vị trí bay lên
        public List<string> _listString;
        private Sequence moveSequence;
        
        public override void Init()
        {
            base.Init();
            target.anchorMin = new Vector2(1, 0.5f);
            target.anchorMax = new Vector2(1, 0.5f);        
            startPos = target.anchoredPosition;
            endPos = startPos;
            midPos = new Vector2(target.anchoredPosition.x, target.anchoredPosition.y + 1080);
            target.localPosition = midPos;
            GameEvent.Instance.Subscribe<string>(ListEvent.Noti.ToString(), Set);
           
        }
        public void StartMove()
        {
            if (moveSequence != null && moveSequence.IsActive() && !moveSequence.IsComplete())
            {
                moveSequence.OnComplete(() => StartMoveInternal());
                return;
            }

            StartMoveInternal();
        }

        private void StartMoveInternal()
        {
            _des.text = _listString[0];
            _listString.RemoveAt(0);
            target.anchoredPosition = midPos;

            moveSequence = DOTween.Sequence();
            moveSequence.Append(target.DOAnchorPos(endPos, 0.2f).SetEase(Ease.OutCubic))
                        .AppendInterval(1.5f)
                        .Append(target.DOAnchorPos(midPos, 0.2f).SetEase(Ease.InCubic))
                        .OnComplete(() => moveSequence = null);
        }
        private void Update()
        {
            if (_listString.Count > 0)
            {
                StartMove();

            }
        }
        public void Set(string info)
        {
            _listString.Add(info);

        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
            
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }
        public override void Close()
        {
            base.Close();
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        public override void SetUITarget()
        {
            base.SetUITarget();
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<string>(ListEvent.Noti.ToString(), Set);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
    }
}

