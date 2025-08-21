using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts
{
    /// <summary>
    /// Các loại đầu vào (input) hoặc ngữ cảnh nhập liệu trong giao diện người dùng.
    /// </summary>
    public enum TypeInput
    {
        /// <summary>
        /// Không có loại đầu vào nào được chọn (mặc định).
        /// </summary>
        None,

        /// <summary>
        /// Đầu vào cho khu vực chat trong vùng (Chat Zone).
        /// </summary>
        ChatZone,

        /// <summary>
        /// Đầu vào cho chat toàn thế giới (World Chat).
        /// </summary>
        ChatWorld,

        /// <summary>
        /// Đầu vào cho chat với bạn bè (Friend Chat).
        /// </summary>
        ChatFriend,

        /// <summary>
        /// Đầu vào để tăng điểm thuộc tính (Plus).
        /// </summary>
        Plus,

        /// <summary>
        /// Đầu vào để tăng điểm kỹ năng (Plus Skill).
        /// </summary>
        PlusSkill,

        /// <summary>
        /// Đầu vào giao dịch vật phẩm (Trade Item).
        /// </summary>
        TradeItem,

        /// <summary>
        /// Đầu vào trong cửa hàng (Shop).
        /// </summary>
        Shop,
        /// <summary>
        /// Đầu vào giao dịch vật phẩm (Trade Item).
        /// </summary>
        TradeItem1,
    }

    public class UIInput : UIBase
    {
        /// <summary>
        /// Loại đầu vào (input) hiện tại đang được sử dụng, theo enum <see cref="TypeInput"/>.
        /// </summary>
        public TypeInput typeInput;

        /// <summary>
        /// Thành phần nhập liệu chính (<see cref="TMP_InputField"/>) cho phép người dùng nhập văn bản.
        /// </summary>
        public TMP_InputField field;

        /// <summary>
        /// Thành phần <see cref="TextMeshProUGUI"/> dùng để hiển thị hoặc cập nhật nội dung văn bản tĩnh hoặc động.
        /// </summary>
        public TextMeshProUGUI textMeshProUGUI;

        /// <summary>
        /// Nút hủy (Cancel) cho hộp thoại hoặc giao diện nhập liệu.
        /// </summary>
        public Button _Cancel;

        /// <summary>
        /// Nút xác nhận (OK) cho hộp thoại hoặc giao diện nhập liệu.
        /// </summary>
        public Button _Ok;

        /// <summary>
        /// Loại nâng cấp hoặc điểm cộng (ví dụ: nâng cấp thuộc tính hoặc kỹ năng).
        /// </summary>
        public int typePlus;

        /// <summary>
        /// Vật phẩm liên quan đến thao tác nhập liệu (có thể dùng để mua, bán, trao đổi).
        /// </summary>
        public Item Item;

        public override void Init()
        {
            base.Init();
            typePlus = 0;
            _Ok.onClick.AddListener(Confirm); 
            _Cancel.onClick.AddListener(CloseMe);
            field.onEndEdit.AddListener(InputEnter);
            field.onValueChanged.AddListener(OnTextChanged);
            OnTextChanged(null);
        }
        /// <summary>
        /// Xử lý sự kiện khi nội dung văn bản trong ô nhập liệu thay đổi.
        /// </summary>
        /// <param name="text">Nội dung văn bản hiện tại của ô nhập liệu.</param>
        /// <remarks>
        /// - Nút xác nhận <c>_Ok</c> sẽ được bật/tắt dựa trên việc ô nhập liệu có trống hay không.
        /// - Màu sắc alpha của nút <c>_Ok</c> cũng được điều chỉnh tương ứng (1 khi có thể nhấn, 0.7 khi không thể nhấn).
        /// </remarks>
        private void OnTextChanged(string text)
        {
            _Ok.interactable = !string.IsNullOrWhiteSpace(text);
            Image image = _Ok.GetComponent<Image>();
            if (image != null)
            {
                Color c = image.color;
                c.a = _Ok.interactable ? 1f : 0.7f;
                image.color = c;
            }
        }


        public void InputEnter(string t)
        {          
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                Confirm();
                CloseMe();
            }
        }
        /// <summary>
        /// Thiết lập loại đầu vào và các tham số liên quan cho giao diện nhập liệu.
        /// </summary>
        /// <param name="typeInput">Loại đầu vào theo enum <see cref="TypeInput"/>.</param>
        /// <param name="typlus">Loại nâng cấp hoặc điểm cộng (mặc định 0).</param>
        /// <param name="namewindowChat">Tiêu đề hoặc tên cửa sổ chat hiển thị (mặc định "Chat Khu Vực").</param>
        /// <param name="item">Vật phẩm liên quan đến thao tác nhập liệu (mặc định null).</param>
        /// <remarks>
        /// - Gán giá trị cho các biến thành viên tương ứng.
        /// - Cập nhật text tiêu đề cửa sổ chat hoặc input.
        /// </remarks>
        public void SetTypeInput(TypeInput typeInput, int typlus = 0, string namewindowChat = "Chat Khu Vực", Item item = null)
        {
            this.Item = item;
            this.typeInput = typeInput;
            this.typePlus = typlus;
            textMeshProUGUI.text = namewindowChat;
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }
        /// <summary>
        /// Xử lý xác nhận hành động dựa trên loại đầu vào hiện tại (<see cref="typeInput"/>).
        /// </summary>
        /// <remarks>
        /// - Với mỗi loại <see cref="TypeInput"/>, hàm sẽ:
        ///   - Lấy giá trị text từ ô nhập liệu <c>field</c>.
        ///   - Chuyển đổi dữ liệu sang kiểu số phù hợp (int hoặc long).
        ///   - Gửi dữ liệu lên server hoặc cập nhật UI tương ứng.
        /// - Nếu dữ liệu nhập không hợp lệ (không parse được số), sẽ hiển thị thông báo lỗi qua <c>UINoti</c>.
        /// - Cuối cùng, gọi <c>CloseMe()</c> để đóng cửa sổ nhập liệu.
        /// </remarks>
        public void Confirm()
        {
            switch (typeInput)
            {
                case TypeInput.ChatZone:
                    GameServer.gI().ChatZone(field.text);
                    break;
                case TypeInput.ChatWorld:
                    GameServer.gI().WorldChat(field.text);
                    break;
                case TypeInput.ChatFriend:
                    break;
                case TypeInput.Plus:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().SendUp(typePlus, value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                   
                    break;
                case TypeInput.PlusSkill:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().SendUpSkill((short)typePlus, (short)value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }                  
                    break;
                case TypeInput.TradeItem:
                    {
                        long value;
                        if (long.TryParse(field.text, out value))
                        {
                            Debug.Log("Giao dich:" + value);
                            UIManager.Instance.Get<UITradeIitem>(WindowType.UI_TradeItem).SetYenTrade(value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                    break;
                case TypeInput.TradeItem1:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            UIManager.Instance.Get<UITradeIitem>(WindowType.UI_Upgrade).SetYenTrade(value);
                            GameServer.gI().TradeItem(2,0,(short)Item._indexUI, value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                    break;
                case TypeInput.Shop:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().BuyItem(0, (short)Item._itemId, value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                    break;
            }
            CloseMe();
        }
        public override void Open()
        {
            if (typeInput == TypeInput.None) { CloseMe(); return; }
           
            base.Open();
            UIManager.Instance.SetSelectUICurrent(null);
            field.Select();
            field.ActivateInputField();
        }
        public override void Close()
        {
            base.Close();
            typeInput = TypeInput.None;
            field.text = null;
            gameObject.SetActive(false);
            
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _Ok.onClick.RemoveListener(Confirm);
            _Cancel.onClick.RemoveListener(CloseMe);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }

       
    }
}

