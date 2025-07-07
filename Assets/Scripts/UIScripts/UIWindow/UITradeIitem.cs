using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.UIWindow
{
    public class UITradeIitem : UIBase
    {
        public TextMeshProUGUI _xu;
        public TextMeshProUGUI _luong;
        public TextMeshProUGUI _yen;
        public TextMeshProUGUI _infoOther;
        public TextMeshProUGUI _DesItem;
        public Item _currentItemSelect;
        public List<ItemSlot> _ListItemSlotTrade;
        public List<ItemSlot> _ListItemSlotReceived;
        public ItemSlot _itemSlotCurrent;
        public ItemInventory _itemUpgradePre;
        [Header("ItemTrade")]
        public List<Item> _ListItemTrade;
        public List<Item> _ListItemReceived;
        public long _yenTrade;
        public long _yenReceived;
        public GameObject _contentInventory;
        public List<TitleShop> _listTitle;
        public TitleShop currentSelected;
        public List<GameObject> _listFrame;
        public TextMeshProUGUI _textYenToTrade;
        public TextMeshProUGUI _textYenToReceived;
        [Header("Button")]
        public Button _use;
        public Button _LockTrade;
        public Button _Trade;
        public Button _YenTrade;
        CultureInfo vi = new CultureInfo("vi-VN");
        public override void Init()
        {
            base.Init();
            GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            if (GameData.HasInstance)
            {
                _xu.text = "Lượng Khóa: " + GameData.Instance._DataMain._luongKhoa.ToString("N0", vi);
                _luong.text = "Lượng: " + GameData.Instance._DataMain._luong.ToString("N0", vi);
                _yen.text = "Yên: " + GameData.Instance._DataMain._yen.ToString("N0", vi);
            }
            OnTabClicked(_listTitle[0]);
            _use.onClick.AddListener(() =>
            {
                ShowUseItem();
            });
            foreach (var item in _listTitle)
            {
                item.button.onClick.AddListener(() =>
                {
                    OnTabClicked(item);
                }); 
            }

            _YenTrade.onClick.AddListener(() =>
            {
                UIInput uIInput = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                if (uIInput != null)
                {
                    uIInput.SetTypeInput(TypeInput.TradeItem,0, "Nhập Số Yên Giao Dịch");
                    uIInput.OpenMe();
                }
            });
        }
        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_xu, _yen, _luong);
        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }
        void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listTitle.Count; i++)
            {
                if (_listTitle[i] == clicked)
                {
                    _listTitle[i]._icon.color = ReadColor.FromHex(ReadColor.Green);
                    _listFrame[i].SetActive(true);
                   
                    _DesItem.text = "Chọn một vật phẩm để xem thông tin!";
                    if (i == 0)
                    {
                        _use.gameObject.SetActive(true);
                        _LockTrade.gameObject.SetActive(false);
                        _Trade.gameObject.SetActive(false);
                    }
                    if (i == 2)
                    {
                        _use.gameObject.SetActive(false);
                        _LockTrade.gameObject.SetActive(false);
                        _Trade.gameObject.SetActive(false);
                       
                    }

                    if (i == 1)
                    {
                        _use.gameObject.SetActive(true);
                        _LockTrade.gameObject.SetActive(true);
                        _Trade.gameObject.SetActive(true);                       
                    }
                   
                }
                else
                {
                    _listTitle[i]._icon.color = ReadColor.FromHex(ReadColor.White);
                    _listFrame[i].SetActive(false);
                }
                
            }
            currentSelected = clicked;
            if (_listFrame[0].activeInHierarchy || _listFrame[1].activeInHierarchy)
            {
                _infoOther.gameObject.SetActive(false);
                _xu.gameObject.SetActive(true);
                _yen.gameObject.SetActive(true);
                _luong.gameObject.SetActive(true);
            }
            else
            {
                _infoOther.gameObject.SetActive(true);
                _xu.gameObject.SetActive(false);
                _yen.gameObject.SetActive(false);
                _luong.gameObject.SetActive(false);
            }
        }

        public void SetYenTrade(long yen)
        {
            _yenTrade = yen;
            _textYenToTrade.text = yen.ToString("N0", vi);
        }
        public void AddItemToTrade(Item item)
        {
            UIManager.Instance.SelectUI(null);
            for (int i = 0; i < _ListItemSlotTrade.Count; i++)
            {
                if (_ListItemSlotTrade[i].ItemBase == null)
                {
                    var newitem = Instantiate(_itemUpgradePre, _ListItemSlotTrade[i].transform);
                    _ListItemSlotTrade[i].ItemBase = newitem;
                    newitem._item = item;
                    _ListItemSlotTrade[i].Item = item;
                    newitem.OnInit();
                    _ListItemTrade.Add(item);                  
                    newitem._rectTransform.localPosition = Vector3.zero;
                    newitem.gameObject.SetActive(true);
                    GameData.Instance._DataMain._listItemBag.Remove(item);
                    GameEvent.Instance.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);
                    return;
                }
                _DesItem.text = null;
            }
        }
        public void RemoveItemToTrade(Item item)
        {
            _DesItem.text = null;
            UIManager.Instance.SelectUI(null);
           
            for (int i = 0; i < _ListItemSlotTrade.Count; i++)
            {
                if (_ListItemSlotTrade[i].ItemBase != null)
                {
                    if (_ListItemSlotTrade[i].Item._indexUI == item._indexUI)
                    {
                        ItemBase itemBase = _ListItemSlotTrade[i].ItemBase;
                        _ListItemSlotTrade[i].ItemBase = null;
                        _ListItemTrade.Remove(item);                       
                        Destroy(itemBase.gameObject);
                        _ListItemSlotTrade[i].Item = new Item();
                        GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), item);
                        return;
                    }

                }
            }

        }
        public override void Open()
        {
            base.Open();
            UIManager.Instance.SettranformUIInventory(_contentInventory);
            OnTabClicked(_listTitle[0]);
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }
        public override void Close()
        {
            base.Close();
            UIManager.Instance.ReturnUiInventory();
            gameObject.SetActive(false);
            foreach (var item in _ListItemTrade)
            {
                GameEvent.Instance.Trigger<Item>(ListEvent.AddItemInventory.ToString(), item);
            }
        }
        public void SetItemReceived(List<Item> items)
        {
            for (int i=0;i< items.Count;i++)
            {
                var newitem = Instantiate(_itemUpgradePre, _ListItemSlotReceived[i].transform);
                _ListItemSlotTrade[i].ItemBase = newitem;
                newitem._item = items[i];
                _ListItemSlotTrade[i].Item = items[i];
                newitem.OnInit();
                _ListItemReceived.Add(items[i]);
                newitem._rectTransform.localPosition = Vector3.zero;
                newitem.gameObject.SetActive(true);
            }
        }
        public  void SetYenReceived(long yen)
        {
            _yenReceived = yen;
            _textYenToReceived.text = yen.ToString("N0", vi);
        }
        public override void CloseMe()
        {
            base.CloseMe();
        }
        public override void SetUITarget()
        {
            base.SetUITarget();
        }

       

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe(ListEvent.UseItem.ToString(), ShowUseItem);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }


        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy) return;
            _use.gameObject.SetActive(false);
            UIShowItem uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uIShowItem != null)
            {
                if (_currentItemSelect != null)
                {
                    if (_listFrame[0].activeInHierarchy)
                    {
                        var bn = uIShowItem.CreateButtonconfirm();
                        bn._des.text = "Giao Dịch";
                        bn.button.onClick.AddListener(() =>
                        {
                            AddItemToTrade(_currentItemSelect);
                            uIShowItem.CloseMe();

                        });
                    }
                    if (_listFrame[1].activeInHierarchy)
                    {
                        var bn1 = uIShowItem.CreateButtonconfirm();
                        bn1._des.text = "Bỏ Ra";
                        bn1.button.onClick.AddListener(() =>
                        {
                            RemoveItemToTrade(_currentItemSelect);
                            uIShowItem.CloseMe();

                        });
                    }

                    _use.gameObject.SetActive(false);
                    uIShowItem.OpenMe();
                }
                else
                {
                    _use.gameObject.SetActive(false);
                }

            }

        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
            _itemSlotCurrent = itemSlot;
            if (sb != null)
            {
                _DesItem.text = sb.ToString();                
                _use.gameObject.SetActive(true);
                _currentItemSelect = item;
            }
            else
            {
                _DesItem.text = "Chọn một vật phẩm để xem thông tin!";
                _use.gameObject.SetActive(false);
                _currentItemSelect = null;
            }
        }
    }
}

