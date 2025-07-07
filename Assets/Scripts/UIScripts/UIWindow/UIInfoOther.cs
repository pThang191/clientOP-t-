using Data;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// UI hiển thị thông tin người chơi khác (xem profile người khác).
    /// Cho phép xem các chỉ số cơ bản, trang bị, mô tả item chi tiết.
    /// </summary>
    public class UIInfoOther : UIBase
    {
        #region UI References

        [Title("📊 Thông Tin Hiển Thị")]
        [LabelText("Thông tin nhân vật")]
        public TextMeshProUGUI _textInfo;

        [LabelText("Khung vật phẩm khi click")]
        public ItemBase _ItemEquipment;

        [LabelText("Mô tả item đang chọn")]
        public TextMeshProUGUI _DesItem;

        [LabelText("Danh sách các slot trang bị")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<ItemSlot> _listItemEquipment;

        #endregion

        #region Runtime Data

        [Title("🗃️ Dữ Liệu Tạm Thời")]

        [ReadOnly, ShowInInspector]
        [LabelText("Item Đang Chọn")]
        public Item _currentItemSelect;

        [ReadOnly, ShowInInspector]
        [LabelText("Slot Đang Chọn")]
        public ItemSlot _itemSlotCurrent;

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI và đăng ký sự kiện lắng nghe dữ liệu từ server.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();

                // Đăng ký lắng nghe sự kiện khi có dữ liệu nhân vật khác gửi về
                GameEvent.Instance.Subscribe<CharData>(ListEvent.GetInforOther.ToString(), LoadInfoPlayer);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi khởi tạo {WindowType}:", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<CharData>(ListEvent.GetInforOther.ToString(), LoadInfoPlayer);
        }

        #endregion

        #region UIBase Overrides

        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();

        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        /// <summary>
        /// Override hiển thị thông tin item khi click vào item khác.
        /// </summary>
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);

            _itemSlotCurrent = itemSlot;

            if (sb != null)
            {
                _DesItem.text = sb.ToString();
                _currentItemSelect = item;
            }
            else
            {
                _DesItem.text = "Chọn một vật phẩm để xem thông tin!";
                _currentItemSelect = null;
            }
        }

        #endregion

        #region Logic

        /// <summary>
        /// Nhận dữ liệu từ server và load toàn bộ thông tin nhân vật khác.
        /// </summary>
        public void LoadInfoPlayer(CharData charData)
        {
            // TODO: Có thể tái sử dụng UIInfoPlayer tạo text mô tả tổng thể

            // Ví dụ đơn giản gán text sơ bộ (sau này sẽ format đầy đủ hơn):
            _textInfo.text = $"Tên: {charData._namePlayer}\nLevel: {charData._level}\nLực chiến: {charData._level}";

            // Load danh sách trang bị (nếu có):
           /* if (charData._ListItemBody != null)
            {
                for (int i = 0; i < _listItemEquipment.Count; i++)
                {
                    if (i < charData._ListItemBody.Count)
                        _listItemEquipment[i].OnItemInit(charData._ListItemBody[i]);
                    else
                        _listItemEquipment[i].ClearItem();
                }
            }*/

            OpenMe();
        }

        #endregion
    }
}
