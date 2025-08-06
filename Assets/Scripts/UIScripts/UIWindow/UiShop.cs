using DG.Tweening;
using System;
using System.Collections.Generic;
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
    public class UiShop : UIBase
    {
        #region Prefabs & UI References

        [Header("Prefab")]
        public ItemShop _ItemShopPre;       
        public TitleShop _shopTitlePre;
        public GameObject _contenShopPre;
        public ItemSlot _itemSlot;
        public ItemSlot _itemslotNomalShop;
        [Header("GameObject")]     
        public GameObject _contenTitleShop;
        public GameObject _viewShop;
        public ScrollRect _scrollRect;
        public GameObject _viewPort;
        [Header("tradeShop")]
        public GameObject _contentTrade;
        [Header("Text & Button")]
        public TextMeshProUGUI _luongkhoa;
        public TextMeshProUGUI _luong;
        public TextMeshProUGUI _yen;            
        public int _typeShop;
        public GameObject tradeShop;
        public GameObject nomalShop;
        #endregion

        #region Data

        public List<TitleShop> _listButtonShop = new();
        public List<GameObject> _listContent = new();
        public List<ItemSlot> _itemSlotList = new();
        public List<Shop> _listShop;
        private TitleShop currentSelected;
        private Item _currentItemSelect;
        private ItemSlot _itemSlotCurrent;
        private GameData gameData => GameData.Instance;

        #endregion

        #region Init

        public override void Init()
        {
            try
            {
                base.Init();
                //_listButtonShop.Add(_inventory);

                if (GameData.HasInstance)
                    UpdateCurrency();             
                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe<List<Shop>, int>(ListEvent.CreateShop.ToString(), CreateShop);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            }
            catch(Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
           
        }

        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_luongkhoa, _yen, _luong);
        }

        #endregion

        #region Tab Switching

        private void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listButtonShop.Count; i++)
            {
                bool isSelected = _listButtonShop[i] == clicked;
                _listButtonShop[i]._icon.color = ReadColor.FromHex(isSelected ? ReadColor.Green : ReadColor.White);
                _listContent[i].SetActive(isSelected);

                if (isSelected)
                {
                    _scrollRect.content = _listContent[i].GetComponent<RectTransform>();
                   
                }
            }

           // currentSelected = clicked;
        }

        #endregion

        #region Shop Creation & Destruction

        public void CreateShop(List<Shop> shops, int type)
        {
            _typeShop = type;
            switch (type)
            {
                case 0:
                    OpenNomalShop(shops);
                    break;
                case 1:
                    OpenTradeShop(shops);
                    break;
            }
        }
            
        
        private void OpenTradeShop(List<Shop> shops)
        {
            for (int i = 0; i < shops.Count; i++)
            {
                var shop = shops[i];
              
                List<ItemSlot> itemSlots = new();
                foreach (var item in shop.Items)
                {
                    CreateItemSlot(item, _contentTrade.transform, itemSlots);
                }
                //UIManager.Instance.SetNavigation(itemSlots);
            }


            OpenMe();
        }
        private void OpenNomalShop(List<Shop> shops)
        {
            for (int i = 0; i < shops.Count; i++)
            {
                var shop = shops[i];
                var title = Instantiate(_shopTitlePre, _contenTitleShop.transform);
                title._nameaShop.text = shop.Name;
                title.gameObject.SetActive(true);
                _listButtonShop.Add(title);

                var content = Instantiate(_contenShopPre, _viewPort.transform);
                _listContent.Add(content);

                List<ItemSlot> itemSlots = new();
                foreach (var item in shop.Items)
                {
                    CreateItemSlot(item, content.transform, itemSlots);
                }
                //UIManager.Instance.SetNavigation(itemSlots);
            }


            OpenMe();
            foreach (var btn in _listButtonShop)
                btn.button.onClick.AddListener(() => OnTabClicked(btn));
            OnTabClicked(_listButtonShop[0]);
        }
        private void CreateItemSlot(Item item, Transform parent, List<ItemSlot> slotList)
        {
            ItemSlot gameObject=null;
            switch (_typeShop)
            {
                case 0:
                    gameObject = _itemslotNomalShop;
                    break;
                case 1:
                    gameObject=_itemSlot;
                    break;
            }
            var slot = Instantiate(gameObject, parent);
            slot.ItemBase._item = item;           
            slot.Item = item;
            ItemSlotShop itemSlotShop=slot.GetComponent<ItemSlotShop>();
            itemSlotShop.Oninit();
            slot.gameObject.SetActive(true);
            slotList.Add(slot);
        }

        public void DeleteShop()
        {
            UIManager.Instance.SelectUI(null);

            foreach (var btn in _listButtonShop)
                Destroy(btn.gameObject);           
            foreach(var data in _listContent)
            {
                Destroy(data.gameObject);
            }
            _listButtonShop.Clear();
            _listContent.Clear();
        }

        #endregion

        #region Item Use & Description

        public void ShowUseItem()
        {
            
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
            _itemSlotCurrent = itemSlot;

        }

        #endregion

        #region Unity UI Overrides

        public override void Open()
        {
            base.Open();
            switch (_typeShop)
            {
                case 0:
                    nomalShop.SetActive(true);
                    tradeShop.SetActive(false);
                    break;
                case 1:
                    tradeShop.SetActive(true);
                    nomalShop.SetActive(false);
                    break;
            }
        }

        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void Close()
        {
            base.Close();
           // UIManager.Instance.ReturnUiInventory();
            DeleteShop();
            gameObject.SetActive(false);          
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe<List<Shop>,int>(ListEvent.CreateShop.ToString(), CreateShop);
           
        }

        #endregion
    }
}
