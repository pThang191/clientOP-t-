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

        [Header("GameObject")]
        public TitleShop _inventory;
        public GameObject _contenTitleShop;
        public GameObject _viewShop;
        public ScrollRect _scrollRect;
        public GameObject _viewPort;

        [Header("Text & Button")]
        public TextMeshProUGUI _luongkhoa;
        public TextMeshProUGUI _luong;
        public TextMeshProUGUI _yen;
        public TextMeshProUGUI _Des;
        public Button _useItem;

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

                _useItem.onClick.AddListener(ShowUseItem);

                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe<List<Shop>>(ListEvent.CreateShop.ToString(), CreateShop);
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

        public void CreateShop(List<Shop> shops)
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

                UIManager.Instance.SetNavigation(itemSlots);
            }

            foreach (var btn in _listButtonShop)
                btn.button.onClick.AddListener(() => OnTabClicked(btn));

             OnTabClicked(_listButtonShop[0]);
            OpenMe();
        }

        private void CreateItemSlot(Item item, Transform parent, List<ItemSlot> slotList)
        {
            var slot = Instantiate(_itemSlot, parent);
            //var shopItem = Instantiate(_ItemShopPre, slot.transform);

           // shopItem._rectTransform.localPosition = Vector3.zero;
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
                btn.button.onClick.RemoveAllListeners();

            for (int i = _listButtonShop.Count - 1; i > 0; i--)
            {
                Destroy(_listButtonShop[i].gameObject);
                _listButtonShop.RemoveAt(i);
            }

            for (int i = _listContent.Count - 1; i > 0; i--)
            {
                Destroy(_listContent[i].gameObject);
                _listContent.RemoveAt(i);
            }
        }

        #endregion

        #region Item Use & Description

        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy || _currentItemSelect == null) return;

            _useItem.gameObject.SetActive(false);

            var popup = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (popup == null) return;

            bool isInventoryTab = _listContent[0].activeInHierarchy;

            var btn = popup.CreateButtonconfirm();
            btn._des.text = isInventoryTab ? "Bán" : "Mua";
            btn.button.onClick.AddListener(() =>
            {
                if (isInventoryTab)
                    GameServer.gI().SellItem(0, 1, (short)_currentItemSelect._indexUI);
                else
                    GameServer.gI().BuyItem(0, (short)_currentItemSelect._itemId, 1);

                popup.CloseMe();
            });

            popup.OpenMe();
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
            _itemSlotCurrent = itemSlot;

            if (sb != null)
            {
                _Des.text = sb.ToString();

                var label = _useItem.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                    label.text = _listContent[0].activeInHierarchy ? "Bán" : "Mua";

                _useItem.gameObject.SetActive(true);
                _currentItemSelect = item;
            }
            else
            {
                _Des.text = "Chọn một vật phẩm để xem thông tin!";
                _useItem.gameObject.SetActive(false);
                _currentItemSelect = null;
            }
        }

        #endregion

        #region Unity UI Overrides

        public override void Open()
        {
            base.Open();
            //UIManager.Instance.SettranformUIInventory(_viewShop);
            //OnTabClicked(_listButtonShop[0]);
        }

        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void Close()
        {
            base.Close();
            UIManager.Instance.ReturnUiInventory();
            DeleteShop();
            gameObject.SetActive(false);
            foreach (var item in _listContent)
            {
                Destroy(item.gameObject);
            }
            foreach(var Item in _listButtonShop)
            {
                Destroy(Item.gameObject);
            }
            _listButtonShop.Clear();
            _listContent.Clear();
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe<List<Shop>>(ListEvent.CreateShop.ToString(), CreateShop);
            _useItem.onClick.RemoveAllListeners();
        }

        #endregion
    }
}
