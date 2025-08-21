using Data;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace UIScripts.UIOverlay
{
    /// <summary>
    /// Đại diện cho các loại hành động cần xác nhận trong giao diện người dùng.
    /// </summary>
    public enum TypeConfirm
    {
        /// <summary>
        /// Xác nhận bán vật phẩm.
        /// </summary>
        SellItem,

        /// <summary>
        /// Xác nhận xóa vật phẩm.
        /// </summary>
        DeleteItem,

        /// <summary>
        /// Xác nhận mua vật phẩm.
        /// </summary>
        BuyItem,

        /// <summary>
        /// Xác nhận đăng xuất khỏi trò chơi.
        /// </summary>
        LogOut,

        /// <summary>
        /// Không có hành động xác nhận (trạng thái mặc định).
        /// </summary>
        Nothing,

        /// <summary>
        /// Xác nhận xóa điểm thuộc tính (stat point).
        /// </summary>
        CleanPoint,

        /// <summary>
        /// Xác nhận xóa điểm kỹ năng (skill point).
        /// </summary>
        CleanPointSkill,

        InviteTradeItem
    }

    public class UIConfirm : UIBase
    {
        /// <summary>
        /// Panel chính hiển thị hộp thoại xác nhận.
        /// </summary>
        public GameObject _Panel;

        /// <summary>
        /// Nút xác nhận trong hộp thoại xác nhận chính.
        /// </summary>
        public Button _Confirm;

        /// <summary>
        /// Nút đóng trong hộp thoại xác nhận chính.
        /// </summary>
        public Button _Close;

        /// <summary>
        /// Text hiển thị nội dung mô tả hành động cần xác nhận.
        /// </summary>
        public TextMeshProUGUI _des;

        [Header("Confirm2")]

        /// <summary>
        /// Panel phụ (hộp thoại xác nhận thứ hai), dùng trong các trường hợp cần xác nhận đặc biệt.
        /// </summary>
        public GameObject _Panel1;

        /// <summary>
        /// Nút xác nhận trong hộp thoại thứ hai.
        /// </summary>
        public Button _Confirm1;

        /// <summary>
        /// Nút đóng trong hộp thoại thứ hai.
        /// </summary>
        public Button _Close1;

        /// <summary>
        /// Text mô tả trong hộp thoại xác nhận thứ hai.
        /// </summary>
        public TextMeshProUGUI _des1;
        [Header("Confirm3")]

        /// <summary>
        /// Panel phụ (hộp thoại xác nhận thứ hai), dùng trong các trường hợp cần xác nhận đặc biệt.
        /// </summary>
        public GameObject _Panel3;

        /// <summary>
        /// Nút xác nhận trong hộp thoại thứ hai.
        /// </summary>
        public Button _Confirm3;

        /// <summary>
        /// Nút đóng trong hộp thoại thứ hai.
        /// </summary>
        public Button _Close3;

        /// <summary>
        /// Text mô tả trong hộp thoại xác nhận thứ hai.
        /// </summary>
        public TextMeshProUGUI _des3;
        public override void Init()
        {
            base.Init();
            _Close.onClick.AddListener(CloseMe);
        }
        /// <summary>
        /// Hiển thị hộp thoại xác nhận với nội dung và hành động tương ứng.
        /// </summary>
        /// <param name="des">Nội dung mô tả hành động cần xác nhận.</param>
        /// <param name="typeConfirm">Loại hành động cần xác nhận, thuộc enum <see cref="TypeConfirm"/>.</param>
        /// <param name="indexUI">Chỉ số UI tương ứng với vật phẩm hoặc hành động (thường là index của item).</param>
        /// <param name="Quantity">Số lượng vật phẩm (chỉ áp dụng cho mua vật phẩm). Mặc định là 1.</param>
        /// <remarks>
        /// - Hiển thị nội dung <paramref name="des"/> lên UI và bật <c>_Panel</c>.
        /// - Gán sự kiện click cho nút <c>_Confirm</c> dựa trên <paramref name="typeConfirm"/>:
        /// <list type="bullet">
        /// <item><description><c>SellItem</c>: Gửi yêu cầu bán vật phẩm.</description></item>
        /// <item><description><c>DeleteItem</c>: Gửi yêu cầu xóa vật phẩm.</description></item>
        /// <item><description><c>BuyItem</c>: Gửi yêu cầu mua vật phẩm với số lượng.</description></item>
        /// <item><description><c>LogOut</c>: Chuyển cảnh về màn hình chính.</description></item>
        /// <item><description><c>CleanPoint</c>: Gửi yêu cầu reset điểm thuộc tính.</description></item>
        /// <item><description><c>CleanPointSkill</c>: Gửi yêu cầu reset điểm kỹ năng.</description></item>
        /// <item><description><c>Nothing</c>: Đóng popup mà không thực hiện hành động.</description></item>
        /// </list>
        /// Sau khi xử lý, popup được đóng thông qua <c>CloseMe()</c>.
        /// </remarks>
        public void SetConfirm(string des,TypeConfirm typeConfirm, int indexUI, int Quantity=1)
        {
            _des.text = des;
            _Panel.SetActive(true);
            switch (typeConfirm)
            {
                case TypeConfirm.SellItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().SellItem(1, 1, (short)indexUI);
                        CloseMe();
                    });
                   
                    break;
                case TypeConfirm.DeleteItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().ThrowItem((short)indexUI,1);
                        CloseMe();
                    });
                  
                    break ;
                case TypeConfirm.BuyItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().BuyItem(1, (short)indexUI, Quantity);
                        CloseMe();
                    });
                  
                    break;
                            
                case TypeConfirm.Nothing:
                    _Confirm.onClick.AddListener(() =>
                    {
                       
                        CloseMe();
                    });

                    break;
                
               
            }
        }
        /// <summary>
        /// Hiển thị hộp thoại xác nhận phụ (Confirm2) với nội dung và hành động tùy thuộc vào loại xác nhận.
        /// </summary>
        /// <param name="name">Tên hoặc nội dung mô tả hành động cần xác nhận (sẽ hiển thị trong UI).</param>
        /// <param name="type">
        /// Loại xác nhận cần thực hiện:
        /// <list type="bullet">
        /// <item><description><c>0</c>: Xác nhận tham gia tổ đội (party).</description></item>
        /// <item><description><c>1</c>: Xác nhận lời mời từ người chơi khác (mời vào party).</description></item>
        /// </list>
        /// </param>
        /// <param name="idplayer">ID của người chơi liên quan đến xác nhận (người mời hoặc được mời).</param>
        /// <param name="code">Mã tùy chọn thêm, dùng cho lời mời nhóm (mặc định là -1 nếu không sử dụng).</param>
        /// <remarks>
        /// - Hiển thị panel <c>_Panel1</c> và hiển thị nội dung xác nhận trong <c>_des1</c>.
        /// - Tùy theo <paramref name="type"/>, gán sự kiện xác nhận và hủy tương ứng:
        ///   - <c>type = 0</c>: gửi xác nhận tổ đội qua <see cref="GameServer.ConfirmParty"/>.
        ///   - <c>type = 1</c>: gửi xác nhận lời mời nhóm qua <see cref="GameServer.ConfirmInviteParrty"/>.
        /// - Sau 10 giây nếu không có tương tác, popup sẽ tự đóng bằng <c>Invoke("CloseMe", 10)</c>.
        /// </remarks>
        public void SetConfirm2(string name,int type,int idplayer,int code=-1)
        {
            _Panel1.SetActive(true);
            _des1.text = name;
            switch (type)
            {
                case 0:
                    _Confirm1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmParty(idplayer, 0);
                        CloseMe();
                    });
                    _Close1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmParty(idplayer, 1);
                        CloseMe();
                    });
                    break;
                case 1:
                    _Confirm1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmInviteParrty(idplayer, code);
                        CloseMe();
                    });
                    _Close1.onClick.AddListener(() =>
                    {
                        
                        CloseMe();
                    });
                    
                    break;
                case 2:
                    break;

            }
            OpenMe();
            Invoke("CloseMe", 10);
        }

        public void SetConfirm3(int idplayer)
        {
           
            CharData charData=GameData.Instance.FindPlayerInMap(idplayer);
            if (charData != null)
            {
                _des3.text =$"Người Chơi{charData._namePlayer} muốn giao dịch với bạn!";
                _Panel3.SetActive(true);
                _Confirm3.onClick.AddListener(() =>
                {
                    GameServer.gI().TradeItem(1,idplayer);
                    CloseMe();
                });
                _Close3.onClick.AddListener(() =>
                {

                    CloseMe();
                });
                OpenMe();
            }
          

        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
            UIManager.Instance.SetSelectUICurrent(_Confirm.gameObject);
        }

        public override void OpenMe()
        {
            base.OpenMe();

        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot=null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _Close.onClick.RemoveAllListeners();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _Confirm.onClick.RemoveAllListeners();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
            _Panel.SetActive(false);
            _Panel1.SetActive(false);
            _Panel3.SetActive(false);
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }

    }
}

