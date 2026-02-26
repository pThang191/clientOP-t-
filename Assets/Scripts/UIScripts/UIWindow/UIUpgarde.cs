using DG.Tweening;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace UIScripts.UIWindow
{
    public enum TypeUpgarade
    {
        FrameUpgrageItem,
        FrameUpgrageStone,
        FramePunchingEquipment,
        FrameGemStone,
        FrameUpgrageDevilFruit
    }
    public class UIUpgarde : UIBase
    {
       
        // ---------------------- Prefab ----------------------

        [Header("Prefab")]
        /// <summary>
        /// Prefab cho item nâng cấp hiển thị trong UI.
        /// </summary>
        public ItemUpgrade _itemUpgradePre;
        public RectTransform backGround;
        /// <summary>
        /// Prefab của khung hiển thị một item slot.
        /// </summary>
        public ItemSlot _itemSlot;

        // ------------------- GameObject ---------------------

        [Header("GameObject")]
        /// <summary>
        /// Tiêu đề khung shop (ví dụ: shop vật phẩm).
        /// </summary>
        public TitleShop _inventory;

        /// <summary>
        /// Tiêu đề khung nâng cấp.
        /// </summary>
        public TitleShop _titleUpgrade;

        /// <summary>
        /// Khung chứa nội dung nâng cấp item.
        /// </summary>
        public GameObject _contenUpgrage;

        /// <summary>
        /// Khung chứa nội dung của tiêu đề shop.
        /// </summary>
        public GameObject _contenTitleShop;

        /// <summary>
        /// Danh sách các button shop hiển thị (tiêu đề).
        /// </summary>
        public List<TitleShop> _listButtonShop;

        /// <summary>
        /// Danh sách các GameObject content để hiển thị các mục trong shop hoặc nâng cấp.
        /// </summary>
        public List<GameObject> _listContent;

        // ---------------------- Other -----------------------

        [Header("Other")]
        /// <summary>
        /// Text số lượng khóa.
        /// </summary>
        public TextMeshProUGUI _luongkhoa;

        /// <summary>
        /// Text số lượng lượng (tiền tệ trong game).
        /// </summary>
        public TextMeshProUGUI _luong;

        /// <summary>
        /// Text số lượng yên.
        /// </summary>
        public TextMeshProUGUI _yen;

        /// <summary>
        /// Text mô tả vật phẩm.
        /// </summary>
        public TextMeshProUGUI _Des;

        /// <summary>
        /// Tên vật phẩm đang chọn.
        /// </summary>
        public TextMeshProUGUI _NameItem;

        /// <summary>
        /// Mô tả của mục shop.
        /// </summary>
        public TextMeshProUGUI _DesShop;

        /// <summary>
        /// Nút bắt đầu nâng cấp.
        /// </summary>
        public Button _StartUpgrage;

        /// <summary>
        /// Giao diện hiển thị shop.
        /// </summary>
        public GameObject _viewShop;

        /// <summary>
        /// Thành phần cuộn trong UI (ScrollRect).
        /// </summary>
        public ScrollRect _scrollRect;

        // ----------------- Danh sách nâng cấp ---------------

        [Header("Upgrade")]
        /// <summary>
        /// Danh sách item gốc được sử dụng để nâng cấp.
        /// </summary>
        public List<ItemBase> _listItemBaseUpgrade;

        /// <summary>
        /// Danh sách item sẽ gửi để nâng cấp.
        /// </summary>
        public List<Item> _ListItemSend;

        /// <summary>
        /// Loại nâng cấp hiện tại.
        /// </summary>
        public TypeUpgarade _TypeUpgarade;

        /// <summary>
        /// Các loại nâng cấp chính (thường để lựa chọn UI).
        /// </summary>
        public List<UpgradeType> updateTypes;

        /// <summary>
        /// Các loại nâng cấp phụ (dự phòng hoặc nhóm nâng cấp khác).
        /// </summary>
        public List<UpgradeType> updateTypes2;

        /// <summary>
        /// Chỉ số loại nâng cấp đang được chọn.
        /// </summary>
        public int _typeSend;

        // ------------------- Frame Nâng cấp Item ------------

        [Header("FrameUpgrageItem")]
        /// <summary>
        /// Item đang được nâng cấp.
        /// </summary>
        public ItemSlot _ItemUpgrage;

        /// <summary>
        /// Tên của item.
        /// </summary>
        public TextMeshProUGUI _nameItem;

        /// <summary>
        /// Slot chứa đá may mắn.
        /// </summary>
        public ItemSlot _luckyStone;

        /// <summary>
        /// Slot chứa đá nâng cấp.
        /// </summary>
        public ItemSlot _UpgrageStone;

        /// <summary>
        /// Slot chứa đá bảo vệ.
        /// </summary>
        public ItemSlot _ProtectionStone;

        /// <summary>
        /// Thông tin chỉ số item cũ.
        /// </summary>
        public TextMeshProUGUI _InfoUpgradeItemOld;

        /// <summary>
        /// Thông tin chỉ số item mới sau nâng cấp.
        /// </summary>
        public TextMeshProUGUI _InfoUpgradeItemNew;

        /// <summary>
        /// Số tiền cần để nâng cấp.
        /// </summary>
        public TextMeshProUGUI _beriUpdateItem;

        /// <summary>
        /// Tỉ lệ thành công của nâng cấp.
        /// </summary>
        public TextMeshProUGUI _rateUpgradeItem;

        /// <summary>
        /// Số lượng đá nâng cấp cần thiết.
        /// </summary>
        public TextMeshProUGUI _StoneUpgrateItemNeed;

        /// <summary>
        /// Số lượng đá nâng cấp yêu cầu.
        /// </summary>
        public int _StoneNeed;

        // --------------- Frame Nâng cấp Đá ------------------

        [Header("FrameUpgrageStone")]
        /// <summary>
        /// Slot chứa đá hiện tại.
        /// </summary>
        public ItemSlot _Stone;

        /// <summary>
        /// Slot chứa đá mới.
        /// </summary>
        public ItemSlot _StoneNew;

        /// <summary>
        /// Số lượng đá.
        /// </summary>
        public int _QuantityStone;

        /// <summary>
        /// Giá tiền nâng cấp đá.
        /// </summary>
        public TextMeshProUGUI _goldStone;

        /// <summary>
        /// Tỉ lệ thành công nâng cấp đá.
        /// </summary>
        public TextMeshProUGUI _rateStone;

        /// <summary>
        /// Hiển thị số lượng đá.
        /// </summary>
        public TextMeshProUGUI _quantityStone;

        // ----------- Frame Đục Lỗ Trang Bị ------------------

        [Header("FramePunchingEquipment")]
        /// <summary>
        /// Vật phẩm cần đục lỗ.
        /// </summary>
        public ItemSlot _itemPunchingEquipment;

        /// <summary>
        /// Giá đục lỗ.
        /// </summary>
        public TextMeshProUGUI _goldPuching;

        /// <summary>
        /// Tỉ lệ thành công khi đục.
        /// </summary>
        public TextMeshProUGUI _ratePuching;

        // ----------------- Frame Gắn Đá ---------------------

        [Header("FrameGemStone")]
        /// <summary>
        /// Vật phẩm cần gắn đá.
        /// </summary>
        public ItemSlot _itemGemStone;

        /// <summary>
        /// Đá quý để gắn.
        /// </summary>
        public ItemSlot _GemStone;

        /// <summary>
        /// Danh sách item có thể nâng cấp hiện ra.
        /// </summary>
        public List<Item> _listitemUpGradeShow;

        /// <summary>
        /// Danh sách item còn lại (không nâng cấp).
        /// </summary>
        public List<Item> _listitemOtherShow;

        /// <summary>
        /// Danh sách item base nâng cấp đang hiển thị.
        /// </summary>
        public List<ItemBase> _listItemBaseUPgradeShow;

        /// <summary>
        /// Danh sách item base còn lại.
        /// </summary>
        public List<ItemBase> _listItemBaseotherShow;

        /// <summary>
        /// Danh sách item slot nâng cấp đang hiển thị.
        /// </summary>
        public List<ItemSlot> _listItemSlotUPgradeShow;

        /// <summary>
        /// Danh sách item slot khác.
        /// </summary>
        public List<ItemSlot> _listItemSlototherShow;
        [Header("FrameUpgrageDevilFruit")]
        public ItemSlot _DevilFruit;
        public ItemSlot _StoneDevil;
        public TextMeshProUGUI _percentDevil;
        public int _numberStoneDevilNeed;
        public Slider _sliderDevil;

        // ---------------- Content cho UI --------------------

        [Header("ContentUpgrade2")]
        /// <summary>
        /// Khung chứa item nâng cấp.
        /// </summary>
        public GameObject _contenUpgradeItem1;

        /// <summary>
        /// Khung chứa item nâng cấp thứ 2.
        /// </summary>
        public GameObject _contenUpgradeItem2;

        /// <summary>
        /// Khung nâng cấp đá.
        /// </summary>
        public GameObject _contenUpgradeStone;

        /// <summary>
        /// Khung đục lỗ vật phẩm.
        /// </summary>
        public GameObject _contenPuchingItem;

        /// <summary>
        /// Khung đá bảo vệ bên trái.
        /// </summary>
        public GameObject _conten_ProtectionStone1;

        /// <summary>
        /// Khung đá bảo vệ bên phải.
        /// </summary>
        public GameObject _conten_ProtectionStone2;
        public GameObject _conten_DevilFruit1;
        public GameObject _conten_DevilFruit2;
        // -------------------- Data --------------------------

        /// <summary>
        /// Truy cập dữ liệu game hiện tại.
        /// </summary>
        public GameData gameData => GameData.Instance;
        #region UpdateItemShow
        /// <summary>
        /// Cập nhật lại danh sách hiển thị item trong UI nâng cấp,
        /// gồm các item khả dụng và item khác.
        /// </summary>
        public void UpdateItemShow()
        {
            var itemBag = GameData.Instance._DataMain._listItemBag;

            // 1. Gỡ bỏ các item đã bị xóa khỏi túi khỏi danh sách hiển thị nâng cấp
            List<ItemSlot> removeUpgradeSlots = new List<ItemSlot>();
            foreach (var slot in _listItemSlotUPgradeShow)
            {
                var match = itemBag.FirstOrDefault(x => x._indexUI == slot.Item._indexUI);
                if (match != null)
                {
                    slot.Item = match; // Cập nhật lại thông tin mới
                }
                else
                {
                    removeUpgradeSlots.Add(slot);
                }
            }
            foreach (var slot in removeUpgradeSlots)
            {
                _listitemUpGradeShow.Remove(slot.Item);
                _listItemBaseUPgradeShow.Remove(slot.ItemBase);
                slot.ItemBase.gameObject.SetActive(false);
            }

            // 2. Gỡ bỏ item không tồn tại khỏi danh sách "other"
            List<ItemSlot> removeOtherSlots = new List<ItemSlot>();
            foreach (var slot in _listItemSlototherShow)
            {
                var match = itemBag.FirstOrDefault(x => x._indexUI == slot.Item._indexUI);
                if (match != null)
                {
                    slot.Item = match;
                    var upgrade = slot.ItemBase.GetComponent<ItemUpgrade>();
                    if (upgrade != null)
                    {
                        upgrade._textInfo.text = match._quantity.ToString();
                    }
                }
                else
                {
                    removeOtherSlots.Add(slot);
                }
            }
            foreach (var slot in removeOtherSlots)
            {
                _listitemOtherShow.Remove(slot.Item);
                _listItemBaseotherShow.Remove(slot.ItemBase);
                slot.ItemBase.gameObject.SetActive(false);
            }

            // 3. Duyệt lại toàn bộ item trong túi để thêm mới
            foreach (var item in itemBag)
            {
                bool inUpgrade = _listitemUpGradeShow.Any(i => i._indexUI == item._indexUI);
                bool inOther = _listitemOtherShow.Any(i => i._indexUI == item._indexUI);

                if (!inUpgrade && !inOther)
                {
                    var template = item._template;
                    var type = template._type;
                    var typeBody = template._typeBody;

                    bool isUpgrade = false;
                    bool isOther = false;

                    // Xác định item thuộc nhóm nào dựa trên kiểu nâng cấp
                    switch (_TypeUpgarade)
                    {
                        case TypeUpgarade.FrameUpgrageStone:
                            if (type is 8 or 10 or 11) isOther = true;
                            break;

                        case TypeUpgarade.FrameUpgrageItem:
                            if (type >= 1 && type <= 6) isUpgrade = true;
                            if (type is 8 or 10 or 11) isOther = true;
                            break;

                        case TypeUpgarade.FramePunchingEquipment:
                            if (type >= 1 && type <= 6) isUpgrade = true;
                            break;

                        case TypeUpgarade.FrameGemStone:
                            if (typeBody != -1) isUpgrade = true;
                            if (type == 16) isOther = true;
                            break;
                        case TypeUpgarade.FrameUpgrageDevilFruit:
                            break;
                    }

                    if (isUpgrade) _listitemUpGradeShow.Add(item);
                    if (isOther) _listitemOtherShow.Add(item);

                    // Xác định khung chứa UI tương ứng để khởi tạo slot
                    GameObject container1 = null;
                    GameObject container2 = null;
                    switch (_TypeUpgarade)
                    {
                        case TypeUpgarade.FrameUpgrageStone:
                            container1 = _contenUpgradeStone;
                            break;
                        case TypeUpgarade.FrameUpgrageItem:
                            container1 = _contenUpgradeItem2;
                            container2 = _contenUpgradeItem1;
                            break;
                        case TypeUpgarade.FramePunchingEquipment:
                            container2 = _contenPuchingItem;
                            break;
                        case TypeUpgarade.FrameGemStone:
                            container1 = _conten_ProtectionStone2;
                            container2 = _conten_ProtectionStone1;
                            break;
                        case TypeUpgarade.FrameUpgrageDevilFruit:
                            break;
                    }

                    // Thêm slot mới vào danh sách hiển thị (dành cho item "other")
                    if (isOther)
                    {
                        ItemSlot itemSlot = null;

                        foreach (var data in _listItemSlototherShow)
                        {
                            if (!data.ItemBase.gameObject.activeInHierarchy)
                            {
                                switch (_TypeUpgarade)
                                {
                                    case TypeUpgarade.FrameUpgrageStone:
                                        if (data.Item._indexUI != _StoneNew.Item._indexUI)
                                        {
                                            if (data.Item._itemId < 0)
                                            {
                                                itemSlot = data;
                                                var upgrade = itemSlot.ItemBase.GetComponent<ItemUpgrade>();
                                                upgrade._rectTransform.anchoredPosition = Vector2.zero;
                                                itemSlot.Item = item;
                                                upgrade._textInfo.text = item._quantity.ToString();
                                                upgrade._textInfo.gameObject.SetActive(true);
                                                upgrade.gameObject.SetActive(true);
                                                return;
                                            }
                                        }
                                        break;
                                }
                            }
                        }

                        if (itemSlot is null)
                        {
                            // Tạo mới ItemSlot nếu không tái sử dụng được
                            var slot = Instantiate(_itemSlot, container1.transform);
                            var upgrade = slot.ItemBase.GetComponent<ItemUpgrade>();
                            upgrade._rectTransform.anchoredPosition = Vector2.zero;
                            slot.Item = item;
                            upgrade._textInfo.text = item._quantity.ToString();
                            upgrade._textInfo.gameObject.SetActive(true);
                            slot.gameObject.SetActive(true);
                            upgrade.gameObject.SetActive(true);
                            _listItemSlototherShow.Add(slot);
                        }
                    }
                }
            }
        }
        #endregion
        #region Create Item To Conten
        /// <summary>
        /// Tạo danh sách hiển thị các item phù hợp với loại nâng cấp hiện tại.
        /// Bao gồm cả danh sách chính (nâng cấp) và phụ (nguyên liệu, đá...).
        /// </summary>
        public void Create()
        {
            // Duyệt toàn bộ item trong túi và phân loại dựa vào TypeUpgarade
            foreach (var data in GameData.Instance._DataMain._listItemBag)
            {
                var template = data._template;
                var type = template._type;
                var typeBody = template._typeBody;

                switch (_TypeUpgarade)
                {
                    case TypeUpgarade.FrameUpgrageStone:
                        if (type is 8 or 10 or 11)
                            _listitemOtherShow.Add(data);
                        break;

                    case TypeUpgarade.FrameUpgrageItem:
                        if (type >= 1 && type <= 6)
                            _listitemUpGradeShow.Add(data);
                        if (type is 8 or 10 or 11)
                            _listitemOtherShow.Add(data);
                        break;

                    case TypeUpgarade.FramePunchingEquipment:
                        if (typeBody >= 1 && typeBody <= 6)
                            _listitemUpGradeShow.Add(data);
                        break;

                    case TypeUpgarade.FrameGemStone:
                        if (typeBody != -1)
                            _listitemUpGradeShow.Add(data);
                        if (type == 16)
                            _listitemOtherShow.Add(data);
                        break;
                    case TypeUpgarade.FrameUpgrageDevilFruit:
                        if (type is 19)
                        {
                            _listitemUpGradeShow.Add(data);
                        }
                        if (type is 21 or 22)
                        {
                            _listitemOtherShow.Add(data);
                        }
                        break;
                }
            }

            // Xác định các container tương ứng
            GameObject vbn = new GameObject();
            GameObject vbn2 = new GameObject();

            switch (_TypeUpgarade)
            {
                case TypeUpgarade.FrameUpgrageStone:
                    vbn = _contenUpgradeStone;
                    break;
                case TypeUpgarade.FrameUpgrageItem:
                    vbn = _contenUpgradeItem2;
                    vbn2 = _contenUpgradeItem1;
                    break;
                case TypeUpgarade.FramePunchingEquipment:
                    vbn2 = _contenPuchingItem;
                    break;
                case TypeUpgarade.FrameGemStone:
                    vbn = _conten_ProtectionStone2;
                    vbn2 = _conten_ProtectionStone1;
                    break;
                case TypeUpgarade.FrameUpgrageDevilFruit:
                    vbn2 = _conten_DevilFruit1;
                    vbn = _conten_DevilFruit2;
                    break;
            }

            // Tạo slot cho item "other"
            foreach (var item in _listitemOtherShow)
            {
                var slot = Instantiate(_itemSlot, vbn.transform);
                var upgrade = slot.ItemBase.GetComponent<ItemUpgrade>();
                upgrade._rectTransform.localPosition = Vector3.zero;
                slot.Item = item;
                upgrade._textInfo.text = $"{item._quantity}";
                upgrade._textInfo.gameObject.SetActive(true);
                slot.gameObject.SetActive(true);
                upgrade.gameObject.SetActive(true);
                _listItemSlototherShow.Add(slot);
            }

            // Tạo slot cho item chính (nâng cấp)
            foreach (var item in _listitemUpGradeShow)
            {
                var slot = Instantiate(_itemSlot, vbn2.transform);
                var upgrade = slot.ItemBase.GetComponent<ItemUpgrade>();
                upgrade._rectTransform.localPosition = Vector3.zero;
                slot.Item = item;
                slot.gameObject.SetActive(true);
                upgrade.gameObject.SetActive(true);
                _listItemSlotUPgradeShow.Add(slot);
            }

            // Tạo thêm slot trống để đủ 30 slot hiển thị
            if (_listItemSlototherShow.Count < 30)
            {
                for (int i = _listItemSlototherShow.Count; i < 30; i++)
                {
                    var slot = Instantiate(_itemSlot, vbn.transform);
                    slot.gameObject.SetActive(true);
                    slot.Item = new Item(); // slot rỗng
                    _listItemSlototherShow.Add(slot);
                }
            }

            if (_listItemSlotUPgradeShow.Count < 30)
            {
                for (int i = _listItemSlotUPgradeShow.Count; i < 30; i++)
                {
                    var slot = Instantiate(_itemSlot, vbn2.transform);
                    slot.gameObject.SetActive(true);
                    slot.Item = new Item(); // slot rỗng
                    _listItemSlotUPgradeShow.Add(slot);
                }
            }
        }
        #endregion
        #region AddItemToUpgrade
        /// <summary>
        /// Xử lý khi người chơi chọn 1 item để nâng cấp.
        /// Gửi vào khung chính và xóa khỏi danh sách hiện.
        /// </summary>
        public void AddItemToUpgrade(Item item)
        {
            UIManager.Instance.SelectUI(null); // Tắt UI chọn khác (nếu có)

            if (!CheckType(item)) return; // Kiểm tra hợp lệ theo loại nâng cấp

            // Gọi hàm tương ứng với loại nâng cấp
            switch (_TypeUpgarade)
            {
                case TypeUpgarade.FrameUpgrageStone:
                    AddItemMainStone(item); break;
                case TypeUpgarade.FrameUpgrageItem:
                    AddItemToMainUpgrage(item); break;
                case TypeUpgarade.FramePunchingEquipment:
                    AddItemToPunchingEquipment(item); break;
                case TypeUpgarade.FrameGemStone:
                    AddItemToGem(item); break;
                case TypeUpgarade.FrameUpgrageDevilFruit:
                    AddItemToStoneDevil(item);
                    break;
            }

            // Loại bỏ khỏi danh sách hiển thị
            RemoveItem(item);

            // UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.RemoveItem(item);
        }
        #endregion
        #region RemoveItem
        /// <summary>
        /// Ẩn một item khỏi giao diện hiển thị khi người chơi đã chọn để nâng cấp.
        /// Tắt UI tương ứng nếu tìm thấy.
        /// </summary>
        public void RemoveItem(Item item)
        {
            // Tìm trong danh sách slot nâng cấp chính
            foreach (var data in _listItemSlotUPgradeShow)
            {
                if (data.Item._indexUI == item._indexUI && data.ItemBase != null)
                {
                    data.ItemBase.gameObject.SetActive(false); // Ẩn khung hiển thị
                    UIManager.Instance.SelectUI(null); // Reset chọn UI
                    break;
                }
            }

            // Tìm trong danh sách slot phụ (đá, nguyên liệu...)
            foreach (var data in _listItemSlototherShow)
            {
                if (data.Item._indexUI == item._indexUI && data.ItemBase != null)
                {
                    data.ItemBase.gameObject.SetActive(false); // Ẩn khung
                    var itemUpgrade = data.ItemBase.GetComponent<ItemUpgrade>();
                    if (itemUpgrade != null)
                    {
                        itemUpgrade._textInfo.gameObject.SetActive(false); // Ẩn số lượng hiển thị
                    }
                    UIManager.Instance.SelectUI(null); // Reset chọn UI
                    break;
                }
            }
        }
        #endregion
        #region AddItemToSlot
        /// <summary>
        /// Bật lại hiển thị của một item trong UI (khi item được trả lại sau khi gỡ nâng cấp).
        /// Cập nhật lại thông tin số lượng.
        /// </summary>
        public void AddItemToSlot(Item item)
        {
            // Bật lại item trong danh sách slot nâng cấp chính
            foreach (var data in _listItemSlotUPgradeShow)
            {
                if (data.Item._indexUI == item._indexUI && data.ItemBase != null)
                {
                    data.ItemBase.gameObject.SetActive(true);
                    data.ItemBase.OnInit(); // Cập nhật lại UI
                    UIManager.Instance.SelectUI(null);
                    break;
                }
            }

            // Bật lại item trong danh sách slot khác
            foreach (var data in _listItemSlototherShow)
            {
                if (data.Item._indexUI == item._indexUI && data.ItemBase != null)
                {
                    data.ItemBase.gameObject.SetActive(true);

                    var itemUpgrade = data.ItemBase.GetComponent<ItemUpgrade>();
                    if (itemUpgrade != null)
                    {
                        itemUpgrade._textInfo.gameObject.SetActive(true);

                        // Cập nhật số lượng thực tế từ itemBag
                        foreach (var data1 in gameData._DataMain._listItemBag)
                        {
                            if (data1._indexUI == item._indexUI)
                            {
                                data.Item = data1;
                                data.ItemBase._item = data1;
                                itemUpgrade._textInfo.text = $"{data1._quantity}";
                            }
                        }
                    }

                    data.ItemBase.OnInit(); // Gọi lại khởi tạo
                    UIManager.Instance.SelectUI(null);
                    break;
                }
            }
        }
        #endregion
        #region
        /// <summary>
        /// Tạo UI hiển thị nâng cấp cho item và gán vào slot truyền vào.
        /// Đồng thời thêm vào danh sách gửi và xóa khỏi túi.
        /// </summary>
        /// <param name="slot">Slot được sử dụng để hiển thị.</param>
        /// <param name="item">Item cần nâng cấp.</param>
        private void CreateAndAssignUpgradeItem(ItemSlot slot, Item item)
        {
            // Tạo mới UI nâng cấp từ prefab
            var newItemUI = Instantiate(_itemUpgradePre, slot.transform);
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);

            // Gán vào slot
            slot.ItemBase = newItemUI;
            slot.Item = item;

            // Thêm vào danh sách xử lý nâng cấp
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);

            // Xóa khỏi túi
            GameData.Instance._DataMain._listItemBag.Remove(item);

            // Gửi sự kiện để cập nhật UI khác
            GameEvent.Instance.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);
        }
        #endregion
        //add Item to MainSlot



        #region CheckTypeItem
        /// <summary>
        /// Kiểm tra xem một item có hợp lệ để thêm vào danh sách nâng cấp không,
        /// dựa trên `_typeSend` và số lượng đã thêm.
        /// </summary>
        /// <param name="item">Item cần kiểm tra</param>
        /// <param name="isCH">Cờ chỉ định kiểm tra đặc biệt (ví dụ: từ thao tác đổi khác thường)</param>
        /// <returns>True nếu item hợp lệ, ngược lại false</returns>
        public bool CheckType(Item item, bool isCH = false)
        {
            var template = item._template;
            var type = template._type;
            var typeBody = template._typeBody;
            int count = _ListItemSend.Count;

            switch (_typeSend)
            {
                case 0:
                    // Nâng cấp item, chấp nhận loại 1–6, 8, 10, 11
                    return type is 8 or 10 or 11 || (type >= 1 && type <= 6);

                case 1:
                    // Chỉ loại item chính 1–6
                    return type >= 1 && type <= 6;

                case 2:
                    // Chỉ nhận loại 8
                    return type == 8;

                case 3:
                    // Đục lỗ: Nhận item có typeBody (trang bị), hoặc đá type 16
                    return typeBody != -1 || type == 16;

                case 4:
                    // Gắn đá: chỉ nhận type 18
                    return type is 19 or 21 or 22;


            }

            return false;
        }
        #endregion
        #region RemoveItemSlot
        /// <summary>
        /// Gỡ item khỏi slot nâng cấp, trả lại item vào UI inventory.
        /// Ẩn UI slot, xóa khỏi danh sách gửi.
        /// </summary>
        /// <param name="slot">Slot chứa item cần gỡ bỏ</param>
        public void RemoveItemSlot(ItemSlot slot)
        {
            AddItemToSlot(slot.Item); // Trả lại UI

            if (slot.ItemBase.gameObject.activeInHierarchy)
            {
                _ListItemSend.Remove(slot.Item);               // Gỡ khỏi danh sách gửi
                _listItemBaseUpgrade.Remove(slot.ItemBase);    // Gỡ khỏi danh sách UI
                slot.ItemBase.gameObject.SetActive(false);     // Ẩn giao diện nâng cấp
            }

            slot.Item = new Item(); // Reset slot
            HideInfoUpgradeItem();  // Ẩn thông tin hiển thị
        }
        #endregion
        /// <summary>
        /// Cập nhật lại UI tiền tệ: lượng khóa, lượng thường, yên.
        /// </summary>
        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_luongkhoa, _yen, _luong);
        }
        /// <summary>
        /// Đổi tab trong UI shop nâng cấp, cập nhật màu sắc và nội dung tương ứng.
        /// </summary>
        /// <param name="clicked">Tab được chọn</param>
        void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listButtonShop.Count; i++)
            {
                bool isCurrent = _listButtonShop[i] == clicked;

                _listButtonShop[i]._icon.color = ReadColor.FromHex(isCurrent ? ReadColor.Green : ReadColor.White);
                _listContent[i].SetActive(isCurrent);

                if (isCurrent)
                {
                    _scrollRect.content = _listContent[i].GetComponent<RectTransform>();
                    _Des.text = "Chọn một vật phẩm để xem thông tin!";
                    _StartUpgrage.gameObject.SetActive(i != 0); // ẩn nếu là tab đầu
                }
            }
        }
        /// <summary>
        /// Gửi dữ liệu nâng cấp lên server với loại nâng cấp tương ứng.
        /// </summary>
        public void SendToServer()
        {
            switch (_typeSend)
            {
                case 0 or 1 or 2 or 3 or 4 or 5 or 6 or 7:
                    GameServer.gI().UpGradeItem(0, _ListItemSend);
                    break;
            }
        }
        #region Set
        /// <summary>
        /// Cài đặt dữ liệu khởi tạo cho giao diện nâng cấp.
        /// Bao gồm: kiểu nâng cấp, tên shop hiển thị, loại nâng cấp (_typeSend), và mô tả shop.
        /// </summary>
        /// <param name="typeUpgarade">Kiểu nâng cấp (ví dụ: Nâng đá, Đục lỗ,...)</param>
        /// <param name="namedd">Tên hiển thị tiêu đề (mặc định "Nâng Cấp")</param>
        /// <param name="typeSend">Loại xử lý nâng cấp (default: -1)</param>
        /// <param name="info">Mô tả chi tiết (nếu có)</param>
        public void Set(TypeUpgarade typeUpgarade, string namedd = "Nâng Cấp", int typeSend = -1, string info = null)
        {
            // Add UI content: Inventory và bảng nâng cấp
            _listContent.Add(UIManager.Instance.GetInventory());
            _listContent.Add(_contenUpgrage);

            _TypeUpgarade = typeUpgarade;
            _titleUpgrade._nameaShop.text = namedd;
            _typeSend = typeSend;

            // Ghi mô tả nếu có
            if (info != null)
                _DesShop.text = AddLineBreakAfterPeriod(info);

            // Bật/tắt các loại UI upgrade phù hợp
            foreach (var item in updateTypes)
            {
                bool shouldShow = item.TypeUpgarade == _TypeUpgarade;
                if (item.gameObject.activeSelf != shouldShow)
                    item.gameObject.SetActive(shouldShow);
            }

            foreach (var item in updateTypes2)
            {
                bool shouldShow = item.TypeUpgarade == _TypeUpgarade;
                if (item.gameObject.activeSelf != shouldShow)
                    item.gameObject.SetActive(shouldShow);
            }

            // Gọi khởi tạo item hiển thị
            Create();
        }
        #endregion
        /// <summary>
        /// Thêm dòng mới sau mỗi dấu chấm kết thúc câu.
        /// Đồng thời thêm dấu gạch đầu dòng trước mỗi câu.
        /// </summary>
        /// <param name="input">Chuỗi mô tả cần xử lý</param>
        /// <returns>Chuỗi đã định dạng dòng</returns>
        public string AddLineBreakAfterPeriod(string input)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("");

            string[] parts = input.Split('.');
            for (int i = 0; i < parts.Length; i++)
            {
                string trimmed = parts[i].Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    sb.Append("- " + trimmed).Append('.').AppendLine();
                }
            }

            return sb.ToString();
        }
        #region UpdateItem
        /// <summary>
        /// Cập nhật lại item đang được sử dụng để nâng cấp.
        /// Kiểm tra xem item có còn tồn tại trong inventory không, nếu không thì xóa.
        /// </summary>
        public void UpdateItem()
        {
            switch (_TypeUpgarade)
            {
                case TypeUpgarade.FrameUpgrageStone:
                    var stone = UIManager.Instance._UIInventory._itemSlotList[_Stone.Item._indexUI].Item;
                    if (stone._itemId > 0)
                        UpdateStone(stone);
                    else
                    {
                        _ListItemSend.Remove(_Stone.Item);
                        _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                        _listitemOtherShow.Remove(_Stone.Item);
                        _Stone.ItemBase.gameObject.SetActive(false);
                        HideInfoStone();
                    }
                    break;

                case TypeUpgarade.FrameUpgrageItem:
                    // Update Item chính
                    var mainItem = UIManager.Instance._UIInventory._itemSlotList[_ItemUpgrage.Item._indexUI].Item;
                    if (mainItem._itemId > 0)
                        UpdateItemFrameUpgrageItem(mainItem);

                    // Update đá nâng cấp
                    var upgStone = UIManager.Instance._UIInventory._itemSlotList[_UpgrageStone.Item._indexUI].Item;
                    if (upgStone._itemId > 0)
                        UpdateItemFrameUpgrageItem(upgStone);
                    else
                    {
                        _ListItemSend.Remove(_UpgrageStone.Item);
                        _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                        _UpgrageStone.ItemBase.gameObject.SetActive(false);
                        HideInfoUpgradeItem();
                    }

                    // Update đá may mắn
                    var lucky = UIManager.Instance._UIInventory._itemSlotList[_luckyStone.Item._indexUI].Item;
                    if (lucky._itemId > 0)
                        UpdateItemFrameUpgrageItem(lucky);
                    else
                    {
                        _ListItemSend.Remove(_luckyStone.Item);
                        _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                        _luckyStone.ItemBase.gameObject.SetActive(false);
                    }

                    // Update đá bảo vệ
                    var protect = UIManager.Instance._UIInventory._itemSlotList[_ProtectionStone.Item._indexUI].Item;
                    if (protect._itemId > 0)
                        UpdateItemFrameUpgrageItem(protect);
                    else
                    {
                        _ListItemSend.Remove(_ProtectionStone.Item);
                        _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                        _ProtectionStone.ItemBase.gameObject.SetActive(false);
                    }
                    break;

                case TypeUpgarade.FramePunchingEquipment:
                    var punching = UIManager.Instance._UIInventory._itemSlotList[_itemPunchingEquipment.Item._indexUI].Item;
                    if (punching._itemId > 0)
                        UpdatePuching(punching);
                    else
                    {
                        _ListItemSend.Remove(_itemPunchingEquipment.Item);
                        _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                        _itemPunchingEquipment.ItemBase.gameObject.SetActive(false);
                        HideInfoPuching();
                    }
                    break;

                case TypeUpgarade.FrameGemStone:
                    {
                        var mainGem = UIManager.Instance._UIInventory._itemSlotList[_itemGemStone.Item._indexUI].Item;
                        if (mainGem._itemId > 0)
                            UpdateGem(mainGem);
                        else
                        {
                            _ListItemSend.Remove(_itemGemStone.Item);
                            _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                            _itemGemStone.ItemBase.gameObject.SetActive(false);
                        }

                        var gem = UIManager.Instance._UIInventory._itemSlotList[_GemStone.Item._indexUI].Item;
                        if (gem._itemId > 0)
                            UpdateGem(gem);
                        else
                        {
                            _ListItemSend.Remove(_GemStone.Item);
                            _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                            _GemStone.ItemBase.gameObject.SetActive(false);
                        }
                    }
                   
                    break;
                case TypeUpgarade.FrameUpgrageDevilFruit:
                    {
                        var mainGem = UIManager.Instance._UIInventory._itemSlotList[_DevilFruit.Item._indexUI].Item;
                        if (mainGem._itemId > 0)
                            UpdateDevil(mainGem);
                        else
                        {
                            _ListItemSend.Remove(_DevilFruit.Item);
                            _listItemBaseUpgrade.Remove(_DevilFruit.ItemBase);
                            _DevilFruit.ItemBase.gameObject.SetActive(false);
                        }

                        var gem = UIManager.Instance._UIInventory._itemSlotList[_StoneDevil.Item._indexUI].Item;
                        if (gem._itemId > 0)
                            UpdateDevil(gem);
                        else
                        {
                            _ListItemSend.Remove(_StoneDevil.Item);
                            _listItemBaseUpgrade.Remove(_StoneDevil.ItemBase);
                            _StoneDevil.ItemBase.gameObject.SetActive(false);
                        }
                    }
                    break;
            }
        }
        #endregion
        #region GhepDa
        //ghepda
        /// <summary>
        /// Gán item đá mới vào slot _StoneNew và khởi tạo lại UI tương ứng.
        /// Nếu slot đang hiển thị đá khác, sẽ ẩn slot _Stone.
        /// </summary>
        /// <param name="item">Item đá mới cần hiển thị</param>
        public void SetInfoStone(Item item)
        {
            if (_StoneNew.ItemBase.gameObject.activeInHierarchy)
            {
                if (_StoneNew.Item._indexUI != item._indexUI)
                {
                    _Stone.ItemBase.gameObject.SetActive(false);
                }
            }

            var newItemUI = _StoneNew.ItemBase;
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI.gameObject.SetActive(true);
            _StoneNew.Item = item;
        }
        /// <summary>
        /// Ẩn thông tin đá đang hiển thị, reset dữ liệu về đá mới.
        /// Đồng thời xóa nội dung số lượng hiển thị.
        /// </summary>
        public void HideInfoStone()
        {
            if (_StoneNew.ItemBase.gameObject.activeInHierarchy)
            {
                _Stone.ItemBase.gameObject.SetActive(false);
                _StoneNew.Item = new Item();
            }

            _quantityStone.text = string.Empty;
        }
        /// <summary>
        /// Cập nhật số lượng đá cần thiết, và hiển thị số lượng hiện có trên UI.
        /// </summary>
        /// <param name="gold">Chi phí vàng (không dùng ở đây nhưng có thể dùng về sau)</param>
        /// <param name="rate">Tỉ lệ thành công nâng cấp (chưa hiển thị ở đây)</param>
        /// <param name="soluong">Số lượng đá yêu cầu</param>
        public void SetInfoStone2(int gold, float rate, int soluong)
        {
            _QuantityStone = soluong;
            _quantityStone.text = $"{_Stone.Item._quantity}/{soluong}";
        }
        /// <summary>
        /// Gán một viên đá nâng cấp vào slot chính (_Stone), cập nhật UI và danh sách xử lý nâng cấp.
        /// Nếu slot đang có đá khác, trả về inventory và thay thế.
        /// </summary>
        /// <param name="item">Item đá mới cần thêm</param>
        public void AddItemMainStone(Item item)
        {
            ItemBase newItemUI = _Stone.ItemBase;

            if (_Stone.ItemBase.gameObject.activeInHierarchy)
            {
                if (_Stone.Item._indexUI != item._indexUI)
                {
                    _ListItemSend.Remove(_Stone.Item);
                    _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                    AddItemToSlot(_Stone.Item); // Trả lại đá cũ về inventory
                }
            }

            GameServer.gI().SendItemTo(2, (short)item._indexUI); // Gửi thông tin lên server

            newItemUI._item = item;
            _quantityStone.text = $"{item._quantity}/{_QuantityStone}";
            newItemUI.OnInit();
            newItemUI.gameObject.SetActive(true);
            _Stone.Item = item;

            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }
        /// <summary>
        /// Cập nhật lại thông tin viên đá đang sử dụng.
        /// Nếu item khác ID => loại bỏ, nếu giống => cập nhật lại số lượng và dữ liệu.
        /// </summary>
        /// <param name="item">Item mới lấy từ inventory</param>
        public void UpdateStone(Item item)
        {
            if (_Stone.Item._itemId != item._itemId)
            {
                // Nếu item khác => gỡ bỏ hoàn toàn
                _ListItemSend.Remove(item);
                _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                _listitemOtherShow.Remove(item);
                _Stone.ItemBase.gameObject.SetActive(false);
                HideInfoStone();
            }
            else
            {
                // Nếu là cùng item => cập nhật số lượng và gán lại
                _ListItemSend.Remove(_Stone.Item);
                _Stone.Item = item;
                _Stone.ItemBase._item = item;
                _ListItemSend.Add(item);
                _quantityStone.text = $"{item._quantity}/{_QuantityStone}";
            }
        }
        #endregion
        #region Nâng Cấp Trang Bị
        //Nâng Cấp Trang Bị
        /// <summary>
        /// So sánh chỉ số trước và sau khi nâng cấp, hiển thị lên UI hai cột trái/phải.
        /// Chỉ hiển thị các dòng option có ý nghĩa (loại bỏ id = 8, 9, 22).
        /// </summary>
        /// <param name="oldItem">Item nâng cấp mới (để so với item cũ trong slot nâng cấp)</param>
        public void SetInfoUpgradeItem(Item oldItem)
        {
            StringBuilder sbLeft = new StringBuilder();
            StringBuilder sbRight = new StringBuilder();

            var currentItem = _ItemUpgrage.Item;
            var oldOptions = currentItem._itemOption?.ToList() ?? new List<ItemOption>();
            var newOptions = oldItem._itemOption?.ToList() ?? new List<ItemOption>();

            foreach (var newOpt in newOptions)
            {
                if (newOpt?._optionTemplate == null) continue;

                int id = newOpt._optionTemplate.id;
                if (id == 8 || id == 9 || id == 22) continue;

                var oldOpt = oldOptions.FirstOrDefault(o => o?._optionTemplate?.id == id);
                int oldValue = oldOpt?._param ?? 0;
                int newValue = newOpt._param;

                string nameLeft = newOpt._optionTemplate.name.Replace("#", oldValue.ToString());
                string nameRight = newOpt._optionTemplate.name.Replace("#", newValue.ToString());

                sbLeft.AppendLine($"{ColorWrap(nameLeft, ReadColor.Black)}");
                sbRight.AppendLine($"{ColorWrap(nameRight, ReadColor.Green)}");
            }

            _InfoUpgradeItemOld.text = sbLeft.ToString();
            _InfoUpgradeItemNew.text = sbRight.ToString();
        }
        /// <summary>
        /// Reset thông tin hiển thị nâng cấp item về rỗng.
        /// </summary>
        public void HideInfoUpgradeItem()
        {
            _InfoUpgradeItemOld.text = string.Empty;
            _InfoUpgradeItemNew.text = string.Empty;
            _beriUpdateItem.text = string.Empty;
            _StoneUpgrateItemNeed.text = string.Empty;
            _rateUpgradeItem.text = string.Empty;
        }
        /// <summary>
        /// Bọc text trong thẻ màu HTML để dùng trong TextMeshPro.
        /// </summary>
        public static string ColorWrap(string text, string colorHex) => $"<color={colorHex}>{text}</color>";
        /// <summary>
        /// Cập nhật UI hiển thị tỷ lệ nâng cấp, số beri cần, số đá cần.
        /// </summary>
        public void SetRateUpgradeItem(float rate, int beri, int idstone, int quantitystone, string nameStone)
        {
            _rateUpgradeItem.text = $"Tỉ lệ: {rate} %";
            _beriUpdateItem.text = $"Beri: {beri}";
            _StoneNeed = quantitystone;
            _StoneUpgrateItemNeed.text = $"Cần {quantitystone} {nameStone} ";
        }
        /// <summary>
        /// Gán item vào slot nâng cấp chính hoặc các loại đá.
        /// Tự động thay thế nếu đang có item khác.
        /// </summary>
        /// <param name="item">Item được thêm</param>
        public void AddItemToMainUpgrage(Item item)
        {
            ItemBase newItemUI = null;

            switch (item._template._type)
            {
                case 8: // Đá nâng cấp
                    if (_UpgrageStone.ItemBase.gameObject.activeInHierarchy &&
                        _UpgrageStone.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_UpgrageStone.Item);
                        _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                        AddItemToSlot(_UpgrageStone.Item);
                    }

                    _UpgrageStone.Item = item;
                    newItemUI = _UpgrageStone.ItemBase;
                    break;

                case 10: // Đá bảo vệ
                    if (_ProtectionStone.ItemBase.gameObject.activeInHierarchy &&
                        _ProtectionStone.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_ProtectionStone.Item);
                        _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                        AddItemToSlot(_ProtectionStone.Item);
                    }

                    _ProtectionStone.Item = item;
                    newItemUI = _ProtectionStone.ItemBase;
                    break;

                case 11: // Đá may mắn
                    if (_luckyStone.ItemBase.gameObject.activeInHierarchy &&
                        _luckyStone.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_luckyStone.Item);
                        _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                        AddItemToSlot(_luckyStone.Item);
                    }

                    _luckyStone.Item = item;
                    newItemUI = _luckyStone.ItemBase;
                    break;

                case >= 1 and <= 6: // Vật phẩm chính
                    if (_ItemUpgrage.ItemBase.gameObject.activeInHierarchy &&
                        _ItemUpgrage.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_ItemUpgrage.Item);
                        _listItemBaseUpgrade.Remove(_ItemUpgrage.ItemBase);
                        AddItemToSlot(_ItemUpgrage.Item);
                    }

                    GameServer.gI().SendItemTo(0, (short)item._indexUI);
                    _ItemUpgrage.Item = item;
                    newItemUI = _ItemUpgrage.ItemBase;
                    break;
            }

            newItemUI._item = item;
            newItemUI.OnInit();
            var itemUpgrade = newItemUI.GetComponent<ItemUpgrade>();
            if (item._template._type >= 1 && item._template._type <= 6)
            {

                itemUpgrade._textInfo.text = $"{item._quantity}";
                itemUpgrade._textInfo.gameObject.SetActive(true);
            }
            else
            {
                itemUpgrade._textInfo.gameObject.SetActive(false);
            }


            newItemUI.gameObject.SetActive(true);
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }
        /// <summary>
        /// Kiểm tra và cập nhật lại thông tin từng slot (item chính, đá nâng cấp, đá may mắn, đá bảo vệ)
        /// nếu dữ liệu trong inventory có thay đổi.
        /// </summary>
        public void UpdateItemFrameUpgrageItem(Item item)
        {
            void Update(ItemSlot slot)
            {
                if (item._indexUI != slot.Item._indexUI) return;

                if (slot.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(slot.ItemBase);
                    slot.ItemBase.gameObject.SetActive(false);
                    if (slot == _ItemUpgrage) HideInfoUpgradeItem();
                }
                else
                {
                    _ListItemSend.Remove(slot.Item);
                    slot.Item = item;
                    slot.ItemBase._item = item;
                    _ListItemSend.Add(item);

                    var upgrade = slot.ItemBase.GetComponent<ItemUpgrade>();
                    upgrade._textInfo.text = $"{item._quantity}";
                }
            }

            Update(_ItemUpgrage);
            Update(_UpgrageStone);
            Update(_luckyStone);
            Update(_ProtectionStone);
        }
        #endregion
        #region Đục lỗ trang bị
        /// <summary>
        /// Hiển thị thông tin chi phí và tỉ lệ thành công khi đục lỗ trang bị.
        /// </summary>
        /// <param name="gold">Số vàng yêu cầu</param>
        /// <param name="rate">Tỉ lệ thành công (%)</param>
        public void SetInfoPuching(int gold, float rate)
        {
            _goldPuching.text = $"{gold}";
            _ratePuching.text = $"Tỷ lệ: {rate}%";
        }
        /// <summary>
        /// Ẩn thông tin hiển thị đục lỗ (giá vàng và tỉ lệ).
        /// </summary>
        public void HideInfoPuching()
        {
            _goldPuching.text = string.Empty;
            _ratePuching.text = string.Empty;
        }
        /// <summary>
        /// Gán item trang bị vào slot đục lỗ.
        /// Nếu đang có item khác, sẽ thay thế và trả item cũ về inventory.
        /// </summary>
        /// <param name="item">Item trang bị cần đục lỗ</param>
        public void AddItemToPunchingEquipment(Item item)
        {
            // Nếu đã có item trong slot và khác item mới => thay thế
            if (_itemPunchingEquipment.ItemBase.gameObject.activeInHierarchy &&
                _itemPunchingEquipment.Item._indexUI != item._indexUI)
            {
                _ListItemSend.Remove(_Stone.Item); // ⚠️ Bug: nên là _itemPunchingEquipment.Item
                _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                AddItemToSlot(_itemPunchingEquipment.Item);
                HideInfoPuching();
            }

            // Gửi lên server
            GameServer.gI().SendItemTo(1, (short)item._indexUI);

            var newItemUI = _itemPunchingEquipment.ItemBase;
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI.gameObject.SetActive(true);

            _itemPunchingEquipment.Item = item;
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }
        /// <summary>
        /// Cập nhật lại item đục lỗ nếu có thay đổi từ inventory.
        /// Nếu item đã bị xóa hoặc thay đổi ID thì xóa khỏi slot.
        /// </summary>
        /// <param name="item">Item trong inventory</param>
        public void UpdatePuching(Item item)
        {
            if (_itemPunchingEquipment.Item._itemId != item._itemId)
            {
                _ListItemSend.Remove(item);
                _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                _itemPunchingEquipment.ItemBase.gameObject.SetActive(false);
            }
            else
            {
                _ListItemSend.Remove(_itemPunchingEquipment.Item);
                _itemPunchingEquipment.Item = item;
                _itemPunchingEquipment.ItemBase._item = item;
                _ListItemSend.Add(item);

                HideInfoPuching(); // Có thể ẩn hoặc cập nhật lại thông tin nếu cần
            }
        }
        #endregion
        #region Khảm Ngọc
        /// <summary>
        /// Gán item vào slot khảm ngọc.
        /// Nếu là ngọc (typeBody = -1) → gán vào `_GemStone`, còn lại là trang bị → gán vào `_itemGemStone`.
        /// Tự động thay thế nếu đã có item khác trong slot.
        /// </summary>
        /// <param name="item">Item ngọc hoặc trang bị cần khảm</param>
        public void AddItemToGem(Item item)
        {
            ItemBase newItemUI = null;

            switch (item._template._typeBody)
            {
                case -1: // Đây là viên ngọc
                    if (_GemStone.ItemBase.gameObject.activeInHierarchy &&
                        _GemStone.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_GemStone.Item);
                        _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                        AddItemToSlot(_GemStone.Item);
                    }

                    newItemUI = _GemStone.ItemBase;
                    _GemStone.Item = item;
                    break;

                default: // Đây là trang bị để khảm
                    if (_itemGemStone.ItemBase.gameObject.activeInHierarchy &&
                        _itemGemStone.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_itemGemStone.Item);
                        _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                        AddItemToSlot(_itemGemStone.Item);
                    }

                    newItemUI = _itemGemStone.ItemBase;
                    _itemGemStone.Item = item;
                    break;
            }

            newItemUI._item = item;
            newItemUI.OnInit();

            var itemUpgrade = newItemUI.GetComponent<ItemUpgrade>();
            itemUpgrade._textInfo.text = $"{item._quantity}";
            itemUpgrade._textInfo.gameObject.SetActive(true);

            newItemUI.gameObject.SetActive(true);
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }
        /// <summary>
        /// Cập nhật thông tin ngọc hoặc trang bị dùng để khảm.
        /// Nếu item đã thay đổi ID (bị xóa/thay thế) → ẩn slot và loại khỏi danh sách.
        /// Ngược lại, cập nhật lại thông tin số lượng.
        /// </summary>
        /// <param name="item">Item trong inventory để so sánh và cập nhật</param>
        public void UpdateGem(Item item)
        {
            // Trang bị khảm
            if (item._indexUI == _itemGemStone.Item._indexUI)
            {
                if (_itemGemStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                    _itemGemStone.ItemBase.gameObject.SetActive(false);
                }
                else
                {
                    _ListItemSend.Remove(_itemGemStone.Item);
                    _itemGemStone.Item = item;
                    _itemGemStone.ItemBase._item = item;
                    _ListItemSend.Add(item);

                    var itemUpgrade = _itemGemStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }

            // Viên ngọc
            if (item._indexUI == _GemStone.Item._indexUI)
            {
                if (_GemStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                    _GemStone.ItemBase.gameObject.SetActive(false);
                }
                else
                {
                    _ListItemSend.Remove(_GemStone.Item);
                    _GemStone.Item = item;
                    _GemStone.ItemBase._item = item;
                    _ListItemSend.Add(item);

                    var itemUpgrade = _GemStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
        }
        #endregion
        #region Nâng cấp Trái Ác Quỷ
        public void AddItemToStoneDevil(Item item)
        {
            ItemBase newItemUI = null;

            switch (item._template._type)
            {
                case 21 or 22: // Đây là viên ngọc
                    if (_StoneDevil.ItemBase.gameObject.activeInHierarchy &&
                        _StoneDevil.Item._indexUI != item._indexUI)
                    {
                        _ListItemSend.Remove(_StoneDevil.Item);
                        _listItemBaseUpgrade.Remove(_StoneDevil.ItemBase);
                        AddItemToSlot(_StoneDevil.Item);
                    }

                    newItemUI = _StoneDevil.ItemBase;
                    _StoneDevil.Item = item;
                    break;

                default: // Đây là trang bị để khảm
                    if (_DevilFruit.ItemBase.gameObject.activeInHierarchy &&
                        _DevilFruit.Item._indexUI != item._indexUI)
                    {
                        if (_StoneDevil.ItemBase.gameObject.activeInHierarchy &&
                       _StoneDevil.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_StoneDevil.Item);
                            _listItemBaseUpgrade.Remove(_StoneDevil.ItemBase);
                            AddItemToSlot(_StoneDevil.Item);
                        }

                        newItemUI = _StoneDevil.ItemBase;
                        _StoneDevil.Item = item;
                       /* _ListItemSend.Remove(_DevilFruit.Item);
                        _listItemBaseUpgrade.Remove(_DevilFruit.ItemBase);
                        AddItemToSlot(_DevilFruit.Item);*/
                    }
                    else
                    {
                        SetPerCentDevil(item.FindPercent());
                        newItemUI = _DevilFruit.ItemBase;
                        _DevilFruit.Item = item;
                    }
                   
                    break;
            }
           
            newItemUI._item = item;
            newItemUI.OnInit();

            var itemUpgrade = newItemUI.GetComponent<ItemUpgrade>();
            itemUpgrade._textInfo.text = $"{item._quantity}";
            itemUpgrade._textInfo.gameObject.SetActive(true);

            newItemUI.gameObject.SetActive(true);
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }

        private void SetPerCentDevil(int per)
        {
            _sliderDevil.maxValue = 100;
            _sliderDevil.value = per;
            _percentDevil.text = $"{per} %";
        }
        public void UpdateDevil(Item item)
        {
            // Trang bị khảm
            if (item._indexUI == _DevilFruit.Item._indexUI)
            {
                if (_DevilFruit.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_DevilFruit.ItemBase);
                    _DevilFruit.ItemBase.gameObject.SetActive(false);
                   
                }
                else
                {
                    _ListItemSend.Remove(_DevilFruit.Item);
                    _DevilFruit.Item = item;
                    _DevilFruit.ItemBase._item = item;
                    _ListItemSend.Add(item);

                    var itemUpgrade = _DevilFruit.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                    SetPerCentDevil(item.FindPercent());
                }
            }

            // Viên ngọc
            if (item._indexUI == _StoneDevil.Item._indexUI)
            {
                if (_StoneDevil.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_StoneDevil.ItemBase);
                    _StoneDevil.ItemBase.gameObject.SetActive(false);
                }
                else
                {
                    _ListItemSend.Remove(_StoneDevil.Item);
                    _StoneDevil.Item = item;
                    _StoneDevil.ItemBase._item = item;
                    _ListItemSend.Add(item);

                    var itemUpgrade = _StoneDevil.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
        }
        #endregion
        /// <summary>
        /// Ẩn giao diện nâng cấp, reset toàn bộ dữ liệu liên quan.
        /// Bao gồm: 
        /// - Dọn các slot nâng cấp
        /// - Reset các item đang sử dụng
        /// - Xóa các slot hiển thị khỏi UI
        /// - Làm sạch danh sách
        /// - Reset UI phụ trợ (stone, punching, upgrade info)
        /// - Cập nhật lại inventory
        /// </summary>
        public void Hide()
        {
            // Bỏ chọn bất kỳ UI nào đang active
            UIManager.Instance.SelectUI(null);

            // Ẩn tất cả các item đang hiển thị trong nâng cấp
            foreach (var item in _listItemBaseUpgrade)
            {
                item.gameObject.SetActive(false);
            }

            // Reset tất cả item trong các slot
            _Stone.Item = new Item();
            _ItemUpgrage.Item = new Item();
            _UpgrageStone.Item = new Item();
            _luckyStone.Item = new Item();
            _ProtectionStone.Item = new Item();
            _itemPunchingEquipment.Item = new Item();
            _itemGemStone.Item = new Item();
            _GemStone.Item = new Item();

            // Xóa tất cả các item slot UI
            foreach (var item in _listItemSlotUPgradeShow)
            {
                GameObject.Destroy(item.gameObject);
            }

            foreach (var item in _listItemSlototherShow)
            {
                GameObject.Destroy(item.gameObject);
            }

            // Làm sạch danh sách
            _listItemSlotUPgradeShow.Clear();       // Slot chính
            _listItemSlototherShow.Clear();         // Slot phụ
            _listItemBaseUpgrade.Clear();           // Các UI base
            _listitemUpGradeShow.Clear();           // Dữ liệu nâng cấp
            _listitemOtherShow.Clear();             // Dữ liệu khác

            // Ẩn các thông tin chi tiết UI
            HideInfoPuching();
            HideInfoStone();
            HideInfoUpgradeItem();

            // Cập nhật lại inventory sau khi reset UI
            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.UpdateInventory();
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
            //UIManager.Instance.SettranformUIInventory(_viewShop);
            //UIManager.Instance.GetInventory().transform.SetAsFirstSibling();
            /* foreach (TitleShop btn in _listButtonShop)
             {
                 btn.button.onClick.AddListener(() => OnTabClicked(btn));
             }*/
            //OnTabClicked(_listButtonShop[0]);
        }

        public override void OpenMe()
        {
            base.OpenMe();
            backGround.localScale = Vector3.one * 0.1f;
            backGround.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);

            if (item != null && item._itemId > 0)
            {

                ShowUseItem();
            }
            else
            {

            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe<Item>(ListEvent.AddItemToUpgrade.ToString(), AddItemToUpgrade);



        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
        public override void Close()
        {
            UIManager.Instance.ReturnUiInventory();
            base.Close();
            Hide();
            _listContent.Clear();
            _ListItemSend.Clear();
            _listItemBaseUpgrade.Clear();
            gameObject.SetActive(false);
            _typeSend = -1;
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        public void ShowUseItem()
        {

        }

        public override void Init()
        {
            base.Init();
            _sliderDevil.maxValue = 0;
            _percentDevil.text=string.Empty;
        }
    }
}

