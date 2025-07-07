using DG.Tweening;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.UIWindow
{
    public class UIWorldChat : UIBase
    {
        public PanelChat _panelChat;
        public GameObject _backGround;
        public List<MessageChat> _listMess = new List<MessageChat>();
        public TextMeshProUGUI _textTime;
        private Tween countdownTween;
        public bool isHidea;
        public Button _ShowChat;
        private void Update()
        {
            if (_listMess.Count > 0&& !_panelChat.gameObject.activeInHierarchy&& isHidea)
            {
                _panelChat.gameObject.transform.SetParent(gameObject.transform);
                _panelChat._Name.text = _listMess[0].name;
                _panelChat._Description.text = _listMess[0].text;
                _listMess.RemoveAt(0);
                _panelChat.gameObject.SetActive(true);
                _panelChat.gameObject.transform.SetParent(_backGround.transform);
                isHidea = false;
                StartCountdown(20);
            }
        }
        public void StartCountdown(int seconds)
        {          
            countdownTween?.Kill();

            int currentTime = seconds;

            countdownTween = DOTween.To(() => currentTime, x => {
                currentTime = x;
                _textTime.text = currentTime.ToString();
            }, 0, seconds).SetEase(Ease.Linear).OnComplete(() => {
                _textTime.text = "0";
                isHidea = true;
                _panelChat.gameObject.SetActive(false);
                
            });
        }
        public override void Init()
        {
            base.Init();
            _panelChat.gameObject.SetActive(false);
            isHidea = true;
            _ShowChat.onClick.AddListener(() =>
            {

                UIMessage uIMessage = UIManager.Instance.Get<UIMessage>(WindowType.UI_Message);
                if (uIMessage != null)
                {
                    uIMessage.OpenMe();
                    uIMessage.OnTabClicked(uIMessage._listTitle[1]);
                }
            });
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

