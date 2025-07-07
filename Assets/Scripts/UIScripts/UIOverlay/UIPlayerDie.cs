using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Drawing;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.UIOverlay
{
    public class UIPlayerDie : UIBase
    {
        public Button _MainButton;
        public List<Button> _select;
        public Vector2 size;
        private readonly float delayBetween = 0.05f;
        private readonly float moveDuration = 0.1f;
        public Ease easeType;
        public void ShowList()
        {
            _MainButton.gameObject.SetActive(false);
            int count = _select.Count;
            float totalWidth = count * size.x + (count - 1) * 10;
            float startX = -totalWidth / 2 + size.x / 2;
            for (int i = 0; i < count; i++)
            {                       
                Navigation navigation = new Navigation();
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnLeft = _select[(i - 1 + 3) % 3];
                navigation.selectOnRight = _select[(i + 1) % 3];
                _select[i].navigation = navigation;
                float xPos = startX + i * (size.x + 10);
                RectTransform rectTransform = _select[i].GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(xPos, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y / 2));
                Vector2 originalPos = rectTransform.anchoredPosition;
                Vector2 end = new Vector2(originalPos.x, -420);
                Tween tween = rectTransform.DOAnchorPos(end, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);
                if (i == _select.Count - 1)
                {
                    tween.OnComplete(() =>
                    {

                        UIManager.Instance.SetSelectUICurrent(_select[0].gameObject);

                    });
                }
            }                        
        }
        public void ShowMainButton()
        {
            for (int i = 0; i < _select.Count; i++)
            {
                var btn = _select[i];
                RectTransform rectTransform = btn.GetComponent<RectTransform>();
                Vector2 originalPos = rectTransform.anchoredPosition;
                Vector2 end = new Vector2(originalPos.x, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y));
                Tween tween = rectTransform.DOAnchorPos(end, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);
                if (i == _select.Count - 1)
                {
                    tween.OnComplete(() =>
                    {
                        UIManager.Instance.SetSelectUICurrent(null);
                        _MainButton.gameObject.SetActive(true);
                    });
                }
            }
        }
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }

        public override void Init()
        {
            base.Init();

            _MainButton.onClick.AddListener(() =>{
                ShowList();
            });
            _select[0].onClick.AddListener(() =>
            {
                ShowMainButton();
            });
            _select[1].onClick.AddListener(() =>
            {
                CloseMe();
                GameServer.gI().BackHome();
            });
            _select[2].onClick.AddListener(() =>
            {
                GameServer.gI().LiveFromDead();
             
            });
            GameEvent.Instance.Subscribe(ListEvent.PlayerLive.ToString(), CloseMe);
            GameEvent.Instance.Subscribe(ListEvent.PlayerDie.ToString(), OpenMe);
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
            UIManager.Instance.CloseAllWindow();
            UIManager.Instance.CloseAllOverlay();
            gameObject.SetActive(true);
            ShowList();
        }

        protected override void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.PlayerLive.ToString(),CloseMe);
            GameEvent.Instance.Unsubscribe(ListEvent.PlayerDie.ToString(), OpenMe);
            base.OnDestroy();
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

