using DG.Tweening;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIOverlay
{
    public class UIShowItem : UIBase
    {
        #region UI References

        /// <summary>
        /// Dữ liệu vật phẩm hiện tại.
        /// </summary>
        public Item _item;

        /// <summary>
        /// Thông tin cơ bản của vật phẩm.
        /// </summary>
        public ItemBase _itemBase;

        [Header("info")]

        /// <summary>
        /// Hiệu ứng đặc biệt hiển thị khi chọn vật phẩm.
        /// </summary>
        public Image _eff;

        /// <summary>
        /// Hình ảnh đại diện của vật phẩm.
        /// </summary>
        public Image _ImageItem;

        /// <summary>
        /// Tên vật phẩm.
        /// </summary>
        public TextMeshProUGUI _nameItem;

        /// <summary>
        /// Mô tả chi tiết vật phẩm.
        /// </summary>
        public TextMeshProUGUI _descriptionItem;

        /// <summary>
        /// Nút xác nhận sử dụng hoặc chọn vật phẩm.
        /// </summary>
        public ButtonConfirm _confirmItem;

        /// <summary>
        /// Danh sách các nút xác nhận lựa chọn.
        /// </summary>
        public List<ButtonConfirm> _select;

        /// <summary>
        /// GameObject chứa các nút lựa chọn.
        /// </summary>
        public GameObject listButton;

        [Header("ShowItem")]

        /// <summary>
        /// Panel hiển thị thông tin chi tiết vật phẩm.
        /// </summary>
        public RectTransform _panelShow;

        /// <summary>
        /// Canvas chứa UI.
        /// </summary>
        public Canvas _canvas;

        [Header("ButtonItem")]

        /// <summary>
        /// GameObject cha chứa các ButtonItem.
        /// </summary>
        public GameObject _parent;

        /// <summary>
        /// Danh sách các nút vật phẩm được tạo ra.
        /// </summary>
        public List<ButtonItem> buttonItems;

        /// <summary>
        /// Prefab mẫu cho một nút vật phẩm.
        /// </summary>
        public ButtonItem _buttonItemPre;

        /// <summary>
        /// Icon mặc định hoặc icon tổng thể.
        /// </summary>
        public Image _icon;

        [Header("Puching")]

        /// <summary>
        /// Hiệu ứng khi đục lỗ hoặc tương tác đặc biệt.
        /// </summary>
        public GameObject puchingEff;

        /// <summary>
        /// Danh sách ảnh cho hiệu ứng đục lỗ.
        /// </summary>
        public List<Image> puchingImage;

        #endregion

        #region Settings

        /// <summary>
        /// Kích thước mặc định cho các phần tử UI.
        /// </summary>
        private Vector2 size;

        /// <summary>
        /// Độ trễ giữa các thao tác khi hiển thị từng nút (theo giây).
        /// </summary>
        private readonly float delayBetween = 0.05f;

        /// <summary>
        /// Thời gian thực hiện di chuyển (animation) UI.
        /// </summary>
        private readonly float moveDuration = 0.1f;

        /// <summary>
        /// Kiểu easing cho animation chuyển động.
        /// </summary>
        public Ease easeType;

        /// <summary>
        /// Bộ StringBuilder dùng để format hoặc hiển thị thông tin vật phẩm.
        /// </summary>
        public static StringBuilder _sb = new StringBuilder();

        #endregion

        #region Init / Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI, gọi khi UI được tạo hoặc mở lần đầu.
        /// Thiết lập kích thước mặc định cho các phần tử UI.
        /// </summary>
        public override void Init()
        {
            base.Init();
            size = new Vector2(150, 150); // Kích thước mặc định
        }

        /// <summary>
        /// Gọi khi GameObject được bật. Dùng để xử lý logic khi UI hiển thị.
        /// </summary>
        protected override void OnEnable() => base.OnEnable();

        /// <summary>
        /// Gọi khi GameObject bị tắt. Dùng để xử lý logic khi UI bị ẩn.
        /// </summary>
        protected override void OnDisable() => base.OnDisable();

        /// <summary>
        /// Gọi khi GameObject bị huỷ. Dùng để dọn dẹp tài nguyên hoặc huỷ đăng ký sự kiện.
        /// </summary>
        protected override void OnDestroy() => base.OnDestroy();

        #endregion


        #region UIBase Overrides

        public override void Open()
        {
            base.Open();
            ShowList();
        }

        public override void Close()
        {
            foreach (var data in buttonItems)
                Destroy(data.gameObject);

            buttonItems.Clear();
            HideItem();
            HideList();
            gameObject.SetActive(false);
            base.Close();
        }

        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void OnPointerClick(PointerEventData eventData) => base.OnPointerClick(eventData);

        #endregion

        #region UI Logic

        /// <summary>
        /// Tạo một nút vật phẩm mới từ prefab `_buttonItemPre`,
        /// gán vào `_parent`, thêm vào danh sách `buttonItems` và hiển thị.
        /// </summary>
        /// <returns>ButtonItem vừa được tạo.</returns>
        public ButtonItem CreateButtonItem()
        {
            var btn = Instantiate(_buttonItemPre, _parent.transform);
            buttonItems.Add(btn);
            btn.gameObject.SetActive(true);
            return btn;
        }

        /// <summary>
        /// Tạo một nút xác nhận (ButtonConfirm) mới từ prefab `_confirmItem`,
        /// gán vào `listButton`, thêm vào danh sách `_select` và hiển thị.
        /// </summary>
        /// <returns>ButtonConfirm vừa được tạo.</returns>
        public ButtonConfirm CreateButtonconfirm()
        {
            var btn = Instantiate(_confirmItem, listButton.transform);
            _select.Add(btn);
            btn.transform.SetParent(listButton.transform, false);
            btn.gameObject.SetActive(true);
            return btn;
        }

        /// <summary>
        /// Bọc một chuỗi văn bản trong thẻ màu để hiển thị trên UI.
        /// </summary>
        /// <param name="text">Văn bản cần hiển thị.</param>
        /// <param name="colorHex">Mã màu dạng hex (VD: "#FF0000").</param>
        /// <returns>Chuỗi đã được bọc thẻ màu.</returns>
        public static string ColorWrap(string text, string colorHex) => $"<color={colorHex}>{text}</color>";

        /// <summary>
        /// Gán dữ liệu vật phẩm cho UI hiện tại và mở giao diện.
        /// </summary>
        /// <param name="item">Vật phẩm.</param>
        /// <param name="itemBase">Thông tin cơ bản của vật phẩm.</param>
        public void SetDataItem(Item item, ItemBase itemBase)
        {
            _item = item;
            _itemBase = itemBase;
            OpenMe(); // Mở UI hoặc cập nhật giao diện
        }

        /// <summary>
        /// Tải hình ảnh icon của vật phẩm dựa trên ID từ thư mục Resources.
        /// Nếu không tìm thấy thì dùng icon mặc định có tên "7".
        /// </summary>
        /// <param name="item">Vật phẩm cần hiển thị icon.</param>
        public void LoadItem(Item item)
        {
            _icon.sprite = Resources.Load<Sprite>($"Item/{item._itemId}") ?? Resources.Load<Sprite>("Item/7");
        }

        #endregion


        #region Show / Hide List & Tooltip

        /// <summary>
        /// Hiển thị danh sách các ButtonConfirm (nút xác nhận), căn giữa theo số lượng.
        /// Thiết lập điều hướng trái-phải giữa các nút.
        /// Thực hiện tween (DOAnchorPos) để chuyển từ vị trí ngoài màn hình vào chỗ hiển thị.
        /// </summary>
        public void ShowList()
        {
            UIManager.Instance.SetSelectUICurrent(null);
            int count = _select.Count;
            float totalWidth = count * size.x + (count - 1) * 10;
            float startX = -totalWidth / 2 + size.x / 2;

            for (int i = 0; i < count; i++)
            {
                // Cài đặt điều hướng trái-phải giữa các nút
                var nav = _select[i].button.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnLeft = _select[(i - 1 + count) % count].button;
                nav.selectOnRight = _select[(i + 1) % count].button;
                _select[i].button.navigation = nav;

                // Vị trí xuất phát từ dưới màn hình
                _select[i].rectTransform.sizeDelta = size;
                float xPos = startX + i * (size.x + 10);
                Vector2 startPos = new Vector2(xPos, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y / 2));

                // Vị trí kết thúc (nơi hiển thị)
                Vector2 endPos = new Vector2(startPos.x, -420);
                Tween tween = _select[i].rectTransform.DOAnchorPos(endPos, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);

                // Sau khi tween xong, chọn nút đầu tiên
                if (i == count - 1)
                    tween.OnComplete(() => UIManager.Instance.SetSelectUICurrent(_select[0].gameObject));
            }
        }

        /// <summary>
        /// Ẩn toàn bộ danh sách nút xác nhận bằng tween rút xuống ngoài màn hình.
        /// Sau khi ẩn hết thì xoá toàn bộ và tắt UI hiện tại.
        /// </summary>
        public void HideList()
        {
            for (int i = 0; i < _select.Count; i++)
            {
                var btn = _select[i];
                btn.rectTransform.sizeDelta = size;
                Vector2 startPos = btn.rectTransform.anchoredPosition;
                Vector2 endPos = new Vector2(startPos.x, -UIManager.Instance.GetResCanvaScale().y / 2 - size.y);

                Tween tween = btn.rectTransform.DOAnchorPos(endPos, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);

                // Xoá các button sau khi tween cuối cùng kết thúc
                if (i == _select.Count - 1)
                    tween.OnComplete(() =>
                    {
                        _select.Clear();
                        foreach (Transform item in listButton.transform)
                            Destroy(item.gameObject);
                        gameObject.SetActive(false);
                        UIManager.Instance._UiWindowCurrent?.SetUITarget();
                    });
            }
        }

        /// <summary>
        /// Hiển thị thông tin tooltip vật phẩm dựa trên nội dung chuỗi được truyền vào.
        /// Gán tên và mô tả, tính toán lại layout, điều chỉnh vị trí để tránh tràn màn hình.
        /// Đồng thời chọn item đầu tiên nếu có.
        /// </summary>
        /// <param name="sb">Chuỗi nội dung mô tả, dòng đầu là tên, phần còn lại là mô tả.</param>
        public void ShowItem(StringBuilder sb)
        {
            if (sb == null) return;

            string fullText = sb.ToString();
            int index = fullText.IndexOf('\n');
            _nameItem.text = index >= 0 ? fullText[..index] : fullText;
            _descriptionItem.text = index >= 0 ? fullText[(index + 1)..] : "";

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelShow);
            float w = _panelShow.rect.width;
            float h = _panelShow.rect.height;
            float sw = Screen.width;
            float sh = Screen.height;

            // Lấy vị trí của slot item để hiển thị tooltip gần đó
            Vector2 pos = UIManager.Instance.ItemSlottarget.rectTransform.position + new Vector3(10, -10);
            pos.x = Mathf.Clamp(pos.x, 10, sw - w - 10);
            pos.y = Mathf.Clamp(pos.y, h + 10, sh - 10);

            if (buttonItems.Count > 0)
            {
                UIManager.Instance.SetSelectUICurrent(buttonItems[0].gameObject);
                SetNavigation(buttonItems);
            }

            OpenMe();
            _panelShow.transform.position = pos;
            _panelShow.gameObject.SetActive(true);
        }

        /// <summary>
        /// Thiết lập điều hướng (Navigation) 4 chiều cho danh sách nút item:
        /// trái – phải – lên – xuống theo hàng ngang 5 cột.
        /// </summary>
        /// <param name="itemSlots">Danh sách nút vật phẩm.</param>
        public void SetNavigation(List<ButtonItem> itemSlots)
        {
            for (int k = 0; k < itemSlots.Count; k++)
            {
                var navigation = itemSlots[k].button.navigation;
                navigation.mode = Navigation.Mode.Explicit;

                navigation.selectOnLeft = itemSlots[(k - 1 + itemSlots.Count) % itemSlots.Count].button;
                navigation.selectOnRight = itemSlots[(k + 1) % itemSlots.Count].button;

                int upIndex = k - 5;
                navigation.selectOnUp = upIndex >= 0 ? itemSlots[upIndex].button : null;

                int downIndex = k + 5;
                navigation.selectOnDown = downIndex < itemSlots.Count ? itemSlots[downIndex].button : null;

                itemSlots[k].button.navigation = navigation;
            }
        }

        /// <summary>
        /// Ẩn tooltip vật phẩm và tắt hiệu ứng đục lỗ.
        /// </summary>
        public void HideItem()
        {
            _panelShow.gameObject.SetActive(false);
            puchingEff.SetActive(false);

            foreach (var data in puchingImage)
            {
                data.gameObject.SetActive(false);
            }
        }

        #endregion


        #region Helpers & Info Formatting

        /// <summary>
        /// Trả về tên hệ nguyên tố có màu sắc dựa trên ID hệ.
        /// </summary>
        /// <param name="element">ID hệ (1: Hỏa, 2: Thủy, 3: Phong).</param>
        /// <returns>Chuỗi tên hệ đã được bọc màu.</returns>
        string GetGender(int element) => element switch
        {
            1 => $"<color={ReadColor.Blue}>Nam</color>",
            0 => $"<color={ReadColor.Orange}>Nữ</color>",                    
        };

        /// <summary>
        /// Tìm cấp độ (Level) của vật phẩm dựa trên option có ID là 81.
        /// </summary>
        /// <param name="item">Vật phẩm cần kiểm tra.</param>
        /// <returns>Giá trị cấp độ nếu tìm thấy, ngược lại trả về 0.</returns>
        public int FindLevelItem(Item item)
        {
            if (item._itemOption == null) return 0;
            foreach (var op in item._itemOption)
            {
                if (op._optionTemplate.id == 81)
                    return op._param;
            }
            return 0;
        }

        /// <summary>
        /// Tạo chuỗi mô tả thông tin chi tiết vật phẩm cho người chơi.
        /// Gồm tên, mô tả, yêu cầu cấp độ, thuộc tính và hiệu ứng đục lỗ.
        /// </summary>
        /// <param name="item">Vật phẩm cần hiển thị.</param>
        /// <returns>Đối tượng StringBuilder chứa nội dung mô tả.</returns>
        public StringBuilder GetPlayerInfoStringBuilder(Item item)
        {
            _sb.Clear();
            if (item == null || item._itemId < 0) return null;

            var sb = _sb;
            int level = item.FindLevelItem();
            sb.AppendLine($"  {ColorWrap(item._template._name + (level > 0 ? $" +{level}" : ""), ReadColor.Red)}");
            if (item._template._gender != 3)
            {
                sb.AppendLine($"Trang bị: {ColorWrap(GetGender(item._template._gender), ReadColor.Pink)}");
            }           
            sb.AppendLine($"Mô Tả: {ColorWrap(item._template._description, ReadColor.Black)}");

            string levelColor = GameData.Instance._DataMain._level < item._template._level
                                ? ReadColor.Black : ReadColor.Black;

            sb.AppendLine(ColorWrap($"Yêu Cầu Trình Độ Cấp: {item._template._level}", levelColor));

            if (item._itemOption != null && item._itemOption.Length > 0)
            {
                sb.AppendLine("Thuộc Tính:");
                foreach (var option in item._itemOption)
                {
                    if (option?._optionTemplate == null || option._optionTemplate.id is 8  or 29 or 22) continue;
                  
                    if (option._optionTemplate.id == 9)
                    {
                        puchingEff.SetActive(true);
                        for (int i = 0; i < option._param; i++)
                        {
                            puchingImage[i].gameObject.SetActive(true);
                        }
                        continue;
                    }

                    string name = $"- {option._optionTemplate.name.Replace("#", option._param.ToString())}";
                    string color = option._active == 1 ? ReadColor.PastelGreen : ReadColor.PastelGreen;

                    sb.AppendLine($" {ColorWrap(name, color)}");
                }
            }

            return sb;
        }

        /// <summary>
        /// Tạo chuỗi mô tả chi tiết kỹ năng: tên, mô tả, mana, cooldown, sát thương, cấp tối đa,...
        /// </summary>
        /// <param name="skill">Kỹ năng cần hiển thị.</param>
        /// <returns>Đối tượng StringBuilder chứa thông tin kỹ năng.</returns>
        public StringBuilder GetSkillInfo(Skill skill)
        {
            _sb.Clear();
            if (skill == null || skill._SkillId == -1) return null;

            var sb = _sb;
            sb.AppendLine($"  {ColorWrap(skill._Name, ReadColor.Gold)}");
            sb.AppendLine($"  {ColorWrap(skill._Description, ReadColor.Gold)}");
            if (!skill._isActive)
            {
                sb.AppendLine($"{ColorWrap(" Chưa Kích Hoạt", ReadColor.Red)}");
            }
            sb.AppendLine($" Cấp Hiện Tại: {ColorWrap(skill._Point.ToString(), ReadColor.Gold)}");
            sb.AppendLine(" Tiêu Hao:" +
              (skill._manaUse > 0 ? $" {ColorWrap(skill._manaUse.ToString(), ReadColor.Gold)}" : "") +
              (skill._perManaUse > 0 ?
              (skill._manaUse > 0 ? " + " : " ") + $"{ColorWrap(skill._perManaUse.ToString(), ReadColor.Gold)}% MP" : "") +
              (skill._perHpUse > 0 ?
              (skill._manaUse > 0 || skill._perManaUse > 0 ? " + " : " ") + $"{ColorWrap(skill._perHpUse.ToString(), ReadColor.Red)}% HP" : "")
            );


            sb.AppendLine($" Thời Gian Hồi Chiêu: {ColorWrap((skill._coolDown / 1000f).ToString("0.0"), ReadColor.Gold)} giây");
            sb.AppendLine($" Tấn Công + {ColorWrap(skill._Damage.ToString(), ReadColor.Gold)} %");
            sb.AppendLine($" Phạm Vi Ảnh Hưởng: {ColorWrap(skill._dy.ToString(), ReadColor.Gold)}");
            sb.AppendLine($" Cấp Tối Đa: {ColorWrap(skill._maxPoint.ToString(), ReadColor.Gold)}");
            return sb;
        }
        #endregion

    }
}
