using Data;
using DG.Tweening;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIWindow
{
    public class UITradeIitem : UIBase
    {
        [Header("Item")]
        public ItemSlot itemSlotPre;
        public List<ItemSlot> _listItemSlot;
        public List<ItemSlot> _listItemSlotSend;     
        public List<ItemSlot> _listItemSlotOther;     
        public CharData _charDataOther;
        public RectTransform _contenInventory;
        public RectTransform _contenTradeMe;
        public RectTransform _contenTradeOther;
        [Header("Me")]
        public Image _iconme;
        public TextMeshProUGUI _textme;
        public Button _inputGold;
        public TextMeshProUGUI _textGold;
        public long _goldMetrade;
        public long _goldOthertrade;
        public Button _lock;
        public Button _Edit;
        [Header("other")]
        public Image _other;
        public TextMeshProUGUI _otherText;
        public Button _buttonMe;
        public Button _buttonOther;
        
        public GameObject _panelme;
        public GameObject _panelother;
        public bool _isLock;
        public RectTransform backGround;
        public override void Init()
        {
            base.Init();

            _lock.onClick.AddListener(() =>
            {
                GameServer.gI().TradeItem(5, 0);
                TextMeshProUGUI textMeshProUGUI1 = _lock.GetComponentInChildren<TextMeshProUGUI>();
                textMeshProUGUI1.text = "Đã Khóa";
                _isLock =true;
                _lock.interactable=false;
                _Edit.onClick.RemoveAllListeners();
                TextMeshProUGUI textMeshProUGUI=_Edit.GetComponentInChildren<TextMeshProUGUI>();
                textMeshProUGUI.text = "Hoàn Tất";
                _Edit.onClick.AddListener(() => { GameServer.gI().TradeItem(6, 0); CloseMe(); });
               
            });

            TextMeshProUGUI textMeshProUGUI = _Edit.GetComponentInChildren<TextMeshProUGUI>();
            textMeshProUGUI.text = "Hủy";
            TextMeshProUGUI textMeshProUGUI1 = _lock.GetComponentInChildren<TextMeshProUGUI>();
            textMeshProUGUI1.text = "Khóa";
            _Edit.onClick.AddListener(() => {
                GameServer.gI().TradeItem(3, 0);
            });
            _buttonMe.onClick.AddListener(() =>
            {
                int i = 0;
                Active(i);
            });
            _buttonOther.onClick.AddListener(() =>
            {
                int i = 1;
                Active(i);
            });
            Active(0);
            _inputGold.onClick.AddListener(() =>
            {
                UIInput uIInput = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                uIInput.SetTypeInput(TypeInput.TradeItem, 0, "Nhập số lượng giao dịch");
                uIInput.OpenMe();

            });

        }
        public void Active(int i)
        {
            switch (i)
            {
                case 0:
                    _panelme.SetActive(true);
                    _panelother.SetActive(false);
                    _textGold.text=_goldMetrade.ToString();
                    _lock.gameObject.SetActive(true);
                    _Edit.gameObject.SetActive(true);
                    break;
                case 1:
                    _panelme.SetActive(false);
                    _panelother.SetActive(true);
                    _textGold.text = _goldOthertrade.ToString();
                    _lock.gameObject.SetActive(false);
                    _Edit.gameObject.SetActive(false);
                    break;
            }
        }
        public void SetInfoOther(CharData charData)
        {
            Debug.Log("namemmm+" + charData._namePlayer);
            _charDataOther = charData;
            _otherText.text=charData._namePlayer;
            _textme.text=GameData.Instance._DataMain._namePlayer;
            GetItemTrade();
            OpenMe();
        }

        public void GetItemTrade()
        {
            foreach(var data in GameData.Instance._DataMain._listItemBag)
            {
                if(data._template._type is 1 or 2 or 3)
                {
                    var slot = Instantiate(itemSlotPre, _contenInventory.transform);
                    ItemSlotTradeItem itemSlotTradeItem=slot.GetComponent<ItemSlotTradeItem>();
                    if (itemSlotTradeItem != null)
                    {
                        itemSlotTradeItem.type = 1;
                    }
                    var upgrade = slot.ItemBase.GetComponent<ItemInventory>();
                    upgrade._rectTransform.localPosition = Vector3.zero;
                    slot.Item = data;
                    upgrade._quantity.text = $"{data._quantity}";
                    upgrade._quantity.gameObject.SetActive(true);
                    slot.gameObject.SetActive(true);
                    upgrade.gameObject.SetActive(true);
                    _listItemSlot.Add(slot);
                    
                }
            }
        }
        public void RemoveItemTrade(Item item )
        {
            foreach(var data in _listItemSlot)
            {
                if(data.Item._indexUI == item._indexUI)
                {
                    data.Item._quantity += item._quantity;
                    var upgrade1 = data.ItemBase.GetComponent<ItemInventory>();
                    upgrade1._quantity.text = $"{data.Item._quantity}";
                    data.ItemBase.gameObject.SetActive(true);
                    _listItemSlotSend.Remove(data);
                }
            }
        }
        public void AddItemToTrade(int indexUI, int quantity)
        {
            foreach (var data in _listItemSlot)
            {
                if (data.Item._indexUI == indexUI)
                {
                    var slot = Instantiate(itemSlotPre, _contenTradeMe.transform);
                    _listItemSlotSend.Add(slot);
                    ItemSlotTradeItem itemSlotTradeItem = slot.GetComponent<ItemSlotTradeItem>();
                    if (itemSlotTradeItem != null)
                    {
                        itemSlotTradeItem.type = 0;
                    }
                    var upgrade = slot.ItemBase.GetComponent<ItemInventory>();
                    upgrade._rectTransform.localPosition = Vector3.zero;
                    
                    slot.Item._itemId=data.Item._itemId;
                    slot.Item._quantity = quantity;
                    slot.Item._template._description = data.Item._template._description;
                    slot.Item._template._type = data.Item._template._type;
                    slot.Item._template._typeBody = data.Item._template._typeBody;
                    slot.Item._indexUI= data.Item._indexUI;
                    slot.Item._itemOption = new ItemOption[data.Item._itemOption.Length];
                    for (int i = 0; i < data.Item._itemOption.Length; i++)
                    {
                        ItemOption itemOption = new ItemOption(data.Item._itemOption[i]._optionTemplate.id,
                            data.Item._itemOption[i]._optionTemplate.name,
                            data.Item._itemOption[i]._param,
                            data.Item._itemOption[i]._optionColor,
                            data.Item._itemOption[i]._type);
                        slot.Item._itemOption[i] = itemOption;                       
                    }
                    upgrade._quantity.text = $"{quantity}";
                    upgrade._quantity.gameObject.SetActive(true);
                    slot.gameObject.SetActive(true);
                    upgrade.gameObject.SetActive(true);
                   

                    data.Item._quantity-=quantity;
                    if (data.Item._quantity <= 0)
                    {
                        data.ItemBase.gameObject.SetActive(false);
                    }
                    else
                    {
                        var upgrade1 = data.ItemBase.GetComponent<ItemInventory>();                      
                        upgrade1._quantity.text = $"{data.Item._quantity}";                      
                    }
                }
            }
        }
        public void ShowAllItemOther(List<Item> items, long gold=-1)
        {
            _goldOthertrade=gold;
            foreach (var item in items)
            {
                var slot = Instantiate(itemSlotPre, _contenTradeOther.transform);
                ItemSlotTradeItem itemSlotTradeItem = slot.GetComponent<ItemSlotTradeItem>();
                if (itemSlotTradeItem != null)
                {
                    itemSlotTradeItem.type = -1;
                }
                var upgrade = slot.ItemBase.GetComponent<ItemInventory>();
                upgrade._rectTransform.localPosition = Vector3.zero;
                slot.Item = item;
                upgrade._quantity.text = $"{item._quantity}";
                upgrade._quantity.gameObject.SetActive(true);
                slot.gameObject.SetActive(true);
                upgrade.gameObject.SetActive(true);
                _listItemSlotOther.Add(slot);
            }
           
        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }      
        public void SetYenTrade(long yen)
        {
            GameServer.gI().TradeItem(2, 0,-1,(int)yen);
            _goldMetrade=yen;
            if (_panelme.activeInHierarchy)
            {
                _textGold.text = yen.ToString();
            }
            
        }
        
        public override void Open()
        {
            base.Open();
            _isLock=false;
            backGround.localScale = Vector3.one * 0.1f;
            backGround.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);

        }

        public override void OpenMe()
        {
            base.OpenMe();
        }
        public override void Close()
        {
            UIManager.Instance.SelectUI(null);
            base.Close();
            //UIManager.Instance.ReturnUiInventory();
            gameObject.SetActive(false);
            _Edit.onClick.RemoveAllListeners();
            TextMeshProUGUI textMeshProUGUI = _Edit.GetComponentInChildren<TextMeshProUGUI>();
            textMeshProUGUI.text = "Hủy";
            TextMeshProUGUI textMeshProUGUI1 = _lock.GetComponentInChildren<TextMeshProUGUI>();
            textMeshProUGUI1.text = "Khóa";
            _Edit.onClick.AddListener(() => {
                GameServer.gI().TradeItem(3, 0);
            });
            _lock.interactable = true;
            foreach(var data in _listItemSlot)
            {
                Destroy(data.gameObject);
            }
            foreach (var data in _listItemSlotOther)
            {
                Destroy(data.gameObject);
            }
            foreach (var data in _listItemSlotSend)
            {
                Destroy(data.gameObject);
            }
            _listItemSlot.Clear();
            _listItemSlotOther.Clear();
            _listItemSlotSend.Clear();
           _textGold.text=string.Empty;
            _goldMetrade = 0;
            _goldOthertrade = 0;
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
           
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }


        
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
           
        }
    }
}

