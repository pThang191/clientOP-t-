using DG.Tweening;
using System;
using System.Collections.Generic;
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
        FrameGemStone
    }
    public class UIUpgarde : UIBase
    {

        [Header("Prefab")]
        public ItemUpgrade _itemUpgradePre;
        public ItemSlot _itemSlot;
        [Header("GameObject")]
        public TitleShop _inventory;
        public TitleShop _titleUpgrade;
        public GameObject _contenUpgrage;
        public GameObject _contenTitleShop;
        public List<TitleShop> _listButtonShop;
        public List<GameObject> _listContent;
        [Header("Other")]
        public TextMeshProUGUI _luongkhoa;
        public TextMeshProUGUI _luong;
        public TextMeshProUGUI _yen;
        public TextMeshProUGUI _Des;
        public TextMeshProUGUI _NameItem;
        public TextMeshProUGUI _DesShop;
        public Button _StartUpgrage;
        public GameObject _viewShop;
        public ScrollRect _scrollRect;
        [Header("Upgrade")]
        public List<ItemBase> _listItemBaseUpgrade;
        [Header("Upgrade")]
        public List<Item> _ListItemSend;
        public TypeUpgarade _TypeUpgarade;
        public List<UpgradeType> updateTypes;
        public int _typeSend;
        [Header("FrameUpgrageItem")]
        public ItemSlot _ItemUpgrage;
        public TextMeshProUGUI _nameItem;
        public ItemSlot _luckyStone;
        public ItemSlot _UpgrageStone;
        public ItemSlot _ProtectionStone;
        [Header("FrameUpgrageStone")]
        public ItemSlot _Stone;
        public ItemSlot _StoneNew;
        [Header("FramePunchingEquipment")]
        public ItemSlot _itemPunchingEquipment;
        [Header("FrameGemStone")]
        public ItemSlot _itemGemStone;
        public ItemSlot _GemStone;
        public GameData gameData => GameData.Instance;
        public override void Init()
        {
            try
            {
                base.Init();

                if (GameData.HasInstance)
                {
                    _luongkhoa.text = "Lượng Khóa: " + GameData.Instance._DataMain._luongKhoa.ToString("N0");
                    _luong.text = "Lượng: " + GameData.Instance._DataMain._luong.ToString("N0");
                    _yen.text = "Yên: " + GameData.Instance._DataMain._yen.ToString("N0");

                }
                _StartUpgrage.onClick.AddListener(() =>
                {
                    SendToServer();
                });
                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe<Item>(ListEvent.AddItemToUpgrade.ToString(), AddItemToUpgrade);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }

        }

        public void AddItemToUpgrade(Item item)
        {
            UIManager.Instance.SelectUI(null);
            if (!CheckType(item)) return;
            switch (_TypeUpgarade)
            {
                case TypeUpgarade.FrameUpgrageStone:
                    AddItemMainStone(item);
                    break;
                case TypeUpgarade.FrameUpgrageItem:
                    AddItemToMainUpgrage(item);
                    break;
                case TypeUpgarade.FramePunchingEquipment:
                    AddItemToPunchingEquipment(item);
                    break;
                case TypeUpgarade.FrameGemStone:
                    AddItemToGem(item);
                    break;
            }
            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.RemoveItem(item);
        }

        private void CreateAndAssignUpgradeItem(ItemSlot slot, Item item)
        {
            var newItemUI = Instantiate(_itemUpgradePre, slot.transform);
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            slot.ItemBase = newItemUI;
            slot.Item = item;
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
            GameData.Instance._DataMain._listItemBag.Remove(item);
            GameEvent.Instance.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);
        }


        //add Item to MainSlot




        public bool CheckType(Item item, bool isCH = false)
        {
            var template = item._template;
            var type = template._type;
            var typeBody = template._typeBody;
            int count = _ListItemSend.Count;

            switch (_typeSend)
            {
                case 0:
                    return type is 8 or 10 or 11 || type >= 1 && type <= 6;

                case 1:
                    return type >= 1 && type <= 6;

                case 2:
                    return type == 8;

                case 3:
                    return typeBody != -1 || type == 16;
                case 4:
                    return type == 18;

                case 5:
                    return (type == 18 || typeBody != -1) && count < 14;

                case 6:
                    if (!isCH)
                    {
                        if (typeBody != -1 && count < 3 && item.FindLevelItem() > 0)
                            return true;

                        if (type == 23 && count < 3)
                            return true;
                    }
                    else
                    {

                        return false;
                    }
                    break;

                case 7:
                    return typeBody != -1 && count < 1;
            }

            return false;
        }



        public void RemoveItemSlot(ItemSlot slot)
        {
            if (slot.ItemBase != null)
            {
                _ListItemSend.Remove(slot.Item);
                _listItemBaseUpgrade.Remove(slot.ItemBase);
                Debug.Assert(slot.Item != null);
                Destroy(slot.ItemBase.gameObject);
            }

            slot.ItemBase = null;
            slot.Item = new Item();
        }

        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_luongkhoa, _yen, _luong);
        }
        void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listButtonShop.Count; i++)
            {
                if (_listButtonShop[i] == clicked)
                {
                    _listButtonShop[i]._icon.color = ReadColor.FromHex(ReadColor.Green);
                    _listContent[i].SetActive(true);
                    _scrollRect.content = _listContent[i].GetComponent<RectTransform>();
                    _Des.text = "Chọn một vật phẩm để xem thông tin!";

                    if (i == 0) { _StartUpgrage.gameObject.SetActive(false); }
                    else
                    {
                        _StartUpgrage.gameObject.SetActive(true);
                    }
                }
                else
                {
                    _listButtonShop[i]._icon.color = ReadColor.FromHex(ReadColor.White);
                    _listContent[i].SetActive(false);
                }
            }


        }
        public void SendToServer()
        {
            switch (_typeSend)
            {
                case 0 or 1 or 2 or 3 or 4 or 5 or 6 or 7:
                    GameServer.gI().UpGradeItem(0, _ListItemSend);
                    break;
            }
        }
        public void Set(TypeUpgarade typeUpgarade, string namedd = "Nâng Cấp", int typeSend = -1, string info = null)
        {
            _listContent.Add(UIManager.Instance.GetInventory());
            _listContent.Add(_contenUpgrage);
            _TypeUpgarade = typeUpgarade;
            _titleUpgrade._nameaShop.text = namedd;
            _typeSend = typeSend;
            if (info != null) { _DesShop.text = AddLineBreakAfterPeriod(info); }

            foreach (var item in updateTypes)
            {
                bool shouldShow = item.TypeUpgarade == _TypeUpgarade;
                if (item.gameObject.activeSelf != shouldShow)
                    item.gameObject.SetActive(shouldShow);
            }
        }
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
        public void UpdateItem()
        {
            switch (_TypeUpgarade)
            {
                case TypeUpgarade.FrameUpgrageStone:
                    foreach (var item in GameData.Instance._DataMain._listItemBag)
                    {
                        if (item._indexUI == _Stone.Item._indexUI)
                        {
                            UpdateStone(item);
                        }
                    }

                    break;
                case TypeUpgarade.FrameUpgrageItem:

                    foreach (var item in GameData.Instance._DataMain._listItemBag)
                    {
                        if (item._indexUI == _ItemUpgrage.Item._indexUI
                            || item._indexUI == _UpgrageStone.Item._indexUI
                            || item._indexUI == _luckyStone.Item._indexUI
                            || item._indexUI == _ProtectionStone.Item._indexUI)
                        {

                            UpdateItemFrameUpgrageItem(item);

                        }
                    }
                    if (_UpgrageStone.Item._indexUI > gameData._DataMain._listItemBag.Count)
                    {
                        _ListItemSend.Remove(_UpgrageStone.Item);
                        _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                        Destroy(_UpgrageStone.ItemBase.gameObject);
                    }
                    if (_luckyStone.Item._indexUI > gameData._DataMain._listItemBag.Count)
                    {
                        _ListItemSend.Remove(_luckyStone.Item);
                        _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                        Destroy(_luckyStone.ItemBase.gameObject);
                    }
                    if (_ProtectionStone.Item._indexUI > gameData._DataMain._listItemBag.Count)
                    {
                        _ListItemSend.Remove(_ProtectionStone.Item);
                        _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                        Destroy(_ProtectionStone.ItemBase.gameObject);
                    }
                    break;
                case TypeUpgarade.FramePunchingEquipment:
                    foreach (var item in GameData.Instance._DataMain._listItemBag)
                    {
                        if (item._indexUI == _itemPunchingEquipment.Item._indexUI)
                        {
                            UpdatePuching(item);
                        }
                    }

                    break;
                case TypeUpgarade.FrameGemStone:
                    foreach (var item in GameData.Instance._DataMain._listItemBag)
                    {
                        if (item._indexUI == _itemGemStone.Item._indexUI
                            || item._indexUI == _GemStone.Item._indexUI
                           )
                        {

                            UpdateGem(item);

                        }
                    }
                    break;
            }
        }
        //ghepda
        public void AddItemMainStone(Item item)
        {
            if (_Stone.ItemBase != null)
            {
                if (_Stone.Item._indexUI != item._indexUI)
                {
                    _ListItemSend.Remove(_Stone.Item);
                    _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                    UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_Stone.Item);
                    Destroy(_Stone.ItemBase.gameObject);
                }
            }
            var newItemUI = Instantiate(_itemUpgradePre, _Stone.transform);
            newItemUI._item = item;
            newItemUI._textInfo.text = $"{item._quantity}/3";
            newItemUI._textInfo.gameObject.SetActive(true);
            newItemUI.OnInit();
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            _Stone.ItemBase = newItemUI;
            _Stone.Item = item;
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);

        }
        public void UpdateStone(Item item)
        {
            if (_Stone.Item._itemId != item._itemId)
            {
                _ListItemSend.Remove(item);
                _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                Destroy(_Stone.ItemBase.gameObject);
            }
            else
            {
                _ListItemSend.Remove(_Stone.Item);
                _Stone.Item = item;
                _Stone.ItemBase._item = item;
                _ListItemSend.Add(item);
                ItemUpgrade itemUpgrade = _Stone.ItemBase.GetComponent<ItemUpgrade>();
                itemUpgrade._textInfo.text = $"{item._quantity}/3";
            }

        }
        //Nâng Cấp Trang Bị
        public void AddItemToMainUpgrage(Item item)
        {
            var newItemUI = Instantiate(_itemUpgradePre);
            switch (item._template._type)
            {
                case 8:
                    if (_UpgrageStone.ItemBase != null)
                    {
                        if (_UpgrageStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_UpgrageStone.Item);
                            _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_UpgrageStone.Item);
                            Destroy(_UpgrageStone.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_UpgrageStone.gameObject.transform, false);
                    _UpgrageStone.ItemBase = newItemUI;
                    _UpgrageStone.Item = item;

                    break;
                case 10:
                    if (_ProtectionStone.ItemBase != null)
                    {
                        if (_ProtectionStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_ProtectionStone.Item);
                            _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_ProtectionStone.Item);
                            Destroy(_ProtectionStone.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_ProtectionStone.gameObject.transform, false);
                    _ProtectionStone.ItemBase = newItemUI;
                    _ProtectionStone.Item = item;
                    break;
                case 11:
                    if (_luckyStone.ItemBase != null)
                    {
                        if (_luckyStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_luckyStone.Item);
                            _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_luckyStone.Item);
                            Destroy(_luckyStone.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_luckyStone.gameObject.transform, false);
                    _luckyStone.ItemBase = newItemUI;
                    _luckyStone.Item = item;
                    break;
                case >= 1 and <= 6:
                    if (_ItemUpgrage.ItemBase != null)
                    {
                        if (_ItemUpgrage.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_ItemUpgrage.Item);
                            _listItemBaseUpgrade.Remove(_ItemUpgrage.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_ItemUpgrage.Item);
                            Destroy(_ItemUpgrage.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_ItemUpgrage.gameObject.transform, false);
                    _ItemUpgrage.ItemBase = newItemUI;
                    _ItemUpgrage.Item = item;
                    break;
            }
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI._textInfo.text = $"{item._quantity}";
            newItemUI._textInfo.gameObject.SetActive(true);
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }

        public void UpdateItemFrameUpgrageItem(Item item)
        {
            if (item._indexUI == _ItemUpgrage.Item._indexUI)
            {
                if (_ItemUpgrage.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_ItemUpgrage.ItemBase);
                    Destroy(_ItemUpgrage.ItemBase.gameObject);
                }
                else
                {
                    _ListItemSend.Remove(_ItemUpgrage.Item);
                    _ItemUpgrage.Item = item;
                    _ItemUpgrage.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _ItemUpgrage.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
            if (item._indexUI == _UpgrageStone.Item._indexUI)
            {
                if (_UpgrageStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                    Destroy(_UpgrageStone.ItemBase.gameObject);
                }
                else
                {
                    _ListItemSend.Remove(_UpgrageStone.Item);
                    _UpgrageStone.Item = item;
                    _UpgrageStone.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _UpgrageStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
            if (item._indexUI == _luckyStone.Item._indexUI)
            {
                if (_luckyStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                    Destroy(_luckyStone.ItemBase.gameObject);
                }
                else
                {
                    _ListItemSend.Remove(_luckyStone.Item);
                    _luckyStone.Item = item;
                    _luckyStone.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _luckyStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
            if (item._indexUI == _ProtectionStone.Item._indexUI)
            {
                Debug.Log("Chayvo:da bao ve:");
                if (_ProtectionStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                    Destroy(_ProtectionStone.ItemBase.gameObject);

                }
                else
                {
                    _ListItemSend.Remove(_ProtectionStone.Item);
                    _ProtectionStone.Item = item;
                    _ProtectionStone.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _ProtectionStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
        }
        //Đục lỗ trang bị
        public void AddItemToPunchingEquipment(Item item)
        {
            if (_itemPunchingEquipment.ItemBase != null)
            {
                if (_itemPunchingEquipment.Item._indexUI != item._indexUI)
                {
                    _ListItemSend.Remove(_Stone.Item);
                    _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                    UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_itemPunchingEquipment.Item);
                    Destroy(_itemPunchingEquipment.ItemBase.gameObject);
                }
            }
            var newItemUI = Instantiate(_itemUpgradePre, _itemPunchingEquipment.transform);
            newItemUI._item = item;
            /* newItemUI._textInfo.text = $"{item._quantity}";
             newItemUI._textInfo.gameObject.SetActive(true);*/
            newItemUI.OnInit();
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            _itemPunchingEquipment.ItemBase = newItemUI;
            _itemPunchingEquipment.Item = item;
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }
        public void UpdatePuching(Item item)
        {
            if (_itemPunchingEquipment.Item._itemId != item._itemId)
            {
                _ListItemSend.Remove(item);
                _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                Destroy(_itemPunchingEquipment.ItemBase.gameObject);
            }
            else
            {
                _ListItemSend.Remove(_itemPunchingEquipment.Item);
                _itemPunchingEquipment.Item = item;
                _itemPunchingEquipment.ItemBase._item = item;
                _ListItemSend.Add(item);

            }
        }
        //Khảm ngọc trang bị

        public void AddItemToGem(Item item)
        {
            var newItemUI = Instantiate(_itemUpgradePre);
            switch (item._template._typeBody)
            {
                case -1:
                    if (_GemStone.ItemBase != null)
                    {
                        if (_GemStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_GemStone.Item);
                            _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_GemStone.Item);
                            Destroy(_GemStone.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_GemStone.gameObject.transform, false);
                    _GemStone.ItemBase = newItemUI;
                    _GemStone.Item = item;

                    break;
                default:
                    if (_itemGemStone.ItemBase != null)
                    {
                        if (_itemGemStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_itemGemStone.Item);
                            _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.AddItem(_itemGemStone.Item);
                            Destroy(_itemGemStone.ItemBase.gameObject);
                        }
                    }
                    newItemUI.gameObject.transform.SetParent(_itemGemStone.gameObject.transform, false);
                    _itemGemStone.ItemBase = newItemUI;
                    _itemGemStone.Item = item;
                    break;
            }
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI._textInfo.text = $"{item._quantity}";
            newItemUI._textInfo.gameObject.SetActive(true);
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
        }

        public void UpdateGem(Item item)
        {
            if (item._indexUI == _itemGemStone.Item._indexUI)
            {
                if (_itemGemStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                    Destroy(_itemGemStone.ItemBase.gameObject);
                }
                else
                {
                    _ListItemSend.Remove(_itemGemStone.Item);
                    _itemGemStone.Item = item;
                    _itemGemStone.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _itemGemStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
            if (item._indexUI == _GemStone.Item._indexUI)
            {
                if (_GemStone.Item._itemId != item._itemId)
                {
                    _ListItemSend.Remove(item);
                    _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                    Destroy(_GemStone.ItemBase.gameObject);
                }
                else
                {
                    _ListItemSend.Remove(_GemStone.Item);
                    _GemStone.Item = item;
                    _GemStone.ItemBase._item = item;
                    _ListItemSend.Add(item);
                    ItemUpgrade itemUpgrade = _GemStone.ItemBase.GetComponent<ItemUpgrade>();
                    itemUpgrade._textInfo.text = $"{item._quantity}";
                }
            }
        }
        public void Hide()
        {
            UIManager.Instance.SelectUI(null);

            foreach (var item in _listItemBaseUpgrade)
            {
                Destroy(item.gameObject);
            }
            _Stone.Item = new Item();
            _ItemUpgrage.Item = new Item();
            _UpgrageStone.Item = new Item();
            _luckyStone.Item = new Item();
            _ProtectionStone.Item = new Item();
            _itemPunchingEquipment.Item = new Item();
            _itemGemStone.Item = new Item();
            _GemStone.Item = new Item();

            UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.UpdateInventory();

            GameServer.gI().UpdateBag();
        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
            UIManager.Instance.SettranformUIInventory(_viewShop);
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
        /*private void CreateActionButton(UIShowItem uIShowItem, string label, UnityAction action)
        {
            var btn = uIShowItem.CreateButtonconfirm();
            btn._des.text = label;
            btn.button.onClick.AddListener(() =>
            {
                action?.Invoke();
                uIShowItem.CloseMe();
                _currentItemSelect = null;
                _useItem.gameObject.SetActive(false);
            });
        }*/

    }
}

