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
        public List<UpgradeType> updateTypes2;
        public int _typeSend;
        [Header("FrameUpgrageItem")]
        public ItemSlot _ItemUpgrage;
        public TextMeshProUGUI _nameItem;
        public ItemSlot _luckyStone;
        public ItemSlot _UpgrageStone;
        public ItemSlot _ProtectionStone;
        public TextMeshProUGUI _InfoUpgradeItemOld;
        public TextMeshProUGUI _InfoUpgradeItemNew;
        public TextMeshProUGUI _beriUpdateItem;
        public TextMeshProUGUI _rateUpgradeItem;
        public TextMeshProUGUI _StoneUpgrateItemNeed;
        public int _StoneNeed;
        [Header("FrameUpgrageStone")]
        public ItemSlot _Stone;
        public ItemSlot _StoneNew;       
        public int _QuantityStone;
        public TextMeshProUGUI _goldStone;
        public TextMeshProUGUI _rateStone;
        public TextMeshProUGUI _quantityStone;
        [Header("FramePunchingEquipment")]
        public ItemSlot _itemPunchingEquipment;
        public TextMeshProUGUI _goldPuching;
        public TextMeshProUGUI _ratePuching;
        [Header("FrameGemStone")]
        public ItemSlot _itemGemStone;
        public ItemSlot _GemStone;
        public List<Item> _listitemUpGradeShow;
        public List<Item> _listitemOtherShow;
        public List<ItemBase> _listItemBaseUPgradeShow;
        public List<ItemBase> _listItemBaseotherShow;
        public List<ItemSlot> _listItemSlotUPgradeShow;
        public List<ItemSlot> _listItemSlototherShow;
        [Header("ContentUpgrade2")]
        public GameObject _contenUpgradeItem1;
        public GameObject _contenUpgradeItem2;
        public GameObject _contenUpgradeStone;
        public GameObject _contenPuchingItem;
        public GameObject _conten_ProtectionStone1;
        public GameObject _conten_ProtectionStone2;
        public GameData gameData => GameData.Instance;
        public override void Init()
        {
            try
            {
                base.Init();

                if (GameData.HasInstance)
                {
                   // _luongkhoa.text = "Lượng Khóa: " + GameData.Instance._DataMain._luongKhoa.ToString("N0");
                   // _luong.text = "Lượng: " + GameData.Instance._DataMain._luong.ToString("N0");
                    //_yen.text = "Yên: " + GameData.Instance._DataMain._yen.ToString("N0");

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
        public void UpdateItemShow()
        {
            var itemBag = GameData.Instance._DataMain._listItemBag;

            // Xóa các item không còn tồn tại khỏi _listItemSlotUPgradeShow
            List<ItemSlot> removeUpgradeSlots = new List<ItemSlot>();
            foreach (var slot in _listItemSlotUPgradeShow)
            {
                var match = itemBag.FirstOrDefault(x => x._indexUI == slot.Item._indexUI);
                if (match != null)
                {
                    slot.Item = match;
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

            // Xử lý _listItemSlototherShow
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

            // Kiểm tra lại itemBag để thêm item mới nếu chưa hiển thị
            foreach (var item in itemBag)
            {
                bool inUpgrade = _listitemUpGradeShow.Any(i => i._indexUI == item._indexUI);
                bool inOther = _listitemOtherShow.Any(i => i._indexUI == item._indexUI);

                Debug.Log("ssaa:" + inUpgrade+"___" + inOther);
                if (!inUpgrade && !inOther)
                {
                    var template = item._template;
                    var type = template._type;
                    var typeBody = template._typeBody;

                    bool isUpgrade = false;
                    bool isOther = false;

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
                    }

                    if (isUpgrade) _listitemUpGradeShow.Add(item);
                    if (isOther) _listitemOtherShow.Add(item);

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
                    }
                   
                    if (isOther )
                    {
                        ItemSlot itemSlot=null;
                        foreach (var data in _listItemSlototherShow)
                        {
                            if (!data.ItemBase.gameObject.activeInHierarchy)
                            {
                                switch (_TypeUpgarade)
                                {
                                    case TypeUpgarade.FrameUpgrageStone :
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
                        if(itemSlot is null)
                        {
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

        public void Create()
        {
            foreach(var data in GameData.Instance._DataMain._listItemBag)
            {
                var template = data._template;
                var type = template._type;
                var typeBody = template._typeBody;
                switch (_TypeUpgarade)
                {
                    case TypeUpgarade.FrameUpgrageStone:
                        if (type is 8 or 10 or 11)
                        {
                            _listitemOtherShow.Add(data);
                        }
                       
                        break;
                    case TypeUpgarade.FrameUpgrageItem:
                        if(type >= 1 && type <= 6)
                        {
                            _listitemUpGradeShow.Add(data);
                        }
                        if(type is 8 or 10 or 11)
                        {
                            _listitemOtherShow.Add(data);
                        }
                        break;
                    case TypeUpgarade.FramePunchingEquipment:
                        if (typeBody >= 1 && typeBody <= 6)
                        {
                            _listitemUpGradeShow.Add(data);
                        }
                        break;
                    case TypeUpgarade.FrameGemStone:
                        if (typeBody != -1)
                        {
                            _listitemUpGradeShow.Add(data);
                        }
                        if(type is 16)
                        {
                            _listitemOtherShow.Add(data);
                        }
                        break;
                }
            }
            var vbn = new GameObject();
            var vbn2 = new GameObject();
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
            }
            foreach (var item in _listitemOtherShow)
            {
                var slot = Instantiate(_itemSlot, vbn.transform);
                ItemUpgrade Item = slot.ItemBase.GetComponent<ItemUpgrade>() ;
                Item._rectTransform.localPosition = Vector3.zero;             
                slot.Item = item;
                Item._textInfo.text = $"{item._quantity}";
                Item._textInfo.gameObject.SetActive(true);
                slot.gameObject.SetActive(true);
                Item.gameObject.SetActive(true);
                _listItemSlototherShow.Add(slot);
            }
            foreach (var item in _listitemUpGradeShow)
            {
                var slot = Instantiate(_itemSlot, vbn2.transform);              
                ItemUpgrade Item = slot.ItemBase.GetComponent<ItemUpgrade>();    
                Item._rectTransform.localPosition=Vector3.zero;             
                slot.Item = item;
                slot.gameObject.SetActive(true);
                Item.gameObject.SetActive(true);
                _listItemSlotUPgradeShow.Add(slot);
            }
            if (_listItemSlototherShow.Count < 30)
            {
                for (int i = _listItemSlototherShow.Count; i < 30; i++)
                {
                    var slot = Instantiate(_itemSlot, vbn.transform);
                    slot.gameObject.SetActive(true);
                    slot.Item=new Item();
                    _listItemSlototherShow.Add(slot);
                }
            }
            if (_listItemSlotUPgradeShow.Count < 30)
            {
                for (int i = _listItemSlotUPgradeShow.Count; i < 30; i++)
                {
                    var slot1 = Instantiate(_itemSlot, vbn2.transform);
                    slot1.gameObject.SetActive(true);
                    slot1.Item = new Item();
                    _listItemSlotUPgradeShow.Add(slot1);
                }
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
            RemoveItem(item);
            //UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).UIInventory.RemoveItem(item);
        }
        public void RemoveItem(Item item)
        {
            foreach(var data in _listItemSlotUPgradeShow)
            {
                if (data.Item._indexUI == item._indexUI)
                {
                    if (data.ItemBase != null)
                    {
                        data.ItemBase.gameObject.SetActive(false);                      
                        UIManager.Instance.SelectUI(null);
                        break;
                    }
                }
            }
            foreach (var data in _listItemSlototherShow)
            {
                if (data.Item._indexUI == item._indexUI)
                {
                    if (data.ItemBase != null)
                    {
                        data.ItemBase.gameObject.SetActive(false);
                        ItemUpgrade itemUpgrade=data.ItemBase.GetComponent<ItemUpgrade>();
                        if (itemUpgrade != null)
                        {
                            itemUpgrade._textInfo.gameObject.SetActive(false);
                        }                      
                        UIManager.Instance.SelectUI(null);
                        break;
                    }
                }
            }


        }
        public void AddItemToSlot(Item item)
        {
            foreach (var data in _listItemSlotUPgradeShow)
            {
                if (data.Item._indexUI == item._indexUI)
                {
                    if (data.ItemBase != null)
                    {
                        data.ItemBase.gameObject.SetActive(true);
                        data.ItemBase.OnInit();
                        UIManager.Instance.SelectUI(null);
                        break;
                    }
                }
            }
            foreach (var data in _listItemSlototherShow)
            {
                if (data.Item._indexUI == item._indexUI)
                {
                    if (data.ItemBase != null)
                    {
                        data.ItemBase.gameObject.SetActive(true);
                        ItemUpgrade itemUpgrade = data.ItemBase.GetComponent<ItemUpgrade>();
                        if (itemUpgrade != null)
                        {
                            itemUpgrade._textInfo.gameObject.SetActive(true);    
                            foreach(var data1 in gameData._DataMain._listItemBag)
                            {
                                if (data1._indexUI == item._indexUI)
                                {
                                    data.Item = data1;
                                    data.ItemBase._item=data1;
                                    itemUpgrade._textInfo.text = $"{data1._quantity}";
                                }
                            }
                        }
                        data.ItemBase.OnInit();
                        UIManager.Instance.SelectUI(null);
                        break;
                    }
                }
            }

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
            AddItemToSlot(slot.Item);
            if (slot.ItemBase.gameObject.activeInHierarchy)
            {
                _ListItemSend.Remove(slot.Item);
                _listItemBaseUpgrade.Remove(slot.ItemBase);
               
               slot.ItemBase.gameObject.SetActive(false);
            }           
            slot.Item = new Item();
            HideInfoUpgradeItem();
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
            foreach (var item in updateTypes2)
            {
                bool shouldShow = item.TypeUpgarade == _TypeUpgarade;
                if (item.gameObject.activeSelf != shouldShow)
                    item.gameObject.SetActive(shouldShow);
            }
            Create();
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
                    
                    if (UIManager.Instance._UIInventory._itemSlotList[_Stone.Item._indexUI].Item._itemId > 0)
                    {
                        UpdateStone(UIManager.Instance._UIInventory._itemSlotList[_Stone.Item._indexUI].Item);
                    }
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
                    if (UIManager.Instance._UIInventory._itemSlotList[_ItemUpgrage.Item._indexUI].Item._itemId > 0)
                    {
                        UpdateItemFrameUpgrageItem(UIManager.Instance._UIInventory._itemSlotList[_ItemUpgrage.Item._indexUI].Item);
                    }
                    else
                    {

                    }
                    if (UIManager.Instance._UIInventory._itemSlotList[_UpgrageStone.Item._indexUI].Item._itemId > 0)
                    {
                        UpdateItemFrameUpgrageItem(UIManager.Instance._UIInventory._itemSlotList[_UpgrageStone.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_UpgrageStone.Item);
                        _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                        _UpgrageStone.ItemBase.gameObject.SetActive(false);
                        HideInfoUpgradeItem();
                    }
                    if (UIManager.Instance._UIInventory._itemSlotList[_luckyStone.Item._indexUI].Item._itemId > 0)
                    {
                        UpdateItemFrameUpgrageItem(UIManager.Instance._UIInventory._itemSlotList[_luckyStone.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_luckyStone.Item);
                        _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                        _luckyStone.ItemBase.gameObject.SetActive(false);
                    }
                    if (UIManager.Instance._UIInventory._itemSlotList[_ProtectionStone.Item._indexUI].Item._itemId > 0)
                    {
                        UpdateItemFrameUpgrageItem(UIManager.Instance._UIInventory._itemSlotList[_ProtectionStone.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_ProtectionStone.Item);
                        _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                        _ProtectionStone.ItemBase.gameObject.SetActive(false);
                    }
                    
                   
                    break;
                case TypeUpgarade.FramePunchingEquipment:
                    if (UIManager.Instance._UIInventory._itemSlotList[_itemPunchingEquipment.Item._indexUI].Item._itemId > 0)
                    {
                        UpdatePuching(UIManager.Instance._UIInventory._itemSlotList[_itemPunchingEquipment.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_itemPunchingEquipment.Item);
                        _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                        _itemPunchingEquipment.ItemBase.gameObject.SetActive(false);
                        HideInfoPuching();
                    }
                  

                    break;
                case TypeUpgarade.FrameGemStone:
                    if (UIManager.Instance._UIInventory._itemSlotList[_itemGemStone.Item._indexUI].Item._itemId >0)
                    {
                        UpdateGem(UIManager.Instance._UIInventory._itemSlotList[_itemGemStone.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_itemGemStone.Item);
                        _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                        _itemGemStone.ItemBase.gameObject.SetActive(false);
                    }
                    if (UIManager.Instance._UIInventory._itemSlotList[_GemStone.Item._indexUI].Item._itemId >0)
                    {
                        UpdateGem(UIManager.Instance._UIInventory._itemSlotList[_GemStone.Item._indexUI].Item);
                    }
                    else
                    {
                        _ListItemSend.Remove(_GemStone.Item);
                        _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                        _GemStone.ItemBase.gameObject.SetActive(false);
                    }
                    
                    break;
            }
        }
        //ghepda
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
        public void HideInfoStone()
        {
            if (_StoneNew.ItemBase.gameObject.activeInHierarchy)
            {
                _Stone.ItemBase.gameObject.SetActive(false);        
                _StoneNew.Item=new Item();  
            }
            _quantityStone.text=string.Empty;
        }
        public void SetInfoStone2(int gold, float rate, int soluong)
        {
            _QuantityStone=soluong;
            _quantityStone.text = $"{_Stone.Item._quantity}/{soluong}";
           
        }
        public void AddItemMainStone(Item item)
        {
            ItemBase newItemUI = _Stone.ItemBase;
            if (_Stone.ItemBase.gameObject.activeInHierarchy)
            {
                if (_Stone.Item._indexUI != item._indexUI)
                {
                    _ListItemSend.Remove(_Stone.Item);
                    _listItemBaseUpgrade.Remove(_Stone.ItemBase);
                    AddItemToSlot(_Stone.Item); 
                }
            }
            GameServer.gI().SendItemTo(2,(short) item._indexUI);          
            newItemUI._item = item;
            _quantityStone.text = $"{item._quantity}/{_QuantityStone}";           
            newItemUI.OnInit();          
            newItemUI.gameObject.SetActive(true);          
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
                _listitemOtherShow.Remove(item);
                _Stone.ItemBase.gameObject.SetActive(false);
                HideInfoStone();
            }
            else
            {
                _ListItemSend.Remove(_Stone.Item);
                _Stone.Item = item;
                _Stone.ItemBase._item = item;
                _ListItemSend.Add(item);
                _quantityStone.text = $"{item._quantity}/{_QuantityStone}";
            }

        }
        //Nâng Cấp Trang Bị
        public void SetInfoUpgradeItem(Item oldItem)
        {
            StringBuilder sbLeft = new StringBuilder();
            StringBuilder sbRight = new StringBuilder();
            var Item = _ItemUpgrage.Item;
            var oldOptions = Item._itemOption?.ToList() ?? new List<ItemOption>();
            var newOptions = oldItem._itemOption?.ToList() ?? new List<ItemOption>();

            foreach (var newOpt in newOptions)
            {
                if (newOpt?._optionTemplate == null) continue;
                int id = newOpt._optionTemplate.id;

                // Bỏ qua các id không muốn hiển thị
                if (id == 8 || id == 22|| id ==9) continue;

                // Tìm option cũ có cùng ID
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
        public void HideInfoUpgradeItem()
        {
            _InfoUpgradeItemOld.text = string.Empty;
            _InfoUpgradeItemNew.text =string.Empty;
            _beriUpdateItem.text = string.Empty;
            _StoneUpgrateItemNeed.text = string.Empty;
            _rateUpgradeItem.text = string.Empty;
        }
        public static string ColorWrap(string text, string colorHex) => $"<color={colorHex}>{text}</color>";
        public void SetRateUpgradeItem(float rate, int beri, int idstone, int quantitystone, string nameStone)
        {
            _rateUpgradeItem.text=$"Tỉ lệ: {rate} %";
            _beriUpdateItem.text = $"Beri: {beri}";
            _StoneNeed=quantitystone;
            _StoneUpgrateItemNeed.text=$"Cần {quantitystone} {nameStone} ";
        }
        public void AddItemToMainUpgrage(Item item)
        {       
            ItemBase newItemUI=null;
            switch (item._template._type)
            {
                case 8:
                    if (_UpgrageStone.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_UpgrageStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_UpgrageStone.Item);
                            _listItemBaseUpgrade.Remove(_UpgrageStone.ItemBase);
                            AddItemToSlot(_UpgrageStone.Item);                          
                            
                        }
                    }                                   
                    _UpgrageStone.Item = item;
                    newItemUI = _UpgrageStone.ItemBase;                
                    break;
                case 10:
                    if (_ProtectionStone.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_ProtectionStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_ProtectionStone.Item);
                            _listItemBaseUpgrade.Remove(_ProtectionStone.ItemBase);
                            AddItemToSlot(_ProtectionStone.Item);                         
                        }
                    }                  
                    _ProtectionStone.Item = item;
                    newItemUI = _ProtectionStone.ItemBase;                 
                    break;
                case 11:
                    if (_luckyStone.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_luckyStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_luckyStone.Item);
                            _listItemBaseUpgrade.Remove(_luckyStone.ItemBase);
                            AddItemToSlot(_luckyStone.Item);                           
                        }
                    }

                    newItemUI = _luckyStone.ItemBase;
                    _luckyStone.Item = item;
                    break;
                case >= 1 and <= 6:
                    if (_ItemUpgrage.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_ItemUpgrage.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_ItemUpgrage.Item);
                            _listItemBaseUpgrade.Remove(_ItemUpgrage.ItemBase);                          
                            AddItemToSlot(_ItemUpgrage.Item);                          
                        }
                    }
                    GameServer.gI().SendItemTo(0, (short)item._indexUI);

                    newItemUI = _ItemUpgrage.ItemBase;
                    _ItemUpgrage.Item = item;
                    break;
            }
            newItemUI._item = item;
            newItemUI.OnInit();
            ItemUpgrade itemUpgrade=newItemUI.GetComponent<ItemUpgrade>();
            itemUpgrade._textInfo.text = $"{item._quantity}";
            itemUpgrade._textInfo.gameObject.SetActive(true);          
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
                    _ItemUpgrage.ItemBase.gameObject.SetActive(false);
                    HideInfoUpgradeItem();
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
                    _UpgrageStone.ItemBase.gameObject.SetActive(false);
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
                    _luckyStone.ItemBase.gameObject.SetActive(false);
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
                    _ProtectionStone.ItemBase.gameObject.SetActive(false);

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
        public void SetInfoPuching(int gold, float rate)
        {
            _goldPuching.text = $"{gold}";
            _ratePuching.text = $"Tỷ lệ: {rate}%";
        }
        public void HideInfoPuching()
        {
            _goldPuching.text=string.Empty;
            _ratePuching.text=string .Empty;
        }
        public void AddItemToPunchingEquipment(Item item)
        {
            if (_itemPunchingEquipment.ItemBase.gameObject.activeInHierarchy)
            {
                if (_itemPunchingEquipment.Item._indexUI != item._indexUI)
                {
                    _ListItemSend.Remove(_Stone.Item);
                    _listItemBaseUpgrade.Remove(_itemPunchingEquipment.ItemBase);
                    AddItemToSlot(_itemPunchingEquipment.Item);                  
                    HideInfoPuching();
                }
            }
            GameServer.gI().SendItemTo(1, (short)item._indexUI);
            var newItemUI = _itemPunchingEquipment.ItemBase;
            newItemUI._item = item;         
            newItemUI.OnInit();           
            newItemUI.gameObject.SetActive(true);          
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
                _itemPunchingEquipment.ItemBase.gameObject.SetActive(false);
            }
            else
            {
                _ListItemSend.Remove(_itemPunchingEquipment.Item);
                _itemPunchingEquipment.Item = item;
                _itemPunchingEquipment.ItemBase._item = item;
                _ListItemSend.Add(item);
                HideInfoPuching();

            }
        }
        //Khảm ngọc trang bị

        public void AddItemToGem(Item item)
        {
            ItemBase newItemUI = null;
            switch (item._template._typeBody)
            {
                case -1:
                    if (_GemStone.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_GemStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_GemStone.Item);
                            _listItemBaseUpgrade.Remove(_GemStone.ItemBase);
                            AddItemToSlot(_GemStone.Item);                           
                        }
                    }
                    newItemUI = _GemStone.ItemBase;                  
                    _GemStone.Item = item;

                    break;
                default:
                    if (_itemGemStone.ItemBase.gameObject.activeInHierarchy)
                    {
                        if (_itemGemStone.Item._indexUI != item._indexUI)
                        {
                            _ListItemSend.Remove(_itemGemStone.Item);
                            _listItemBaseUpgrade.Remove(_itemGemStone.ItemBase);
                            AddItemToSlot(_itemGemStone.Item);                         
                        }
                    }    
                    newItemUI = _itemGemStone.ItemBase;
                    _itemGemStone.Item = item;
                    break;
            }
            newItemUI._item = item;
            newItemUI.OnInit();
            ItemUpgrade itemUpgrade=newItemUI.GetComponent<ItemUpgrade>();
            itemUpgrade._textInfo.text = $"{item._quantity}";
            itemUpgrade._textInfo.gameObject.SetActive(true);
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
                    _itemGemStone.ItemBase.gameObject.SetActive(false);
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
                    _GemStone.ItemBase.gameObject.SetActive(false);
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
               item.gameObject.SetActive(false);
            }
            _Stone.Item = new Item();
            _ItemUpgrage.Item = new Item();
            _UpgrageStone.Item = new Item();
            _luckyStone.Item = new Item();
            _ProtectionStone.Item = new Item();
            _itemPunchingEquipment.Item = new Item();
            _itemGemStone.Item = new Item();
            _GemStone.Item = new Item();
            foreach(var item in _listItemSlotUPgradeShow)
            {
                Destroy(item.gameObject);
            }
            foreach(var item in _listItemSlototherShow)
            {
                Destroy(item.gameObject);
            }
            _listItemSlototherShow.Clear();
            _listItemSlotUPgradeShow.Clear();
            _listItemBaseUpgrade.Clear();
            _listItemSlotUPgradeShow.Clear();
            _listitemOtherShow.Clear();
            _listitemUpGradeShow.Clear();
            HideInfoPuching();
            HideInfoStone();
            HideInfoUpgradeItem();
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
        

    }
}

