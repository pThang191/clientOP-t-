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
    public class UIChest : UIBase
    {
        #region UI References

        public ItemSlot _pre;
        public ItemBase _item;
        public List<ItemSlot> _itemSlotList;
        public List<ItemBase> _itemBase;
        public ItemSlot _itemSlotCurrent;

        [Header("Other")]
        public TextMeshProUGUI _luongkhoa;
        public TextMeshProUGUI _luong;
        public TextMeshProUGUI _yen;
        public TextMeshProUGUI _Des;
        public Button _useItem;
        public GameObject _viewShop;
        public ScrollRect _scrollRect;

        public List<GameObject> _listContent;
        public List<TitleShop> _listButtonShop;
        public GameObject _contenChest;

        #endregion

        #region Runtime Data

        public Item _currentItemSelect;
        private TitleShop currentSelected;
        public GameData gameData => GameData.Instance;

        #endregion

        #region Unity Lifecycle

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
                    CreateItemChest();
                }

                _useItem.onClick.AddListener(ShowUseItem);

                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
                GameEvent.Instance.Subscribe<Item>(ListEvent.AddItemToChest.ToString(), AddItem);
            }
            catch(Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
          

            
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.Currency.ToString(), UpdateCurrency);
            GameEvent.Instance.Unsubscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            GameEvent.Instance.Unsubscribe<Item>(ListEvent.AddItemToChest.ToString(), AddItem);
        }

        #endregion

        #region UIBase Overrides

        public override void Open()
        {
            base.Open();
            _listContent.Add(UIManager.Instance.GetInventory());
            _listContent.Add(_contenChest);
            UIManager.Instance.SettranformUIInventory(_viewShop);
            UIManager.Instance.GetInventory().transform.SetAsFirstSibling();

            foreach (TitleShop btn in _listButtonShop)
            {
                btn.button.onClick.AddListener(() => OnTabClicked(btn));
            }

            OnTabClicked(_listButtonShop[0]);
        }

        public override void Close()
        {
            base.Close();
            UIManager.Instance.ReturnUiInventory();
            gameObject.SetActive(false);
            _listContent.Clear();
        }

        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);

            _itemSlotCurrent = itemSlot;
            _currentItemSelect = item;

            if (sb != null)
            {
                _Des.text = sb.ToString();
                _useItem.gameObject.SetActive(true);
            }
            else
            {
                _Des.text = "Chọn một vật phẩm để xem thông tin!";
                _useItem.gameObject.SetActive(_listContent.Count == 0 || !_listContent[0].activeInHierarchy);
                _currentItemSelect = null;
            }
        }

        #endregion

        #region UI Setup & Logic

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
                    _Des.text = "Chọn một vật phẩm để xem thông tin!";
                    _useItem.gameObject.SetActive(false);
                    currentSelected = clicked;
                }
            }
        }

        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_luongkhoa, _yen, _luong);
        }

        public void CreateItemChest()
        {
            if (gameData._DataMain._boxLenght != -1)
            {
                for (int i = 0; i < gameData._DataMain._boxLenght; i++)
                {
                    var slot = Instantiate(_pre, _contenChest.transform);
                    slot.gameObject.SetActive(true);
                    _itemSlotList.Add(slot);
                }

                UIManager.Instance.SetNavigation(_itemSlotList);
            }

            foreach (var item in gameData._DataMain._listItemBox)
            {
                int index = item._indexUI;
                var itemBase = Instantiate(_item, _itemSlotList[index].transform);
                itemBase._rectTransform.localPosition = Vector3.zero;
                itemBase.gameObject.SetActive(true);
                itemBase._item = item;
                itemBase.OnInit();

                _itemSlotList[index].Item = item;
                _itemSlotList[index].ItemBase = itemBase;
            }
        }

        public void AddItem(Item item)
        {
            int index = item._indexUI;

            if (_itemSlotList[index].ItemBase != null)
            {
                Destroy(_itemSlotList[index].ItemBase.gameObject);
                _itemSlotList[index].Item = new Item();
            }

            if (item._quantity > 0)
            {
                var newItem = Instantiate(_item, _itemSlotList[index].transform);
                newItem.transform.SetAsFirstSibling();
                newItem._rectTransform.localPosition = Vector3.zero;
                newItem.gameObject.SetActive(true);
                newItem._item = item;
                newItem.OnInit();

                _itemSlotList[index].Item = item;
                _itemSlotList[index].ItemBase = newItem;

                gameData._DataMain._listItemBag.Add(item);
            }
            else
            {
                _useItem.gameObject.SetActive(false);
                _currentItemSelect = null;
                _Des.text = null;
                UIManager.Instance.SelectUI(null);
                Debug.Log("Chest");
            }
        }

        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy || _currentItemSelect == null) return;

            var uiShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uiShowItem == null) return;

            bool isInventoryTab = _listContent[0].activeInHierarchy;

            var btn = uiShowItem.CreateButtonconfirm();
            btn._des.text = isInventoryTab ? "Cất Vào Rương" : "Lấy Ra";
            btn.button.onClick.AddListener(() =>
            {
                uiShowItem.CloseMe();
                _useItem.gameObject.SetActive(true);
            });

            _useItem.gameObject.SetActive(false);
            uiShowItem.OpenMe();
        }

        #endregion
    }
}


