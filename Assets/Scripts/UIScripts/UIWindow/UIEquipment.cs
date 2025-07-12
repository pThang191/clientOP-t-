using Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// Quản lý giao diện trang bị của nhân vật chính.
    /// Cho phép hiển thị, gỡ trang bị, và xử lý sự kiện liên quan.
    /// </summary>
    public class UIEquipment : MonoBehaviour
    {
        #region UI References

        [Title("Prefab & Text UI")]
        [Required, Tooltip("Prefab hiển thị item đã trang bị.")]
        public ItemBase _ItemEquipment;

        [Required] public TextMeshProUGUI _DesItem;
        [Required] public TextMeshProUGUI _NameItem;

        [Title("Danh sách slot trang bị")]
        [ListDrawerSettings(Expanded = true)]
        public List<ItemSlot> _listItemEquipment;
        public List<Item> _listItemSpaw;
        #endregion

        #region Runtime Data

        [FoldoutGroup("Runtime")]
        [ReadOnly] public Item _currentItemSelect = new();
        [FoldoutGroup("Runtime")]
        [ReadOnly] public ItemSlot _itemSlotCurrent;

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo, đăng ký sự kiện, và load danh sách item nếu có dữ liệu.
        /// </summary>
        public void Init()
        {
            try
            {
                GameEvent.Instance.Subscribe(ListEvent.UpdateItemBody.ToString(),UpdateItem);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);

                if (GameData.HasInstance)
                    LoadItemBody(GameData.Instance._DataMain, _listItemEquipment);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: UIEquipment", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.UpdateItemBody.ToString(), UpdateItem);
        }

        protected void OnEnable() { }
        protected void OnDisable() { }

        #endregion

        #region Core Logic

        /// <summary>
        /// Hiển thị popup xác nhận để tháo item hiện tại đang chọn.
        /// </summary>
        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy || _currentItemSelect._itemId == 0)
                return;

            var uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uIShowItem == null)
                return;

            var bn = uIShowItem.CreateButtonconfirm();
            bn._des.text = "Tháo Xuống";
            bn.button.onClick.AddListener(() =>
            {
                GameServer.gI().GetItem(3, (short)_currentItemSelect._template._typeBody);
                uIShowItem.CloseMe();
            });

            uIShowItem.OpenMe();
        }
        /// <summary>
        /// Update lại Inventory
        /// </summary>
        public void UpdateItem()
        {
            foreach (var item in _listItemEquipment)
            {
                if(item.ItemBase!=null)
                Destroy(item.ItemBase.gameObject);
                item.Item = new Item();
            }
            LoadItemBody(GameData.Instance._DataMain, _listItemEquipment);


        }
        /// <summary>
        /// Thêm item vào slot tương ứng khi nhận sự kiện thay đổi.
        /// </summary>
        public void AddItem(Item item)
        {
            int index = item._template._typeBody;

            // Xoá item cũ nếu có
            if (_listItemEquipment[index].ItemBase != null)
            {
                Destroy(_listItemEquipment[index].ItemBase.gameObject);
                GameData.Instance._DataMain._ListItemBody.Remove(_listItemEquipment[index].Item);
                _listItemEquipment[index].Item = new Item();
                //_DesItem.text = null;
                // _NameItem.text = null;
            }

            // Gán item mới
            if (item._itemId >= 0)
            {
                var newItem = Instantiate(_ItemEquipment, _listItemEquipment[index].transform);
                newItem._rectTransform.localPosition = Vector3.zero;
                newItem.gameObject.SetActive(true);
                newItem._item = item;
                newItem.OnInit();

                _listItemEquipment[index].Item = item;
                _listItemEquipment[index].ItemBase = newItem;
                GameData.Instance._DataMain._ListItemBody.Add(item);
            }
        }

        /// <summary>
        /// Load toàn bộ item từ CharData vào danh sách slot.
        /// </summary>
        public void LoadItemBody(CharData charData, List<ItemSlot> _listItemEquipment)
        {
            foreach (var item in charData._ListItemBody)
            {
                int index = item._template._typeBody;
                var newItem = Instantiate(_ItemEquipment, _listItemEquipment[index].transform);
                newItem._rectTransform.localPosition = Vector3.zero;
                newItem.gameObject.SetActive(true);
                newItem._item = item;
                newItem.OnInit();
                _listItemEquipment[index].Item = item;
                _listItemEquipment[index].ItemBase = newItem;
                _listItemSpaw.Add(item);
            }
        }

        /// <summary>
        /// Hiển thị thông tin vật phẩm và chuẩn bị để tháo.
        /// </summary>
        public void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            _itemSlotCurrent = itemSlot;

            if (item != null && item._itemId > 0)
            {
                _currentItemSelect = item;
                ShowUseItem();
            }
            else
            {
                _currentItemSelect = new Item();
            }
        }

        IEnumerator DelaySelect(GameObject target)
        {
            yield return null;
            EventSystem.current.SetSelectedGameObject(target);
        }

        #endregion

        #region Close

        /// <summary>
        /// Ẩn giao diện.
        /// </summary>
        public void Close()
        {
            gameObject.SetActive(false);
        }

        public void CloseMe()
        {
            // Reserved for future logic (nếu cần).
        }

        #endregion
    }
}
