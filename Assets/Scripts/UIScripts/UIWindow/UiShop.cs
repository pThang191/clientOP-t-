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
using UnityEngine.UIElements;

namespace UIScripts.UIWindow
{
    public class UiShop : UIBase
    {
        #region Prefabs & UI References

        [Header("Prefab")]

        /// <summary>
        /// Prefab dùng để hiển thị một món hàng trong cửa hàng.
        /// </summary>
        public ItemShop _ItemShopPre;

        /// <summary>
        /// Prefab tiêu đề phân loại trong cửa hàng (ví dụ: "Trang Bị", "Tiêu Hao").
        /// </summary>
        public TitleShop _shopTitlePre;

        /// <summary>
        /// Prefab chứa nội dung các item shop (dùng để clone ra từng khối hiển thị).
        /// </summary>
        public GameObject _contenShopPre;

        /// <summary>
        /// Slot item dùng để hiển thị vật phẩm người chơi đã sở hữu hoặc tương tác.
        /// </summary>
        public ItemSlot _itemSlot;

        /// <summary>
        /// Slot item dành cho cửa hàng thường.
        /// </summary>
        public ItemSlot _itemslotNomalShop;

        [Header("GameObject")]

        /// <summary>
        /// GameObject chứa danh sách tiêu đề của cửa hàng (dùng trong scroll).
        /// </summary>
        public GameObject _contenTitleShop;
        public GameObject _titleNomalShop;
        /// <summary>
        /// View tổng thể của UI cửa hàng (có thể dùng để bật/tắt).
        /// </summary>
        public GameObject _viewShop;

        /// <summary>
        /// Thành phần ScrollRect để cuộn nội dung cửa hàng.
        /// </summary>
        public ScrollRect _scrollRect;

        /// <summary>
        /// Viewport dùng trong ScrollRect để làm khung hiển thị nội dung.
        /// </summary>
        public GameObject _viewPort;

        [Header("tradeShop")]

        /// <summary>
        /// Nội dung hiển thị danh sách item trong cửa hàng giao dịch.
        /// </summary>
        public GameObject _contentTrade;

        [Header("Text & Button")]

        /// <summary>
        /// Text hiển thị số lượng Lượng Khóa của người chơi.
        /// </summary>
        public TextMeshProUGUI _luongkhoa;

        /// <summary>
        /// Text hiển thị số lượng Lượng (không khóa) của người chơi.
        /// </summary>
        public TextMeshProUGUI _luong;

        /// <summary>
        /// Text hiển thị số lượng Yên của người chơi.
        /// </summary>
        public TextMeshProUGUI _yen;

        /// <summary>
        /// Loại cửa hàng đang được mở (0: thường, 1: giao dịch, ...).
        /// </summary>
        public int _typeShop;

        /// <summary>
        /// GameObject chứa nội dung cửa hàng giao dịch.
        /// </summary>
        public GameObject tradeShop;

        /// <summary>
        /// GameObject chứa nội dung cửa hàng thường.
        /// </summary>
        public GameObject nomalShop;

        #endregion


        #region Data

        /// <summary>
        /// Danh sách các nút tiêu đề shop (TitleShop) được hiển thị trong UI.
        /// Dùng để chuyển đổi giữa các loại cửa hàng như Trang Bị, Tiêu Hao, Vật Phẩm Sự Kiện...
        /// </summary>
        public List<TitleShop> _listButtonShop = new();

        /// <summary>
        /// Danh sách các GameObject chứa nội dung cửa hàng tương ứng với từng TitleShop.
        /// Mỗi phần tử tương ứng với một tab trong cửa hàng.
        /// </summary>
        public List<GameObject> _listContent = new();

        /// <summary>
        /// Danh sách tất cả các ô vật phẩm (ItemSlot) đang được hiển thị.
        /// Dùng để quản lý trạng thái, cập nhật dữ liệu hoặc làm sạch.
        /// </summary>
        public List<ItemSlot> _itemSlotList = new();

        /// <summary>
        /// Danh sách dữ liệu shop lấy từ hệ thống hoặc cấu hình.
        /// Mỗi phần tử là thông tin shop gồm loại, vật phẩm, giá bán...
        /// </summary>
        public List<Shop> _listShop;

        /// <summary>
        /// Nút tiêu đề hiện đang được chọn. Dùng để xác định tab cửa hàng đang mở.
        /// </summary>
        private TitleShop currentSelected;

        /// <summary>
        /// Vật phẩm hiện tại đang được chọn từ danh sách cửa hàng.
        /// Dùng để hiển thị tooltip, xác nhận mua bán, v.v.
        /// </summary>
        private Item _currentItemSelect;

        /// <summary>
        /// ItemSlot hiện tại đang được chọn hoặc tương tác (bôi sáng, tooltip...).
        /// </summary>
        private ItemSlot _itemSlotCurrent;

        /// <summary>
        /// Truy cập nhanh dữ liệu chính của game thông qua singleton GameData.Instance.
        /// </summary>
        private GameData gameData => GameData.Instance;
        public RectTransform backGround;
        #endregion


        #region Init

        /// <summary>
        /// Hàm khởi tạo chính cho UI cửa hàng.
        /// Thực hiện:
        /// - Gọi hàm khởi tạo từ lớp cha.
        /// - Cập nhật thông tin tiền tệ người chơi.
        /// - Đăng ký các sự kiện từ hệ thống game để cập nhật UI tương ứng.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();

                // Nếu GameData đã khởi tạo, cập nhật ngay tiền tệ
                if (GameData.HasInstance)
                    UpdateCurrency();

                // Đăng ký sự kiện khi thay đổi tiền tệ (Yên, Lượng, Lượng Khóa)
                GameEvent.Instance.Subscribe(ListEvent.Currency.ToString(), UpdateCurrency);

                // Đăng ký sự kiện tạo cửa hàng mới (gồm danh sách item + loại shop)
                GameEvent.Instance.Subscribe<List<Shop>, int>(ListEvent.CreateShop.ToString(), CreateShop);

                // Đăng ký sự kiện sử dụng vật phẩm (có thể ảnh hưởng đến UI cửa hàng)
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi chi tiết nếu xảy ra ngoại lệ trong quá trình khởi tạo
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        /// <summary>
        /// Cập nhật hiển thị tiền tệ của người chơi (Lượng Khóa, Yên, Lượng) trên UI.
        /// </summary>
        private void UpdateCurrency()
        {
            UIManager.Instance.UpdateCurrency(_luongkhoa, _yen, _luong);
        }

        #endregion


        #region Tab Switching

        /// <summary>
        /// Xử lý khi người dùng nhấn vào một tab tiêu đề cửa hàng (`TitleShop`).
        /// Cập nhật giao diện:
        /// - Đổi màu icon của tab đang chọn.
        /// - Hiển thị nội dung tương ứng với tab.
        /// - Cập nhật `ScrollRect.content` để đảm bảo cuộn đúng vùng nội dung.
        /// </summary>
        /// <param name="clicked">Tab `TitleShop` được người chơi click.</param>
        private void OnTabClicked(TitleShop clicked)
        {
            for (int i = 0; i < _listButtonShop.Count; i++)
            {
                // Xác định tab hiện được chọn
                bool isSelected = _listButtonShop[i] == clicked;

                // Cập nhật màu icon của tab (xanh nếu được chọn, trắng nếu không)
                _listButtonShop[i]._icon.color = ReadColor.FromHex(isSelected ? ReadColor.Green : ReadColor.White);

                // Bật/tắt nội dung tương ứng với từng tab
                _listContent[i].SetActive(isSelected);

                // Nếu tab đang được chọn, cập nhật ScrollRect để cuộn đúng phần nội dung
                if (isSelected)
                {
                    _scrollRect.content = _listContent[i].GetComponent<RectTransform>();
                }
            }

            // Lưu lại tab hiện tại nếu cần sử dụng sau (hiện đang comment)
            // currentSelected = clicked;
        }

        #endregion


        #region Shop Creation & Destruction

        /// <summary>
        /// Hàm khởi tạo cửa hàng dựa trên danh sách shop được truyền vào.
        /// Gọi đến cửa hàng thường (type = 0) hoặc cửa hàng giao dịch (type = 1).
        /// </summary>
        /// <param name="shops">Danh sách shop cần hiển thị.</param>
        /// <param name="type">Loại shop: 0 - thường, 1 - giao dịch.</param>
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

        /// <summary>
        /// Mở cửa hàng giao dịch (trade shop).
        /// Mỗi Shop trong danh sách sẽ hiển thị toàn bộ item lên `contentTrade`.
        /// </summary>
        /// <param name="shops">Danh sách shop giao dịch.</param>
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
                // Có thể kích hoạt navigation nếu cần
                // UIManager.Instance.SetNavigation(itemSlots);
            }

            OpenMe(); // Hiển thị UI
        }

        /// <summary>
        /// Mở cửa hàng thường (normal shop).
        /// Mỗi Shop sẽ có một tab `TitleShop` riêng.
        /// Nội dung được hiển thị trong Viewport tương ứng.
        /// </summary>
        /// <param name="shops">Danh sách shop thường.</param>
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

               
            }
            bool value = _listButtonShop.Count == 1 ? false : true;
            _titleNomalShop.SetActive(value);
            OpenMe();

           
            foreach (var btn in _listButtonShop)
                btn.button.onClick.AddListener(() => OnTabClicked(btn));           
            OnTabClicked(_listButtonShop[0]);
        }

        /// <summary>
        /// Tạo một ItemSlot hiển thị vật phẩm trong shop.
        /// Loại prefab được chọn dựa trên loại shop (thường / giao dịch).
        /// </summary>
        /// <param name="item">Vật phẩm cần hiển thị.</param>
        /// <param name="parent">Parent transform để gán slot vào UI.</param>
        /// <param name="slotList">Danh sách lưu lại các slot đã tạo.</param>
        private void CreateItemSlot(Item item, Transform parent, List<ItemSlot> slotList)
        {
            ItemSlot prefab = null;

            switch (_typeShop)
            {
                case 0:
                    prefab = _itemslotNomalShop;
                    break;
                case 1:
                    prefab = _itemSlot;
                    break;
            }

            var slot = Instantiate(prefab, parent);
            slot.ItemBase._item = item;
            slot.Item = item;

            // Nếu slot có component đặc biệt để xử lý shop
            ItemSlotShop itemSlotShop = slot.GetComponent<ItemSlotShop>();
            itemSlotShop.Oninit();

            slot.gameObject.SetActive(true);
            slotList.Add(slot);
        }

        /// <summary>
        /// Xoá toàn bộ nội dung UI cửa hàng hiện tại.
        /// Dọn sạch danh sách các button tab và nội dung.
        /// </summary>
        public void DeleteShop()
        {
            UIManager.Instance.SelectUI(null);

            foreach (var btn in _listButtonShop)
                Destroy(btn.gameObject);

            foreach (var data in _listContent)
                Destroy(data.gameObject);

            _listButtonShop.Clear();
            _listContent.Clear();
        }

        #endregion


        #region Item Use & Description

        /// <summary>
        /// Gọi khi người chơi sử dụng vật phẩm từ cửa hàng.
        /// (Hiện tại chưa có xử lý nội dung – nên để trống hoặc bổ sung sau.)
        /// Thường dùng để cập nhật lại UI nếu vật phẩm đã thay đổi sau khi dùng.
        /// </summary>
        public void ShowUseItem()
        {
            // TODO: Cập nhật lại UI sau khi sử dụng item (nếu cần)
        }

        /// <summary>
        /// Gọi khi cần hiển thị thông tin chi tiết về vật phẩm (tooltip).
        /// Ghi đè từ base class để gán thêm dữ liệu nội bộ như `itemSlot`.
        /// </summary>
        /// <param name="sb">Nội dung thông tin đã dựng sẵn (tên, mô tả, thuộc tính...).</param>
        /// <param name="item">Vật phẩm cần hiển thị.</param>
        /// <param name="skill">Kỹ năng liên quan (nếu có).</param>
        /// <param name="itemSlot">Slot item tương ứng đang được trỏ đến.</param>
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);

            // Lưu lại item slot đang trỏ vào, phục vụ cho các thao tác tương tác khác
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
            backGround.localScale = Vector3.one * 0.1f;
            backGround.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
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
