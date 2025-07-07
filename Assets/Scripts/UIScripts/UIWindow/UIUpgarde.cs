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
        UpLevel,
        NewUP
    }
    public class UIUpgarde : UIBase
    {

        [Header("Prefab")]
        public ItemUpgrade _itemUpgradePre;
        public ItemInventory _ItemInventoryPre;
        public ItemSlot _itemSlot;
        [Header("GameObject")]
        public TitleShop _inventory;
        public TitleShop _titleUpgrade;
        public GameObject _contenUpgrage;
        public GameObject _contenTitleShop;
        public List<TitleShop> _listButtonShop;
        public List<GameObject> _listContent;
        private TitleShop currentSelected;
        public List<ItemSlot> _itemSlotList;
        public Item _currentItemSelect;
        [Header("Other")]
        public TextMeshProUGUI _luongkhoa;
        public TextMeshProUGUI _luong;      
        public TextMeshProUGUI _yen;
        public TextMeshProUGUI _Des;
        public TextMeshProUGUI _NameItem;
        public TextMeshProUGUI _DesShop;
        public Button _useItem;
        public Button _StartUpgrage;
        public GameObject _viewShop;
        public ScrollRect _scrollRect;
        [Header("Upgrade")]
        public ItemSlot ItemSlotOldLevel;
        public TextMeshProUGUI _levelOld;
        public ItemSlot ItemSlotNewLevel;
        public TextMeshProUGUI _levelNew;
        public ItemSlot ItemSlotNew;
        public GameObject _upgradeLevel;
        public GameObject _upgradenew;
        public List<ItemSlot> _listItemSlotUpgrade;
        public List<ItemBase> _listItemBaseUpgrade;
        [Header("Upgrade")]
        public List<Item> _ListItemSend;
        public TypeUpgarade _TypeUpgarade;
        public ItemSlot _itemSlotCurrent;
        public int _typeSend;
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
                _useItem.onClick.AddListener(() =>
                {
                    ShowUseItem();
                });
                _StartUpgrage.onClick.AddListener(() =>
                {
                    SendToServer();
                });
                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe<Item>(ListEvent.AddItemToUpgrade.ToString(), AddItemToUpgrade);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            }
            catch(Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
           
        }

        public void AddItemToUpgrade(Item item)
        {
            UIManager.Instance.SelectUI(null);
            if (!CheckType(item)) return;          
            if (item._template._typeBody == -1)
            {
                var emptySlot = _listItemSlotUpgrade.FirstOrDefault(slot => slot.ItemBase == null);
                if (emptySlot != null)
                {
                    CreateAndAssignUpgradeItem(emptySlot, item);
                    return;
                }
            }
            else
            {              
                AddItemToMainSlot(item);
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

        public void SetItemNewUp(Item item)
        {
            if (ItemSlotNewLevel.ItemBase != null)
            {
                ItemBase itemBase = ItemSlotNewLevel.ItemBase;                            
                Destroy(itemBase.gameObject);    
                
            }
            var newitem = Instantiate(_itemUpgradePre, ItemSlotNewLevel.transform);
            ItemSlotNewLevel.ItemBase = newitem;
            newitem._item = item;
            ItemSlotNewLevel.Item = item;
            _levelNew.text = $"(+{item.FindLevelItem()})";

            newitem.OnInit();          
            newitem._rectTransform.localPosition = Vector3.zero;
            newitem.gameObject.SetActive(true);
        }
        //add Item to MainSlot
        public void AddItemToMainSlot(Item item)
        {
           
            if (ItemSlotOldLevel.ItemBase != null)
            {
                _ListItemSend.Remove(ItemSlotOldLevel.Item);
                _listItemBaseUpgrade.Remove(ItemSlotOldLevel.ItemBase);
                GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), ItemSlotOldLevel.Item);
                Destroy(ItemSlotOldLevel.ItemBase.gameObject);
            }

            
            var newItemUI = Instantiate(_itemUpgradePre, ItemSlotOldLevel.transform);
            newItemUI._item = item;
            newItemUI.OnInit();
            newItemUI._rectTransform.localPosition = Vector3.zero;
            newItemUI.gameObject.SetActive(true);
            
            ItemSlotOldLevel.ItemBase = newItemUI;
            ItemSlotOldLevel.Item = item;

            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newItemUI);
            GameData.Instance._DataMain._listItemBag.Remove(item);
            GameEvent.Instance.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);

            
            if (_typeSend is 5 or 6)
                _levelOld.text = $"(+{item.FindLevelItem()})";

            
            switch (_typeSend)
            {
                case 5:
                    GameServer.gI().SendItemTo(0, (short)item._indexUI);
                    break;
                case 7:
                    GameServer.gI().SendItemTo(1, (short)item._indexUI);
                    break;
            }
        }


        public void AddItemToOtherSlot(Item item)
        {
            if (!CheckType(item,true)) return;
            if (ItemSlotNewLevel.ItemBase != null)
            {
                ItemBase itemBase = ItemSlotNewLevel.ItemBase;
                _ListItemSend.Remove(ItemSlotNewLevel.Item);
                _listItemBaseUpgrade.Remove(ItemSlotNewLevel.ItemBase);
                Destroy(itemBase.gameObject);
                GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), ItemSlotNewLevel.Item);

            }
            var newitem = Instantiate(_itemUpgradePre, ItemSlotNewLevel.transform);
            ItemSlotNewLevel.ItemBase = newitem;
            newitem._item = item;
            ItemSlotNewLevel.Item = item;
            newitem.OnInit();
            if(_typeSend is 5 or 6)
            {
                _levelNew.text = $"(+{item.FindLevelItem()})";
            }
            _ListItemSend.Add(item);
            _listItemBaseUpgrade.Add(newitem);
            newitem._rectTransform.localPosition = Vector3.zero;
            newitem.gameObject.SetActive(true);
            GameData.Instance._DataMain._listItemBag.Remove(item);
            GameEvent.Instance.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);
           
        }
        public bool CheckType(Item item, bool isCH = false)
        {
            var template = item._template;
            var type = template._type;
            var typeBody = template._typeBody;
            int count = _ListItemSend.Count;

            switch (_typeSend)
            {
                case 0:
                    return type == 20;

                case 1:
                    return (type == 20 || typeBody != -1) && count < 2;

                case 2:
                    return type == 20 && count < 1;

                case 3:
                    return typeBody != -1;

                case 4:
                    return type == 18;

                case 5:
                    return (type == 18 || typeBody != -1) && count < 14;

                case 6:
                    if (!isCH)
                    {
                        if (typeBody != -1 && count < 3 && item.FindLevelItem() > 0)
                            return true;

                        if (type == 23 && count < 3 &&
                            ItemSlotOldLevel.ItemBase != null && ItemSlotNewLevel.ItemBase != null)
                            return true;
                    }
                    else
                    {
                        if (ItemSlotOldLevel?.Item != null)
                        {
                            return typeBody != -1 &&
                                   count < 3 &&
                                   ItemSlotOldLevel.Item.FindLevelItem() > item.FindLevelItem();
                        }
                        return false;
                    }
                    break;

                case 7:
                    return typeBody != -1 && count < 1;
            }

            return false;
        }

        public void RemoveItemToUpgrade(Item item)
        {
            UIManager.Instance.SelectUI(null);

            if (item == ItemSlotOldLevel.Item)
            {
                RemoveItemSlot(ItemSlotOldLevel);
                _levelNew.text = null;
                _levelOld.text = null;

                if (ItemSlotNewLevel.ItemBase != null)
                    Destroy(ItemSlotNewLevel.ItemBase.gameObject);

                return;
            }

            if (_typeSend == 6 && item == ItemSlotNewLevel.Item)
            {
                RemoveItemSlot(ItemSlotNewLevel);
                _levelNew.text = null;
                return;
            }

            foreach (var slot in _listItemSlotUpgrade)
            {
                if (slot.ItemBase != null && slot.Item._indexUI == item._indexUI)
                {
                    RemoveItemSlot(slot);
                    return;
                }
            }
        }
        public void RemoveAllItem()
        {
            UIManager.Instance.SelectUI(null);

            if (ItemSlotOldLevel.ItemBase != null)
                RemoveItemSlot(ItemSlotOldLevel);

            if (_typeSend is 5 or 6 or 7 && ItemSlotNewLevel.ItemBase != null)
                RemoveItemSlot(ItemSlotNewLevel);

            foreach (var slot in _listItemSlotUpgrade)
                RemoveItemSlot(slot);

            _levelNew.text = null;
            _levelOld.text = null;
            _ListItemSend.Clear();
            _listItemBaseUpgrade.Clear();
        }
        private void RemoveItemSlot(ItemSlot slot)
        {
            if (slot.ItemBase != null)
            {
                _ListItemSend.Remove(slot.Item);
                _listItemBaseUpgrade.Remove(slot.ItemBase);
                GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), slot.Item);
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
                    _useItem.gameObject.SetActive(false);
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

            currentSelected = clicked;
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
        public void Set(TypeUpgarade typeUpgarade, string namedd = "Nâng Cấp", string info = null, int typeSend = -1)
        {
            _listContent.Add(UIManager.Instance.GetInventory());
            _listContent.Add(_contenUpgrage);
            _TypeUpgarade = typeUpgarade;
            _titleUpgrade._nameaShop.text = namedd;
            _typeSend = typeSend;
            if (info != null) { _DesShop.text = AddLineBreakAfterPeriod(info); }

            switch (typeUpgarade)
            {
                case TypeUpgarade.UpLevel:

                    _upgradeLevel.SetActive(true);
                    _upgradenew.SetActive(false);
                    break;
                case TypeUpgarade.NewUP:

                    _upgradeLevel.SetActive(false);
                    _upgradenew.SetActive(true);
                    break;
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
        public void Hide()
        {
            UIManager.Instance.SelectUI(null);
            _upgradeLevel.SetActive(false);
            _upgradenew.SetActive(false);
            foreach (var item in _listItemBaseUpgrade)
            {
                Destroy(item.gameObject);
            }
            _listItemBaseUpgrade.Clear();
            if (ItemSlotOldLevel.transform.childCount > 1)
            {
                var de = ItemSlotOldLevel.transform.GetChild(1);
                Destroy(de.gameObject);
            }
            if (ItemSlotNewLevel.transform.childCount > 1)
            {
                var de = ItemSlotNewLevel.transform.GetChild(1);
                Destroy(de.gameObject);
            }
            if (ItemSlotNew.transform.childCount > 0)
            {
                var de = ItemSlotNewLevel.transform.GetChild(0);
                Destroy(de.gameObject);
            }
            foreach (var item in _ListItemSend)
            {              
                GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), item);
            }
            _ListItemSend.Clear();
            if (ItemSlotNewLevel.ItemBase != null)
            {
                ItemBase itemBase = ItemSlotNewLevel.ItemBase;
                Destroy(itemBase.gameObject);

            }
            _levelNew.text = null;
            _levelOld.text = null;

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
            _itemSlotCurrent = itemSlot;
            if (item != null && item._itemId > 0)
            {
                _currentItemSelect = item;
                ShowUseItem();
            }
            else
            {
                _currentItemSelect = null;
            }        
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe<Item>(ListEvent.AddItemToUpgrade.ToString(), AddItemToUpgrade);


            _useItem.onClick.RemoveAllListeners();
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
            gameObject.SetActive(false);
            _typeSend = -1;
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy || _currentItemSelect == null) return;

            _useItem.gameObject.SetActive(true);

            var uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uIShowItem == null) return;

            if (_listContent[0].activeInHierarchy)
            {
                CreateActionButton(uIShowItem, "Thêm", () => AddItemToUpgrade(_currentItemSelect));

                if (_typeSend == 6)
                {
                    CreateActionButton(uIShowItem, "Thêm Vào Chuyển Hóa", () => AddItemToOtherSlot(_currentItemSelect));
                }
            }
            else
            {
                CreateActionButton(uIShowItem, "Bỏ ra", () => RemoveItemToUpgrade(_currentItemSelect));
            }
            uIShowItem.OpenMe();
            _useItem.gameObject.SetActive(false);
        }
        private void CreateActionButton(UIShowItem uIShowItem, string label, UnityAction action)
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
        }

    }
}

