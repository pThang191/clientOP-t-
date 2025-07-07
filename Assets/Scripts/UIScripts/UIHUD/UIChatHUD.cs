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
        public List<MessageChat> _listAreaChat;
        public List<MessageChat> _listPartyChat;
        public List<MessageChat> _listClanChat;
        public List<MessageChat> _listFriendChat;
        public List<MessageChat> _listAll;

        [FoldoutGroup("Bộ đệm tin nhắn")]
        public StringBuilder _chatAll = new();
        public StringBuilder _chatWorld = new();
        public StringBuilder _chatArea = new();
        public StringBuilder _chatParty = new();
        public StringBuilder _chatClan = new();
        public StringBuilder _chatFriend = new();

        [Title("Tab Bar")]
        public List<TitleShop> titleShops;
        [ReadOnly] public TitleShop _TitleCurrent;
        [ReadOnly] public int _idTitle;

        #endregion

        #region Unity Lifecycle

        public override void Init()
        {
            try
            {
                base.Init();
                idfriend = -1;

                _position = _panelMission.anchoredPosition;

                _closePanel.onClick.AddListener(HideChatPanel);
                _openPanel.onClick.AddListener(ShowChatPanel);
                _openPanelMission.onClick.AddListener(HideChatPanelMission);
                _openMission.onClick.AddListener(() =>
                {
                    UIManager.Instance.Get<UIMission>(WindowType.UI_Mission).OpenMe();
                });

                foreach (var btn in titleShops)
                    btn.button.onClick.AddListener(() => OnTabClicked(btn));

                OnTabClicked(titleShops[0]);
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

        #region Input Handling

        /// <summary>
        /// Xử lý khi người dùng nhấn Enter trong khung chat.
        /// Gửi tin nhắn tương ứng với kênh hiện tại.
        /// </summary>
        public void InputEnter(string t)
        {
            if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && t.Length > 0)
            {
                switch (_idTitle)
                {
                    case 1: GameServer.gI().WorldChat(t); break;
                    case 2:
                        GameServer.gI().ChatZone(t);
                        if (int.TryParse(t, out int number))
                            GameServer.gI().OpenMenu(number);
                        break;
                    case 3: GameServer.gI().SendParty(7, t); break;
                    case 5:
                        if (idfriend != -1)
                        {
                            var msg = UIManager.Instance.Get<UIMessage>(WindowType.UI_Message)._messcurrent;
                            var data = GameData.Instance._DataMain;
                            msg.text = t;
                            msg.name = data._namePlayer;
                            msg.id = data._playerId;
                            msg.level = data._level;
                            msg.IsInviteParty = false;
                            GameServer.gI().ChatPrivate(idfriend, t);
                        }
                        break;
                }
                _input.text = null;
            }
        }

        #endregion

        #region Chat Logic

        public void SetChatWorld(MessageChat m) => AppendChat(_chatWorld, m, "Thế Giới", 1);
        public void SetChatArea(MessageChat m) => AppendChat(_chatArea, m, "Khu vực", 2);
        public void SetChatParty(MessageChat m) => AppendChat(_chatParty, m, "Tổ Đội", 3);
        public void SetChatClan(MessageChat m) => AppendChat(_chatClan, m, "Gia Tộc", 4);

        public void SetChatFriend(MessageChat m)
        {
            if (m.id != GameData.Instance._DataMain._playerId)
            {
                idfriend = m.id;
                UIManager.Instance.Get<UIMessage>(WindowType.UI_Message)._idPlayerSend = idfriend;
            }
            AppendChat(_chatFriend, m, "Bạn Bè", 5);
        }

        private void AppendChat(StringBuilder target, MessageChat msg, string tag, int type)
        {
            target.AppendLine().AppendLine()
                  .AppendLine($"<size=24><color={ReadColor.Blue}>{msg.name}({msg.level})</color></size>: {msg.text}");
            SetChatAll(msg, type);
        }

        public void SetChatAll(MessageChat msg, int type)
        {
            _chatAll.AppendLine().AppendLine();

            string prefix = type switch
            {
                1 => "(Thế Giới)",
                2 => "(Khu vực)",
                3 => "(Tổ Đội)",
                4 => "(Gia Tộc)",
                5 => "(Bạn Bè)",
                _ => ""
            };

            _chatAll.AppendLine($"{prefix}<size=24><color={ReadColor.Blue}>{msg.name}({msg.level})</color></size>: {msg.text}");

            _textChat.text = type switch
            {
                0 => _chatAll.ToString(),
                1 => _chatWorld.ToString(),
                2 => _chatArea.ToString(),
                3 => _chatParty.ToString(),
                4 => _chatClan.ToString(),
                5 => _chatFriend.ToString(),
                _ => _chatAll.ToString()
            };
        }

        #endregion

        #region Tab Logic

        /// <summary>
        /// Khi người dùng chọn tab chat mới.
        /// </summary>
        public void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < titleShops.Count; i++)
            {
                if (titleShops[i] == clicked)
                {
                    if (i == 3 && GameData.Instance._DataMain._roleInParty == -1) return;
                    if (i == 4 && GameData.Instance._DataMain._roleInClan == -1) return;

                    titleShops[i]._icon.color = ReadColor.FromHex(ReadColor.Green);
                    _idTitle = i;
                }
                else
                {
                    titleShops[i]._icon.color = ReadColor.FromHex(ReadColor.White);
                }
            }

            _TitleCurrent = clicked;
            UIManager.Instance.SelectUI(null);

            (_textChat.text, _textDes.text) = _idTitle switch
            {
                0 => (_chatAll.ToString(), "Tất cả tin nhắn sẽ hiển thị ở đây"),
                1 => (_chatWorld.ToString(), "Chat Thế Giới, phí 5 lượng khóa"),
                2 => (_chatArea.ToString(), "Chat Khu Vực"),
                3 => (_chatParty.ToString(), "Chat Tổ Đội"),
                4 => (_chatClan.ToString(), "Chat Gia Tộc"),
                5 => (_chatFriend.ToString(), "Chat với người nhắn gần nhất"),
                _ => (_chatAll.ToString(), "")
            };
        }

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
