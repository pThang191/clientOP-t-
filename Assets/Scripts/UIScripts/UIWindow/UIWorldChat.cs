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
        public RectTransform _backGround;
        public List<MessageChat> _listMess = new List<MessageChat>();
        public List<PanelChat> panelChats = new List<PanelChat>();
        public TextMeshProUGUI _textTime;
        private Tween countdownTween;
        public bool isHidea;
        public Button _ShowChat;
        public TMP_InputField _input;
        public GameObject _content;
        public Button _chat;
        public Button _close;
        public Button _Open;
        private Tween currentTween;
        public Vector2 _position = Vector2.zero;
        public Vector2 _end = Vector2.zero;
        [SerializeField] private float tweenDuration = 0.3f;
        public void SetMessChat(MessageChat messageChat)
        {
            _listMess.Add(messageChat);
            var panel=Instantiate(_panelChat, _content.transform);
            panelChats.Add(panel);
            panel._Name.text = messageChat.name;
            panel._Description.text = messageChat.text;
            panel.gameObject.SetActive(true);
            if (panelChats.Count > 20)
            {
                Destroy(panelChats[0]);
                panelChats.RemoveAt(0);
            }
        }
        public override void Init()
        {
            base.Init();
            _position=_backGround.anchoredPosition;
            _end=new Vector2(_position.x,_position.y+500);
            _input.onEndEdit.AddListener(InputEnter);
            _chat.onClick.AddListener(() =>
            {
                if (_input.text.Length > 0)
                {
                    string t= _input.text;
                    GameServer.gI().WorldChat(t);
                    _input.text = null;
                }
                
            });
            _close.onClick.AddListener(() =>
            {
                HideTogger();
            });

            _Open.onClick.AddListener(() =>
            {
                ShowTogger();
            });
            /* _ShowChat.onClick.AddListener(() =>
             {

                 UIMessage uIMessage = UIManager.Instance.Get<UIMessage>(WindowType.UI_Message);
                 if (uIMessage != null)
                 {
                     uIMessage.OpenMe();
                     uIMessage.OnTabClicked(uIMessage._listTitle[1]);
                 }
             });*/
        }

        public void ShowTogger()
        {
            if (_backGround == null) return;

            _backGround.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = _backGround.DOAnchorPos(_position, tweenDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                _Open.gameObject.SetActive(false);
                _close.gameObject.SetActive(true);
            });
           
        }
        public void HideTogger()
        {
            if (_backGround == null) return;
            _close.gameObject.SetActive(false);
            _backGround.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = _backGround.DOAnchorPos(_end, tweenDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                _Open.gameObject.SetActive(true);
            });

        }
        public void InputEnter(string t)
        {
            if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && t.Length > 0)
            {
                GameServer.gI().WorldChat(t);
                _input.text = null;
            }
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

