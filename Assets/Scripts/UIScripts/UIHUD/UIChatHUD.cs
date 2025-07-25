using UnityEngine;
using UIScripts.SystemUI;
using UnityEngine.EventSystems;
using System.Text;
using UIScripts.Items;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UIScripts.UIWindow;
using System;
using Sirenix.OdinInspector;



namespace UIScripts.UIHUD
{
    /// <summary>
    /// Giao diện Chat HUD trong game, hỗ trợ nhiều kênh chat: thế giới, khu vực, tổ đội, gia tộc, bạn bè.
    /// </summary>
    public class UIChatHUD : UIBase
    {
        #region UI References

        [Title("Panel chuyển động")]
        [Required] public RectTransform _panelChat;
        [Required] public RectTransform _panelMission;

        [Title("Button điều khiển")]
        [Required] public Button _openPanel;
        [Required] public Button _closePanel;
        [Required] public Button _openPanelMission;
        [Required] public Button _openMission;

        [Title("Hiển thị")]
        public TextMeshProUGUI _textMissionCurrent;
        public TextMeshProUGUI _textChat;
        public TextMeshProUGUI _textDes;
        public TMP_InputField _input;

        [Title("Chat Prefabs")]
        public GameObject _contentChat;
        public PanelChatHUD _chatMe;
        public PanelChatHUD _chatOther;

        [Title("Cấu hình")]
        public float moveDuration = 0.5f;

        #endregion

        #region Runtime Chat Data

        [ReadOnly] public Vector2 _position;
        [ReadOnly] public int idfriend;

        [FoldoutGroup("Chat Panel Cache")]
        public List<PanelChatHUD> _ListChat;

        [FoldoutGroup("Tin nhắn theo kênh")]
        public List<MessageChat> _listWorldChat;
        public RectTransform _minimap;
        public Button _close;
        public Button _Open;
        private Tween currentTween;
        public Vector2 _position1 = Vector2.zero;
        public Vector2 _end1 = Vector2.zero;
        [SerializeField] private float tweenDuration = 0.3f;

        #endregion

        #region Unity Lifecycle

        public override void Init()
        {
            try
            {
                base.Init();
                idfriend = -1;
                _position1 = _minimap.anchoredPosition;
                _end1 = new Vector2(_position1.x, _position1.y + 500);
                _position = _panelMission.anchoredPosition;

                _closePanel.onClick.AddListener(HideChatPanel);
                _openPanel.onClick.AddListener(ShowChatPanel);
                _openPanelMission.onClick.AddListener(HideChatPanelMission);
                _openMission.onClick.AddListener(() =>
                {
                    UIManager.Instance.Get<UIMission>(WindowType.UI_Mission).OpenMe();
                });
                _close.onClick.AddListener(() =>
                {
                    HideTogger();
                });

                _Open.onClick.AddListener(() =>
                {
                    ShowTogger();
                });

                _input.onEndEdit.AddListener(InputEnter);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();
        protected override void OnDestroy() => base.OnDestroy();

        #endregion
        public void ShowTogger()
        {
            if (_minimap == null) return;

            _minimap.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = _minimap.DOAnchorPos(_position1, tweenDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                _Open.gameObject.SetActive(false);
                _close.gameObject.SetActive(true);
            });

        }
        public void HideTogger()
        {
            if (_minimap == null) return;
            _close.gameObject.SetActive(false);
            _minimap.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = _minimap.DOAnchorPos(_end1, tweenDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                _Open.gameObject.SetActive(true);
            });

        }
        #region Input Handling

        /// <summary>
        /// Xử lý khi người dùng nhấn Enter trong khung chat.
        /// Gửi tin nhắn tương ứng với kênh hiện tại.
        /// </summary>
        public void InputEnter(string t)
        {
            if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && t.Length > 0)
            {
                GameServer.gI().WorldChat(t);             
                _input.text = null;
            }
        }

        #endregion

        #region Chat Logic

      

      

       
       

        #endregion

        #region Tab Logic

       

        #endregion

        #region Panel Animation

        public void HideChatPanel()
        {
            _panelChat.DOAnchorPos(_panelChat.anchoredPosition + new Vector2(1000, 0), moveDuration).SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    _panelChat.gameObject.SetActive(false);
                    _openPanel.gameObject.SetActive(true);
                });
        }

        public void ShowChatPanel()
        {
            _panelChat.gameObject.SetActive(true);
            _openPanel.gameObject.SetActive(false);
            _panelChat.DOAnchorPos(new Vector2(-350, -200), moveDuration).SetEase(Ease.OutBack);
        }

        public void HideChatPanelMission()
        {
            if (_panelMission.gameObject.activeInHierarchy)
            {
                _panelMission.DOAnchorPos(_panelMission.anchoredPosition + new Vector2(1000, 0), moveDuration).SetEase(Ease.InBack)
                    .OnComplete(() => _panelMission.gameObject.SetActive(false));
            }
            else
            {
                _panelMission.gameObject.SetActive(true);
                _panelMission.DOAnchorPos(_position, moveDuration).SetEase(Ease.OutBack);
            }
        }

        #endregion

        #region UIBase Overrides

        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();
        public override void Close() => base.Close();
        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
            => base.ShowInfoItem(sb, item, skill, itemSlot);

        #endregion
    }
}
