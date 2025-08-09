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

        /// <summary>
        /// Khởi tạo cửa sổ giao diện, đăng ký sự kiện, thiết lập listener cho các nút, 
        /// và chọn tab đầu tiên mặc định. Ghi đè từ phương thức <c>Init</c> của lớp cha.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init(); // Gọi phương thức khởi tạo từ lớp cha

                // Đăng ký lắng nghe sự kiện nhận danh sách bạn bè
                GameEvent.Instance.Subscribe<List<Friend>>(ListEvent.GetFriend.ToString(), Set);

                // Thêm sự kiện click cho nút gửi
                _Send.onClick.AddListener(SendToServer);

                // Gán sự kiện click cho từng tab tiêu đề
                foreach (var btn in _listTitle)
                    btn.button.onClick.AddListener(() => OnTabClicked(btn));

                // Mặc định chọn tab đầu tiên
                OnTabClicked(_listTitle[0]);
            }
            catch (Exception ex)
            {
                // Ghi log nếu có lỗi xảy ra trong quá trình khởi tạo
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Error on Init {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }


        #endregion

        #region Tab Switch

        /// <summary>
        /// Xử lý sự kiện khi người dùng nhấn vào một tab trong giao diện tiêu đề.
        /// Cập nhật trạng thái hiển thị tab, thiết lập dữ liệu tương ứng với tab được chọn.
        /// </summary>
        /// <param name="clicked">Đối tượng <see cref="TitleShop"/> được nhấn.</param>
        public void OnTabClicked(TitleShop clicked)
        {
            // Cập nhật màu sắc và trạng thái cho tất cả các tab
            for (int i = 0; i < _listTitle.Count; i++)
            {
                _listTitle[i]._icon.color = ReadColor.FromHex(_listTitle[i] == clicked ? ReadColor.Green : ReadColor.White);
                if (_listTitle[i] == clicked)
                {
                    _idTitle = i;
                    _TitleCurrent = clicked;
                }
            }

            // Ẩn UI chọn, xoá danh sách hiện tại
            UIManager.Instance.SelectUI(null);
            ClearList(_list);
            ClearList(_ListChat);
            _ListFriend.Clear();

            // Xử lý theo loại tab được chọn
            switch (_idTitle)
            {
                case 0: break; // Không làm gì
                case 1: CreateAllWorldChat(); break; // Tạo danh sách chat thế giới
                case 2: CreateAllPartyChat(); break; // Tạo danh sách chat tổ đội
                case 3: break; // Không làm gì
                case 4: GameServer.gI().SendFriend(0); break; // Gửi yêu cầu lấy danh sách bạn bè
                case 5: SetOther(_Liststranger); break; // Hiển thị danh sách người lạ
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

        /// <summary>
        /// Gửi nội dung chat từ ô nhập liệu lên server tùy theo loại tab hiện tại (thế giới, tổ đội, hoặc chat riêng).
        /// Sau khi gửi sẽ xóa nội dung trong ô nhập.
        /// </summary>
        public void SendToServer()
        {
            string text = InputField.text;

            switch (_idTitle)
            {
                case 1:
                    // Gửi tin nhắn chat thế giới
                    GameServer.gI().WorldChat(text);
                    break;

                case 2:
                    // Gửi tin nhắn trong tổ đội nếu đang ở trong party
                    if (GameData.Instance._DataMain._roleInParty != -1)
                    {
                        GameServer.gI().SendParty(7, text);
                        _messcurrent = new MessageChat();
                    }
                    break;

                case 4:
                case 5:
                    // Gửi tin nhắn chat riêng cho người chơi khác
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

            // Xóa nội dung trong ô nhập sau khi gửi
            InputField.text = string.Empty;
        }


        #endregion

        #region World Chat

        /// <summary>
        /// Thêm một tin nhắn mới vào danh sách chat thế giới.
        /// Nếu tab hiện tại là tab "Thế giới" và UI đang hoạt động, sẽ tạo panel hiển thị tin nhắn ngay.
        /// </summary>
        /// <param name="messageChat">Tin nhắn <see cref="MessageChat"/> cần thêm vào danh sách và hiển thị.</param>
        public void SetMessageWorldChat(MessageChat messageChat)
        {
            _ListMessWorldChat.Add(messageChat);

            if (_TitleCurrent == _listTitle[1] && gameObject.activeInHierarchy)
                CreatePanelChat(messageChat);
        }

        /// <summary>
        /// Hiển thị toàn bộ các tin nhắn đã lưu trong danh sách chat thế giới bằng cách tạo panel cho từng tin.
        /// Được gọi khi người dùng chuyển sang tab "Thế giới".
        /// </summary>
        public void CreateAllWorldChat()
        {
            foreach (var msg in _ListMessWorldChat)
                CreatePanelChat(msg);
        }


        #endregion

        #region Party Chat

        /// <summary>
        /// Thêm một tin nhắn mới vào danh sách chat tổ đội.
        /// Nếu tab hiện tại là tab "Tổ đội" và UI đang hiển thị, sẽ tạo panel hiển thị tin nhắn ngay lập tức.
        /// </summary>
        /// <param name="messageChat">Tin nhắn <see cref="MessageChat"/> cần thêm và hiển thị.</param>
        public void SetMessagePartyChat(MessageChat messageChat)
        {
            _ListMessPartyChat.Add(messageChat);

            if (_TitleCurrent == _listTitle[2] && gameObject.activeInHierarchy)
                CreatePanelChat(messageChat);
        }


        /// <summary>
        /// Hiển thị toàn bộ các tin nhắn đã lưu trong danh sách chat tổ đội bằng cách tạo panel cho từng tin.
        /// Được gọi khi người chơi chuyển sang tab "Tổ đội".
        /// </summary>
        public void CreateAllPartyChat()
        {
            foreach (var msg in _ListMessPartyChat)
                CreatePanelChat(msg);
        }


        #endregion

        #region Friend Chat

        /// <summary>
        /// Thêm một tin nhắn mới vào danh sách tin nhắn riêng với bạn bè.
        /// Nếu đang trò chuyện với người gửi tin nhắn, sẽ hiển thị tin nhắn ngay trên giao diện.
        /// </summary>
        /// <param name="messageChat">Tin nhắn <see cref="MessageChat"/> cần thêm vào danh sách trò chuyện.</param>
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


        /// <summary>
        /// Thêm một tin nhắn mới vào danh sách tin nhắn với người lạ.
        /// Nếu đang trò chuyện với người gửi tin nhắn, sẽ hiển thị tin nhắn ngay trên giao diện.
        /// </summary>
        /// <param name="messageChat">Tin nhắn <see cref="MessageChat"/> cần thêm vào danh sách trò chuyện người lạ.</param>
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


        /// <summary>
        /// Thiết lập danh sách bạn bè hiển thị trên giao diện và gán sự kiện mở khung chat khi người dùng chọn.
        /// Đồng thời đảm bảo rằng mỗi bạn bè đều có một mục <see cref="DataMessage"/> tương ứng để lưu tin nhắn.
        /// </summary>
        /// <param name="friends">Danh sách bạn bè cần hiển thị và xử lý.</param>
        public void Set(List<Friend> friends)
        {
            _ListFriend = friends;

            foreach (var friendData in friends)
            {
                // Tạo item hiển thị cho mỗi người bạn
                var friend = Instantiate(_itemPre, _content.transform);
                friend._friend = friendData;
                friend.Onset();
                friend.gameObject.SetActive(true);
                _list.Add(friend);

                // Kiểm tra và tạo dữ liệu tin nhắn tương ứng nếu chưa có
                var data = dataMessages.FirstOrDefault(x => x.id == friendData._id) ?? new DataMessage { id = friendData._id };
                if (!dataMessages.Contains(data)) dataMessages.Add(data);

                // Gán sự kiện click để mở khung chat với bạn
                friend.Button.onClick.AddListener(() =>
                {
                    _idPlayerSend = friend._friend._id;
                    OpenChatFriend(data);
                });
            }
        }


        /// <summary>
        /// Thiết lập danh sách người lạ hiển thị trong giao diện và gán sự kiện mở khung chat khi người dùng chọn.
        /// Mỗi người lạ sẽ được liên kết với một mục <see cref="DataMessage"/> trong danh sách tin nhắn riêng biệt.
        /// </summary>
        /// <param name="strangers">Danh sách người lạ cần hiển thị và xử lý.</param>
        public void SetOther(List<Friend> strangers)
        {
            foreach (var stranger in strangers)
            {
                // Tạo item hiển thị cho mỗi người lạ
                var friend = Instantiate(_itemPre, _content.transform);
                friend._friend = stranger;
                friend.Onset();
                friend.gameObject.SetActive(true);
                _list.Add(friend);

                // Kiểm tra và tạo dữ liệu tin nhắn tương ứng nếu chưa có
                var data = dataMessagesother.FirstOrDefault(x => x.id == stranger._id) ?? new DataMessage { id = stranger._id };
                if (!dataMessagesother.Contains(data)) dataMessagesother.Add(data);

                // Gán sự kiện click để mở khung chat với người lạ
                friend.Button.onClick.AddListener(() =>
                {
                    _idPlayerSend = friend._friend._id;
                    OpenChatOther(data);
                });
            }
        }


        /// <summary>
        /// Mở giao diện khung chat với một người bạn.
        /// Xoá danh sách chat hiện tại và hiển thị toàn bộ tin nhắn đã lưu với người bạn này.
        /// </summary>
        /// <param name="dataMessage">Dữ liệu tin nhắn <see cref="DataMessage"/> chứa các tin nhắn với người bạn.</param>
        public void OpenChatFriend(DataMessage dataMessage)
        {
            ClearList(_ListChat);
            foreach (var msg in dataMessage._message)
                CreatePanelChat(msg);
        }


        /// <summary>
        /// Mở giao diện khung chat với một người lạ.
        /// Xoá danh sách chat hiện tại và hiển thị toàn bộ tin nhắn đã lưu với người lạ này.
        /// </summary>
        /// <param name="dataMessage">Dữ liệu tin nhắn <see cref="DataMessage"/> chứa các tin nhắn với người lạ.</param>
        public void OpenChatOther(DataMessage dataMessage)
        {
            ClearList(_ListChat);
            foreach (var msg in dataMessage._message)
                CreatePanelChat(msg);
        }


        #endregion

        #region Panel Chat

        /// <summary>
        /// Tạo một panel hiển thị tin nhắn chat trên giao diện, tương ứng với một tin nhắn.
        /// Nếu tin nhắn là lời mời vào tổ đội và người chơi hiện tại đã trong party (vai trò khác 0), thì sẽ bỏ qua.
        /// </summary>
        /// <param name="messageChat">Đối tượng <see cref="MessageChat"/> chứa nội dung cần hiển thị.</param>
        public void CreatePanelChat(MessageChat messageChat)
        {
            // Nếu là lời mời vào party và người chơi đã có vai trò trong party → bỏ qua
            if (messageChat.IsInviteParty && GameData.Instance._DataMain._roleInParty != 0)
                return;

            // Chọn prefab hiển thị tùy theo người gửi (mình hay người khác)
            var prefab = (messageChat.id == GameData.Instance._DataMain._playerId) ? _PanelChatMe : _PanelChatOther;

            // Tạo panel và gán dữ liệu tin nhắn
            var chatPanel = Instantiate(prefab, _contentChatFriend.transform);
            chatPanel._m = messageChat;
            chatPanel.OnSet();
            chatPanel.gameObject.SetActive(true);

            // Thêm vào danh sách hiện tại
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
