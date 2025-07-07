using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// Giao diện quản lý danh sách bạn bè. Hiển thị danh sách, cho phép chọn bạn để tương tác.
    /// </summary>
    public class UIFriend : UIBase
    {
        #region UI References

        [Title("Prefab & Content")]
        [Required] public ItemSlotFriend _itemPre;

        [Required] public GameObject _content;

        #endregion

        #region Runtime Data

        [FoldoutGroup("Runtime")]
        [ReadOnly] public List<ItemSlotFriend> _list = new();

        [FoldoutGroup("Runtime")]
        [ShowInInspector, ReadOnly] public List<Friend> _ListFriend = new();

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI và đăng ký lắng nghe sự kiện danh sách bạn được server gửi về.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();
                GameEvent.Instance.Subscribe<List<Friend>>(ListEvent.GetFriend.ToString(), Set);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<List<Friend>>(ListEvent.GetFriend.ToString(), Set);
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        #endregion

        #region UIBase Overrides

        public override void Open() => base.Open();

        /// <summary>
        /// Đóng UI bạn bè, clear danh sách hiện tại.
        /// </summary>
        public override void Close()
        {
            base.Close();
            UIManager.Instance.SelectUI(null);

            foreach (var data in _list)
                Destroy(data.gameObject);

            _list.Clear();
            _ListFriend.Clear();

            gameObject.SetActive(false);
        }

        public override void CloseMe() => base.CloseMe();
        public override void OpenMe() => base.OpenMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        #endregion

        #region Friend Logic

        /// <summary>
        /// Thiết lập danh sách bạn bè từ server, tạo UI tương ứng cho từng người.
        /// </summary>
        /// <param name="friends">Danh sách bạn từ server.</param>
        public void Set(List<Friend> friends)
        {
            UIManager.Instance.SelectUI(null);

            foreach (var data in _list)
                Destroy(data.gameObject);

            _list.Clear();
            _ListFriend = friends;

            foreach (var friend in friends)
            {
                var slot = Instantiate(_itemPre, _content.transform);
                slot._friend = friend;
                slot.Onset();
                slot.gameObject.SetActive(true);

                slot.Button.onClick.AddListener(() => Onshow(friend));
                _list.Add(slot);
            }
        }

        /// <summary>
        /// Mở popup lựa chọn hành động với bạn được chọn.
        /// </summary>
        /// <param name="friend">Bạn bè được chọn.</param>
        public void Onshow(Friend friend)
        {
            var uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uIShowItem == null) return;

            void AddConfirm(string label, Action action)
            {
                var btn = uIShowItem.CreateButtonconfirm();
                btn._des.text = label;
                btn.button.onClick.AddListener(() =>
                {
                    uIShowItem.CloseMe();
                    UIDelaySystem.WaitUntil(() => !uIShowItem.gameObject.activeInHierarchy, action, this).Forget();
                });
            }

            AddConfirm("Xem Thông Tin", () => GameServer.gI().GetInfoPlayerOther(friend._id));
            AddConfirm("Chat Riêng", () => UIManager.Instance.Get<UIMessage>(WindowType.UI_Message).OpenMe());

            if (GameData.Instance._DataMain._roleInParty != -1)
            {
                AddConfirm("Mời Vào Tổ Đội", () =>
                {
                    // TODO: Logic mời tổ đội
                });
            }

            if (GameData.Instance._DataMain._roleInClan > 0)
            {
                AddConfirm("Mời Vào Gia Tộc", () =>
                {
                    // TODO: Logic mời gia tộc
                });
            }

            AddConfirm("Xóa Bạn", () => GameServer.gI().SendFriend(2, friend._id));
            uIShowItem.OpenMe();
        }

        #endregion
    }
}
