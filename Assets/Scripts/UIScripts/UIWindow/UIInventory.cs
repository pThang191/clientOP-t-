using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;
using System.Linq;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// Quản lý giao diện kho đồ trong game: hiển thị, thêm/xóa vật phẩm, xử lý các tương tác trên UI inventory.
    /// </summary>
    public class UIInventory : MonoBehaviour
    {
        /// <summary>Prefab cho ItemSlot (ô chứa item).</summary>
        [Title("Prefabs")]
        [Required]
        public ItemSlot _pre;

        /// <summary>Prefab cho ItemBase (hình ảnh vật phẩm hiển thị trong slot).</summary>
        [Required]
        public ItemBase _item;

        /// <summary>Danh sách các slot chứa item trên UI.</summary>
        [Title("Danh sách UI Slot")]
        [ListDrawerSettings(Expanded = true)]
        public List<ItemSlot> _itemSlotList;

        /// <summary>Danh sách các ItemBase hiển thị.</summary>
        [ListDrawerSettings(Expanded = true)]
        public List<ItemBase> _itemBaseSpawn;

        /// <summary>Container nội dung hiển thị các item.</summary>
        [Title("Container & Scroll")]
        [Required]
        public GameObject _conten;
        public RectTransform _panelYen;
        public RectTransform _panelLuongKhoa;
        public RectTransform _panelLuong;
        /// <summary>ScrollView của Inventory.</summary>
        [Required]
        public GameObject _ScolInventory;

        /// <summary>Nút sử dụng item.</summary>
        [Title("Button & Currency UI")]
        [Required]
        public Button _useItem;

        /// <summary>Text hiển thị lượng khóa.</summary>
        [Required]
        public TextMeshProUGUI _luongKhoa;

        /// <summary>Text hiển thị lượng.</summary>
        [Required]
        public TextMeshProUGUI _luong;

        /// <summary>Text hiển thị yên.</summary>
        [Required]
        public TextMeshProUGUI _yen;

        /// <summary>Text hiển thị tên item.</summary>
        [Title("Thông tin Item")]
        [Required]
        public TextMeshProUGUI _DesItem;

        /// <summary>Text hiển thị mô tả item.</summary>
        [Required]
        public TextMeshProUGUI _NameItem;

        /// <summary>Item hiện tại đang được chọn trên UI.</summary>
        [FoldoutGroup("Runtime Data")]
        [ReadOnly]
        public Item _currentItemSelect;

        /// <summary>Slot hiện tại đang chọn.</summary>
        [FoldoutGroup("Runtime Data")]
        [ReadOnly]
        public ItemSlot _itemSlotCurrent;

        /// <summary>Panel phụ (chưa dùng).</summary>
        [FoldoutGroup("Runtime Data")]
        [ReadOnly]
        public GameObject _view;
        [SerializeField] private Button _SortInventory;
        private readonly CultureInfo vi = new CultureInfo("vi-VN");

        /// <summary>Shortcut truy cập dữ liệu GameData.</summary>
        public GameData gameData => GameData.Instance;
        private UIManager uiManager => UIManager.Instance;
     

        /// <summary>Khởi tạo Inventory (đăng ký sự kiện, load dữ liệu ban đầu).</summary>
        [Button("Khởi tạo Inventory")]
        public void Init()
        {
            try
            {
                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe<Item>(ListEvent.AddItemInventory.ToString(), AddItem);
                GameEvent.Instance.Subscribe<Item>(ListEvent.RemoveItemInventory.ToString(), RemoveItem);
                GameEvent.Instance.Subscribe(ListEvent.UpdateItemBag.ToString(), UpdateInventory);
                _SortInventory.onClick.AddListener(() => { GameServer.gI().UpdateBag(); });
                if (GameData.HasInstance)
                {
                    _luongKhoa.text = $"Locked Berry: {GameData.Instance._DataMain._luongKhoa.ToString("N0", vi)}";
                    _luong.text = $"Berry: {GameData.Instance._DataMain._luong.ToString("N0", vi)}";
                    _yen.text = $"Gold: {GameData.Instance._DataMain._yen.ToString("N0", vi)}";
                    uiManager.CreateItemInventory(_conten, _itemSlotList);
                    UpdateInventory();
                }
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi khởi tạo UIInventory", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        /// <summary>Cập nhật hiển thị số dư tiền tệ trên UI khi có thay đổi.</summary>
        private void UpdateCurrency()
        {
            uiManager.UpdateCurrency(_luongKhoa, _yen, _luong);
           
        }

        public void SetLayout()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelYen);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelLuongKhoa);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelLuong);
        }
        public void CleanAllData()
        {
            foreach (var item in _itemSlotList)
            {              
                item.Item=new Item();
                item.ItemBase.gameObject.SetActive(false);
            }
        }
        public void UpdateInventory()
        {
            uiManager.SelectUI(null);
            if(_itemSlotList.Count< gameData._DataMain._bagLenght)
            {
                uiManager.CreateSlotList(_conten, _itemSlotList);
            }
            CleanAllData();
            for (int i=0;i< gameData._DataMain._listItemBag.Count;i++)
            {
                var data = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                if (data != null)
                {
                    var it = data._ListItemSend.FirstOrDefault(x => x._indexUI == gameData._DataMain._listItemBag[i]._indexUI && x._itemId== gameData._DataMain._listItemBag[i]._itemId);
                    if (it != null) continue;
                    if (_itemSlotList.Count >= i)
                    {
                        var xz = gameData._DataMain._listItemBag[i];
                        var value = _itemSlotList[i].ItemBase;
                        _itemSlotList[i].Item = xz;
                        value._item = xz;
                        value.gameObject.SetActive(true);
                        if (xz._quantity > 0)
                        {
                            value.OnInit();
                        }
                    }
                }
                else
                {
                    if (_itemSlotList.Count >= i)
                    {
                        var xz = gameData._DataMain._listItemBag[i];
                        var value = _itemSlotList[i].ItemBase;
                        _itemSlotList[i].Item = xz;
                        value._item = xz;
                        value.gameObject.SetActive(true);
                        if (xz._quantity > 0)
                        {
                            value.OnInit();
                        }
                    }
                }
               
               
               



            }        
        }
        /// <summary>Thêm vật phẩm vào inventory.</summary>
        /// <param name="item">Item cần thêm.</param>
        public void AddItem(Item item)
        {
            if (_itemSlotList[item._indexUI].ItemBase != null)
            {
                var newItem = _itemSlotList[item._indexUI].ItemBase;
                newItem.transform.SetAsFirstSibling();
                newItem._rectTransform.localPosition = Vector3.zero;
                newItem.gameObject.SetActive(true);
                newItem._item = item;
                newItem.OnInit();
                _itemSlotList[item._indexUI].Item = item;
                _currentItemSelect = null;
                UIManager.Instance.SelectUI(null);
            }

                           
        }

        /// <summary>Xóa vật phẩm khỏi inventory.</summary>
        /// <param name="item">Item cần xóa.</param>
        public void RemoveItem(Item item)
        {
            if (_itemSlotList[item._indexUI].ItemBase != null)
            {
                _itemSlotList[item._indexUI].ItemBase.gameObject.SetActive(false);
                _itemSlotList[item._indexUI].Item = new Item();
                _currentItemSelect = null;
                UIManager.Instance.SelectUI(null);

              /*  int index = GameData.Instance._DataMain._listItemBag.FindIndex(x => x._indexUI == item._indexUI);
                if (index >= 0)
                    GameData.Instance._DataMain._listItemBag.RemoveAt(index);*/
            }
            GameEvent.Instance.Trigger(ListEvent.UpdatePoint.ToString());
        }

        /// <summary>Hiển thị popup chọn thao tác trên item (sử dụng/xóa).</summary>
       

        /// <summary>Hiển thị thông tin chi tiết item khi click chọn.</summary>
        /// <param name="sb">StringBuilder mô tả (chưa dùng)</param>
        /// <param name="item">Item hiển thị</param>
        /// <param name="skill">Skill (nếu có)</param>
        /// <param name="itemSlot">Slot chứa item</param>
        public void ShowInfoItem(System.Text.StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            _itemSlotCurrent = itemSlot;
            if (_itemSlotCurrent != null && item._itemId > 0)
            {
                _currentItemSelect = item;
               
            }
        }

        /// <summary>Hỗ trợ chọn slot trên EventSystem.</summary>
        public void SelectItemSlot(GameObject itemSlot)
        {
            StartCoroutine(DelaySelect(itemSlot));
        }

        private IEnumerator DelaySelect(GameObject go)
        {
            yield return null;
            EventSystem.current.SetSelectedGameObject(go);
        }

        /// <summary>Đóng cửa sổ inventory.</summary>
        public void Close()
        {
            gameObject.SetActive(false);
            _useItem.gameObject.SetActive(false);
            UIManager.Instance.SelectUI(null);
        }

        /// <summary>Huỷ đăng ký sự kiện khi object bị huỷ.</summary>
        protected void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe<Item>(ListEvent.AddItemInventory.ToString(), AddItem);
            GameEvent.Instance.Unsubscribe<Item>(ListEvent.RemoveItemInventory.ToString(), RemoveItem);
        }
    }
}
