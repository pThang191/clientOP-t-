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

                        if (type == 23 && count < 3 )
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
        public void Set(TypeUpgarade typeUpgarade, string namedd = "Nâng Cấp", string info = null, int typeSend = -1)
        {
            _listContent.Add(UIManager.Instance.GetInventory());
            _listContent.Add(_contenUpgrage);
            _TypeUpgarade = typeUpgarade;
            _titleUpgrade._nameaShop.text = namedd;
            _typeSend = typeSend;
            if (info != null) { _DesShop.text = AddLineBreakAfterPeriod(info); }

            foreach (var item in updateTypes)
            {
                if (item.TypeUpgarade == _TypeUpgarade)
                {
                    item.gameObject.SetActive(true);
                }
                else
                {
                    item.gameObject.SetActive(false);
                }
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
          
            foreach (var item in _listItemBaseUpgrade)
            {
                Destroy(item.gameObject);
            }
            _listItemBaseUpgrade.Clear();
           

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

