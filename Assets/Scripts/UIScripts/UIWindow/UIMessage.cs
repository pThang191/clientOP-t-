using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIWindow
{
    public class UIMessage : UIBase
    {
        #region Inspector Fields

        [TitleGroup("Tabs")]
        [SerializeField, Required] public List<TitleShop> _listTitle;
        [ShowInInspector, ReadOnly] public TitleShop _TitleCurrent;
        [ShowInInspector, ReadOnly] public int _idTitle;

        [TitleGroup("Chat Panels")]
        [SerializeField, Required] private PanelChat _PanelChatOther;
        [SerializeField, Required] private PanelChat _PanelChatMe;

        [TitleGroup("Friend Chat")]
        [SerializeField, Required] private ItemSlotFriend _itemPre;
        [SerializeField, Required] private GameObject _content;
        [SerializeField, Required] private GameObject _contentChatFriend;

        [TitleGroup("Friend Chat")]
        [SerializeField, Required] private TMP_InputField InputField;
        [SerializeField, Required] private Button _Send;

        [TitleGroup("Data")]
        [ShowInInspector, ReadOnly] private List<PanelChat> _ListChat = new();
        [ShowInInspector, ReadOnly] private List<ItemSlotFriend> _list = new();
        [ShowInInspector, ReadOnly] private List<Friend> _ListFriend = new();
        [ShowInInspector, ReadOnly] public List<Friend> _Liststranger = new();
        [ShowInInspector, ReadOnly] public List<DataMessage> dataMessages = new();
        [ShowInInspector, ReadOnly] public List<DataMessage> dataMessagesother = new();

        [TitleGroup("World & Party Chat")]
        [ShowInInspector, ReadOnly] public List<MessageChat> _ListMessWorldChat = new();
        [ShowInInspector, ReadOnly] public List<MessageChat> _ListMessPartyChat = new();

        [ShowInInspector, ReadOnly] public MessageChat _messcurrent = new();
        [ShowInInspector, ReadOnly] public int _idPlayerSend;

        #endregion

        #region Init

        public override void Init()
        {
            try
            {
                base.Init();
                GameEvent.Instance.Subscribe<List<Friend>>(ListEvent.GetFriend.ToString(), Set);
                _Send.onClick.AddListener(SendToServer);

                foreach (var btn in _listTitle)
                    btn.button.onClick.AddListener(() => OnTabClicked(btn));

                OnTabClicked(_listTitle[0]);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Error on Init {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        #endregion

        #region Tab Switch

        public void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listTitle.Count; i++)
            {
                _listTitle[i]._icon.color = ReadColor.FromHex(_listTitle[i] == clicked ? ReadColor.Green : ReadColor.White);
                if (_listTitle[i] == clicked)
                {
                    _idTitle = i;
                    _TitleCurrent = clicked;
                }
            }

            UIManager.Instance.SelectUI(null);
            ClearList(_list);
            ClearList(_ListChat);
            _ListFriend.Clear();

            switch (_idTitle)
            {
                case 0: break;
                case 1: CreateAllWorldChat(); break;
                case 2: CreateAllPartyChat(); break;
                case 3: break;
                case 4: GameServer.gI().SendFriend(0); break;
                case 5: SetOther(_Liststranger); break;
            }
        }

        private void ClearList<T>(List<T> list) where T : Component
        {
            foreach (var item in list)
                Destroy(item.gameObject);
            list.Clear();
        }

        #endregion

        #region Send Chat Logic

        public void SendToServer()
        {
            string text = InputField.text;
            switch (_idTitle)
            {
                case 1:
                    GameServer.gI().WorldChat(text);
                    break;
                case 2:
                    if (GameData.Instance._DataMain._roleInParty != -1)
                    {
                        GameServer.gI().SendParty(7, text);
                        _messcurrent = new MessageChat();
                    }
                    break;
                case 4:
                case 5:
                    GameServer.gI().ChatPrivate(_idPlayerSend, text);
                    _messcurrent = new MessageChat
                    {
                        text = text,
                        name = GameData.Instance._DataMain._namePlayer,
                        id = GameData.Instance._DataMain._playerId,
                        level = GameData.Instance._DataMain._level,
                        IsInviteParty = false
                    };
                    break;
            }
            InputField.text = string.Empty;
        }

        #endregion

        #region World Chat

        public void SetMessageWorldChat(MessageChat messageChat)
        {
            _ListMessWorldChat.Add(messageChat);
            if (_TitleCurrent == _listTitle[1] && gameObject.activeInHierarchy)
                CreatePanelChat(messageChat);
        }

        public void CreateAllWorldChat()
        {
            foreach (var msg in _ListMessWorldChat)
                CreatePanelChat(msg);
        }

        #endregion

        #region Party Chat

        public void SetMessagePartyChat(MessageChat messageChat)
        {
            _ListMessPartyChat.Add(messageChat);
            if (_TitleCurrent == _listTitle[2] && gameObject.activeInHierarchy)
                CreatePanelChat(messageChat);
        }

        public void CreateAllPartyChat()
        {
            foreach (var msg in _ListMessPartyChat)
                CreatePanelChat(msg);
        }

        #endregion

        #region Friend Chat

        public void SetMessage(MessageChat messageChat)
        {
            var data = dataMessages.FirstOrDefault(x => x.id == messageChat.id);
            if (data != null)
            {
                data._message.Add(messageChat);
                if (messageChat.id == _idPlayerSend) CreatePanelChat(messageChat);
            }
            else
            {
                var newData = new DataMessage { id = messageChat.id };
                newData._message.Add(messageChat);
                dataMessages.Add(newData);
            }
        }

        public void SetMessageStranger(MessageChat messageChat)
        {
            var data = dataMessagesother.FirstOrDefault(x => x.id == messageChat.id);
            if (data != null)
            {
                data._message.Add(messageChat);
                if (messageChat.id == _idPlayerSend) CreatePanelChat(messageChat);
            }
            else
            {
                var newData = new DataMessage { id = messageChat.id };
                newData._message.Add(messageChat);
                dataMessagesother.Add(newData);
            }
        }

        public void Set(List<Friend> friends)
        {
            _ListFriend = friends;

            foreach (var friendData in friends)
            {
                var friend = Instantiate(_itemPre, _content.transform);
                friend._friend = friendData;
                friend.Onset();
                friend.gameObject.SetActive(true);
                _list.Add(friend);

                var data = dataMessages.FirstOrDefault(x => x.id == friendData._id) ?? new DataMessage { id = friendData._id };
                if (!dataMessages.Contains(data)) dataMessages.Add(data);

                friend.Button.onClick.AddListener(() =>
                {
                    _idPlayerSend = friend._friend._id;
                    OpenChatFriend(data);
                });
            }
        }

        public void SetOther(List<Friend> strangers)
        {
            foreach (var stranger in strangers)
            {
                var friend = Instantiate(_itemPre, _content.transform);
                friend._friend = stranger;
                friend.Onset();
                friend.gameObject.SetActive(true);
                _list.Add(friend);

                var data = dataMessagesother.FirstOrDefault(x => x.id == stranger._id) ?? new DataMessage { id = stranger._id };
                if (!dataMessagesother.Contains(data)) dataMessagesother.Add(data);

                friend.Button.onClick.AddListener(() =>
                {
                    _idPlayerSend = friend._friend._id;
                    OpenChatOther(data);
                });
            }
        }

        public void OpenChatFriend(DataMessage dataMessage)
        {
            ClearList(_ListChat);
            foreach (var msg in dataMessage._message)
                CreatePanelChat(msg);
        }

        public void OpenChatOther(DataMessage dataMessage)
        {
            ClearList(_ListChat);
            foreach (var msg in dataMessage._message)
                CreatePanelChat(msg);
        }

        #endregion

        #region Panel Chat

        public void CreatePanelChat(MessageChat messageChat)
        {
            if (messageChat.IsInviteParty && GameData.Instance._DataMain._roleInParty != 0)
                return;

            var prefab = (messageChat.id == GameData.Instance._DataMain._playerId) ? _PanelChatMe : _PanelChatOther;
            var chatPanel = Instantiate(prefab, _contentChatFriend.transform);
            chatPanel._m = messageChat;
            chatPanel.OnSet();
            chatPanel.gameObject.SetActive(true);
            _ListChat.Add(chatPanel);
        }

        #endregion

        #region UIBase Overrides

        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);
        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();
        public override void Close()
        {
            base.Close();
            UIManager.Instance.SelectUI(null);
            gameObject.SetActive(false);
        }
        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null) => base.ShowInfoItem(sb, item, skill, itemSlot);

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<List<Friend>>(ListEvent.GetFriend.ToString(), Set);
        }

        #endregion
    }
}
