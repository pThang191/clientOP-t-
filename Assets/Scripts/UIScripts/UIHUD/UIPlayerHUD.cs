using DG.Tweening;
using System;
using TMPro;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UIScripts.UIOverlay;
using System.Globalization;
using UIScripts.UIWindow;
using UIScripts.Items;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;
using Data;
using Cysharp.Threading.Tasks;
using CharacterScript.Enemy;
using CharacterScript.Player;
using CharacterScript.NPC;
namespace UIScripts.UIHUD
{
    public class UIPlayerHUD:UIBase
    {
        #region MainPlayer

        /// <summary>
        /// Text hiển thị số lượng HP (máu) hiện tại của nhân vật chính.
        /// </summary>
        [Header("PlayerMain")]
        [SerializeField] private TextMeshProUGUI _HP;

        /// <summary>
        /// Text hiển thị số lượng MP (năng lượng phép thuật) hiện tại của nhân vật chính.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _MP;

        /// <summary>
        /// Text hiển thị điểm kinh nghiệm (EXP) hiện tại của nhân vật chính.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _EXP;

        /// <summary>
        /// Text hiển thị cấp độ (level) hiện tại của nhân vật chính.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _lever;

        /// <summary>
        /// Text hiển thị tên của nhân vật chính.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _namePlayer;

        /// <summary>
        /// Thanh trượt chính hiển thị lượng HP hiện tại.
        /// </summary>
        [SerializeField] private Slider _sliderHP;

        /// <summary>
        /// Thanh trượt phụ hoặc hiệu ứng (ví dụ: hiệu ứng giảm chậm) cho HP.
        /// </summary>
        [SerializeField] private Slider _sliderHP2;
        [SerializeField] private Slider _slideShiled;

        /// <summary>
        /// Thanh trượt hiển thị lượng MP hiện tại.
        /// </summary>
        [SerializeField] private Slider _sliderMP;

        /// <summary>
        /// Thanh trượt hiển thị EXP hiện tại.
        /// </summary>
        [SerializeField] private Slider _sliderEXP;

        /// <summary>
        /// Ảnh đại diện (avatar) của nhân vật chính.
        /// </summary>
        [SerializeField] private Image _image_player;

        #endregion

        #region Tween

        /// <summary>
        /// Tween dùng để tạo hiệu ứng chuyển động mượt mà cho thanh HP chính của nhân vật.
        /// </summary>
        [Header("Tween")]
        private Tween _TweenHP;

        /// <summary>
        /// Tween dùng để tạo hiệu ứng mượt cho thanh HP phụ (ví dụ: hiệu ứng mất máu chậm hoặc hiển thị đệm).
        /// </summary>
        private Tween _TweenHP2;

        /// <summary>
        /// Tween dùng để tạo hiệu ứng chuyển động mượt cho thanh MP.
        /// </summary>
        private Tween _TweenMP;

        /// <summary>
        /// Tween dùng để tạo hiệu ứng tăng EXP mượt mà.
        /// </summary>
        private Tween _TweenEXP;

        /// <summary>
        /// Tween dùng cho thanh HP của người chơi khác (nếu có giao diện so sánh hoặc theo dõi).
        /// </summary>
        private Tween _TweenHpOther;

        /// <summary>
        /// Nút mở giao diện hành trang / kho đồ của người chơi.
        /// </summary>
        public Button _OpenInventory;

        /// <summary>
        /// Nút mở giao diện xem thông tin người chơi khác.
        /// </summary>
        public Button _OpenInfoOther;

        #endregion

        #region Other

        /// <summary>
        /// Text hiển thị tên của người chơi khác (hoặc mục tiêu đang tương tác).
        /// </summary>
        [Header("other")]
        [SerializeField] private TextMeshProUGUI _nameOther;

        /// <summary>
        /// Text hiển thị HP hiện tại của người chơi khác.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _HPOther;

        /// <summary>
        /// Text hiển thị cấp độ (level) của người chơi khác.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _levelOther;

        /// <summary>
        /// Thanh trượt hiển thị HP của người chơi khác.
        /// </summary>
        [SerializeField] private Slider _sliderOtherHP;

        /// <summary>
        /// Thanh trượt hiển thị MP của người chơi khác.
        /// </summary>
        [SerializeField] private Slider _sliderOtherMP;

        /// <summary>
        /// Ảnh đại diện của người chơi khác.
        /// </summary>
        [SerializeField] private Image _imageOtherPlayer;

        /// <summary>
        /// Nút để mở giao diện trò chuyện với người chơi khác.
        /// </summary>
        [SerializeField] private Button _openChat;

        #endregion

        #region Skill

        /// <summary>
        /// Đối tượng cha chứa toàn bộ các ô kỹ năng trong thanh kỹ năng (UI).
        /// </summary>
        [Header("SkillBar")]
        public GameObject _contentSkill;

        /// <summary>
        /// Prefab mẫu của một ô kỹ năng, dùng để khởi tạo hoặc sinh thêm các ô kỹ năng trong thanh.
        /// </summary>
        public SkillSlot _skillSlotpre;

        /// <summary>
        /// Danh sách tất cả các ô kỹ năng đang hiển thị.
        /// </summary>
        public List<SkillSlot> _skillSlots;

        /// <summary>
        /// Canvas group điều khiển khả năng hiển thị (alpha, interactivity) của thanh kỹ năng.
        /// </summary>
        public CanvasGroup _canvasGroupSkill;

        #endregion

        #region ItemUse

        /// <summary>
        /// Canvas group điều khiển khả năng hiển thị và tương tác của khung sử dụng vật phẩm.
        /// </summary>
        [Header("ItemUse")]
        public CanvasGroup _canvasGroupOther;

        /// <summary>
        /// Nút bấm để sử dụng vật phẩm hồi HP.
        /// </summary>
        public Button _ButtonHP;

        /// <summary>
        /// Nút bấm để sử dụng vật phẩm hồi MP.
        /// </summary>
        public Button _ButtonMP;

        /// <summary>
        /// Text hiển thị số lượng vật phẩm hồi HP hiện có.
        /// </summary>
        public TextMeshProUGUI _QuantityHP;

        /// <summary>
        /// Text hiển thị số lượng vật phẩm hồi MP hiện có.
        /// </summary>
        public TextMeshProUGUI _QuantityMP;

        #endregion

        #region TextWorld

        /// <summary>
        /// RectTransform của panel chứa text thế giới (TextWorld).
        /// </summary>
        [Header("TextWorld")]
        public RectTransform panelRect;

        /// <summary>
        /// Danh sách các chuỗi text sẽ được hiển thị lần lượt trong TextWorld.
        /// </summary>
        public List<string> listTextWorld;

        /// <summary>
        /// Thành phần UI để hiển thị nội dung text trong thế giới.
        /// </summary>
        public TextMeshProUGUI _textWorld;

        /// <summary>
        /// RectTransform của chính TextWorld để thao tác di chuyển (tween, animation).
        /// </summary>
        public RectTransform textRect;

        /// <summary>
        /// Thời gian tồn tại hoặc thời gian di chuyển của mỗi text hiển thị (tính bằng giây).
        /// </summary>
        public float moveTime = 3f;

        /// <summary>
        /// Cờ xác định hiện tại text thế giới có đang được hiển thị hay không.
        /// </summary>
        public bool _isShowTextWorld;

        #endregion

        #region ItemTime

        /// <summary>
        /// Định dạng văn hóa Việt Nam (vi-VN), sử dụng để hiển thị thời gian theo chuẩn giờ Việt.
        /// </summary>
        [Header("ItemTime")]
        private CultureInfo cultureVN = new CultureInfo("vi-VN");

        /// <summary>
        /// Prefab mẫu dùng để khởi tạo một item thời gian trong danh sách.
        /// </summary>
        public ItemTime _itmeTimePre;

        /// <summary>
        /// Danh sách các item đang có hiệu lực theo thời gian.
        /// </summary>
        public List<ItemTime> _listItemTime;

        /// <summary>
        /// Đối tượng cha chứa toàn bộ các item thời gian trong UI.
        /// </summary>
        public GameObject _ItemTimeParent;

        #endregion

        #region MenuButton

        /// <summary>
        /// Nút mở giao diện thông tin cá nhân của người chơi.
        /// </summary>
        [Header("MenuButton")]
        public Button _inforMe;

        /// <summary>
        /// Nút mở giao diện trò chuyện theo khu vực (Chat Area).
        /// </summary>
        public Button _ChatArea;

        /// <summary>
        /// Nút mũi tên dùng để thu gọn hoặc mở rộng nhóm menu.
        /// </summary>
        public Button arrowToggle;

        /// <summary>
        /// Nút mở giao diện hành trang / kho đồ.
        /// </summary>
        public Button _buttonInventory;

        /// <summary>
        /// Nút mở giao diện thiết lập (Option/Setting).
        /// </summary>
        public Button _buttonOption;

        /// <summary>
        /// Nút mở giao diện tin nhắn cá nhân.
        /// </summary>
        public Button _buttonMessage;

        /// <summary>
        /// Nút mở giao diện bang hội (Clan/Guild).
        /// </summary>
        public Button _buttonClan;

        /// <summary>
        /// Nút mở giao diện bảng xếp hạng (Ranking).
        /// </summary>
        public Button _buttonRanking;

        /// <summary>
        /// Nút mở giao diện quà tặng (Gift).
        /// </summary>
        public Button _buttonGift;

        /// <summary>
        /// Nút mở giao diện nạp thẻ / top-up.
        /// </summary>
        public Button _buttonTopUp;

        /// <summary>
        /// Nút chuyển khu vực / map.
        /// </summary>
        public Button _buttonArea;

        /// <summary>
        /// Khoảng cách di chuyển giữa các nút trong hiệu ứng mở/đóng.
        /// </summary>
        public float moveDistance = 60f;

        /// <summary>
        /// Thời gian di chuyển của tween khi mở/đóng menu.
        /// </summary>
        public float duration = 0.3f;

        /// <summary>
        /// Tween hiện tại đang chạy cho hiệu ứng menu.
        /// </summary>
        private Tween currentTween;

        /// <summary>
        /// Nhóm các nút menu được điều khiển bởi nút toggle.
        /// </summary>
        [SerializeField] private RectTransform togglerGroup;

        /// <summary>
        /// Vị trí của nhóm menu khi được hiển thị (dùng cho tween).
        /// </summary>
        [SerializeField] private RectTransform shownPosition;

        /// <summary>
        /// Thời gian chạy tween khi hiển thị nhóm nút.
        /// </summary>
        [SerializeField] private float tweenDuration = 0.3f;

        #endregion

        [SerializeField] private bool isShown = false;
        #region InitData

        /// <summary>
        /// Khởi tạo dữ liệu và giao diện người dùng liên quan đến cửa sổ hiện tại.
        /// </summary>
        /// <remarks>
        /// Thực hiện các công việc sau:
        /// <list type="bullet">
        /// <item><description>Gọi hàm <c>base.Init()</c> từ lớp cha.</description></item>
        /// <item><description>Đăng ký các sự kiện từ <see cref="GameEvent.Instance"/> để phản ứng với thay đổi dữ liệu người chơi.</description></item>
        /// <item><description>Hiển thị tên người chơi từ dữ liệu chính nếu <see cref="GameData"/> đã khởi tạo.</description></item>
        /// <item><description>Gọi <c>SetMenuBar()</c>, <c>HideTogger()</c>, và <c>InitValue()</c> để thiết lập giao diện ban đầu.</description></item>
        /// </list>
        /// Nếu có lỗi xảy ra trong quá trình khởi tạo, sẽ được bắt và ghi log chi tiết thông qua <see cref="MainLog.LogError"/>.
        /// </remarks>
        public override void Init()
        {
            try
            {
                base.Init();

                GameEvent.Instance.Subscribe(ListEvent.UpdatePlayer.ToString(), UpDatePlayer);
                GameEvent.Instance.Subscribe(ListEvent.UPdateOther.ToString(), UpdateOther);
                GameEvent.Instance.Subscribe<int, int>(ListEvent.SetItemTIme.ToString(), Set);
                GameEvent.Instance.Subscribe<int, CharData>(ListEvent.OpenOther.ToString(), OpenMenuOther);
                GameEvent.Instance.Subscribe<ItemTime>(ListEvent.RemoveItemTime.ToString(), RemoveItemTime);

                if (!GameData.HasInstance) return;

                _namePlayer.text = GameData.Instance._DataMain._namePlayer;

                SetMenuBar();
                // _buttonPK.GetComponentInChildren<TextMeshProUGUI>().text = GameData.Instance._DataMain.textPK;

                HideTogger();
                InitValue();
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        #endregion

        private void Update()
        {
            if (listTextWorld.Count > 0 && !_isShowTextWorld)
            {
                _isShowTextWorld = true;
                panelRect.gameObject.SetActive(true);
                ShowMessage(listTextWorld[0]);
                listTextWorld.RemoveAt(0);
            }
            if (TargetController.Instance._targetNow != null)
            {
                UpdateOther();
            }
            else { _canvasGroupOther.alpha = 0; ; }
        }
        #region Button

        /// <summary>
        /// Gán sự kiện cho các nút trong thanh menu chính của người chơi.
        /// </summary>
        /// <remarks>
        /// Mỗi nút trong giao diện menu sẽ mở một cửa sổ UI tương ứng khi được nhấn:
        /// <list type="bullet">
        /// <item><description><c>_ChatArea</c> → Mở giao diện nhập chat khu vực (ChatZone).</description></item>
        /// <item><description><c>_buttonInventory</c> → Mở tab hành trang của cửa sổ thông tin người chơi.</description></item>
        /// <item><description><c>_buttonOption</c> → Mở cửa sổ tùy chọn cài đặt.</description></item>
        /// <item><description><c>_buttonMessage</c> → Mở giao diện tin nhắn.</description></item>
        /// <item><description><c>_buttonClan</c> → Mở giao diện bang hội.</description></item>
        /// <item><description><c>_buttonRanking</c> → Mở giao diện bảng xếp hạng.</description></item>
        /// <item><description><c>_buttonGift</c> → Mở giao diện nhận quà.</description></item>
        /// <item><description><c>_buttonTopUp</c> → Được gán nhưng chưa xử lý hành động (để trống).</description></item>
        /// <item><description><c>_buttonArea</c> → Gửi yêu cầu đổi khu vực lên server.</description></item>
        /// <item><description><c>_inforMe</c> → Mở tab thông tin nhân vật chính (giống với nút inventory).</description></item>
        /// </list>
        /// </remarks>
        private void SetMenuBar()
        {
            _ChatArea.onClick.AddListener(() =>
            {
                UIInput uIInput = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                if (uIInput != null)
                {
                    uIInput.SetTypeInput(TypeInput.ChatZone);
                    uIInput.OpenMe();
                }
            });

            _buttonInventory.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).OpenTab(0);
            });

            _buttonOption.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIOption>(WindowType.UI_Option).OpenMe();
            });

            _buttonMessage.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIMessage>(WindowType.UI_Message).OpenMe();
            });

            _buttonClan.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIClan>(WindowType.UI_Clan).OpenMe();
            });

            _buttonRanking.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIRanking>(WindowType.UI_Rankking).OpenMe();
            });

            _buttonGift.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIGift>(WindowType.UI_Gift).OpenMe();
            });

            _buttonTopUp.onClick.AddListener(() =>
            {
                if (GameData.Instance._DataMain._roleInParty != -1)
                {
                    GameServer.gI().GetInfoPartyMe();
                }
                else
                {
                    GameServer.gI().SendParty(0);
                }
            });

            _buttonArea.onClick.AddListener(() =>
            {
                GameServer.gI().CallZone();
            });

            _inforMe.onClick.AddListener(() =>
            {
                UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).OpenTab(0);
            });
        }

        #endregion

        #region Toggle

        /// <summary>
        /// Hiển thị nhóm nút menu (togglerGroup) bằng hiệu ứng tween mượt.
        /// </summary>
        /// <remarks>
        /// - Nếu <c>togglerGroup</c> null, thoát hàm.
        /// - Kết thúc tween sẽ ẩn nút <c>arrowToggle</c>.
        /// </remarks>
        public void ShowTogger()
        {
            if (togglerGroup == null) return;

            togglerGroup.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = togglerGroup
                .DOAnchorPos(new Vector2(shownPosition.anchoredPosition.x, shownPosition.anchoredPosition.y), tweenDuration)
                .SetEase(Ease.OutCubic)
                .OnComplete(() =>
                {
                    arrowToggle.gameObject.SetActive(false);
                });
        }

        /// <summary>
        /// Ẩn nhóm nút menu (togglerGroup) bằng hiệu ứng tween.
        /// </summary>
        /// <remarks>
        /// - Nếu <c>togglerGroup</c> null, thoát hàm.
        /// - Kết thúc tween sẽ hiện nút <c>arrowToggle</c> để mở lại menu.
        /// - Nhóm được di chuyển sang trái 500 đơn vị so với vị trí hiển thị.
        /// </remarks>
        public void HideTogger()
        {
            if (togglerGroup == null) return;

            currentTween?.Kill();
            currentTween = togglerGroup
                .DOAnchorPos(new Vector2(shownPosition.localPosition.x - 500, shownPosition.localPosition.y), tweenDuration)
                .SetEase(Ease.InCubic)
                .OnComplete(() =>
                {
                    arrowToggle.gameObject.SetActive(true);
                });
        }

        #endregion

        #region OpenMenuOther
        public void OpenMenuOther(int id, CharData charData = null)
        {
            UIShowItem uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            var bn = uIShowItem.CreateButtonconfirm();
            bn._des.text = "Xem Thông Tin";
            bn.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
            UIDelaySystem.WaitUntil(() => !uIShowItem.gameObject.activeInHierarchy, () =>
                {
                    GameServer.gI().GetInfoPlayerOther(id);
                },this).Forget();
            });
            if (GameData.Instance._DataMain._roleInParty != -1)
            {
                var bn1 = uIShowItem.CreateButtonconfirm();
                bn1._des.text = "Mời Vào Nhóm";
                bn1.button.onClick.AddListener(() =>
                {
                    uIShowItem.CloseMe();

                    GameServer.gI().InviteToParty(id);
                });
            }
            var bn2 = uIShowItem.CreateButtonconfirm();
            bn2._des.text = "Chat Riêng";
            bn2.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
                Friend friend = new Friend();
                friend._id = charData._playerId;
                friend._head = charData._hair;
                friend._level = charData._level;
                friend._name = charData._namePlayer;
                friend._isOnline = true;
                friend._gender = charData._gender;
                UIMessage uIMessage = UIManager.Instance.Get<UIMessage>(WindowType.UI_Message);
                uIMessage._Liststranger.Add(friend);
                uIMessage.OnTabClicked(uIMessage._listTitle[5]);
                uIMessage.OpenMe();
            });

            var bn3 = uIShowItem.CreateButtonconfirm();
            bn3._des.text = "Giao Dịch";
            bn3.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
            });

            var bn4 = uIShowItem.CreateButtonconfirm();
            bn4._des.text = "Tỷ Thí";
            bn4.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
            });

            var bn5 = uIShowItem.CreateButtonconfirm();
            bn5._des.text = "Cừu Sát";
            bn5.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
            });

            var bn6 = uIShowItem.CreateButtonconfirm();
            bn6._des.text = "Kết Bạn";
            bn6.button.onClick.AddListener(() =>
            {
                uIShowItem.CloseMe();
            UIDelaySystem.WaitUntil (() => !uIShowItem.gameObject.activeInHierarchy, () =>
                {
                    GameServer.gI().SendFriend(1, id);
                },this).Forget();
            });

            uIShowItem.OpenMe();
        }
        #endregion
        //textworld

        /// <summary>
        /// Hiển thị một dòng text chạy ngang trên màn hình (TextWorld).
        /// </summary>
        /// <param name="message">Nội dung văn bản cần hiển thị.</param>
        /// <remarks>
        /// Thực hiện hiệu ứng text trượt từ phải sang trái theo các bước:
        /// <list type="number">
        /// <item><description>Gán nội dung <paramref name="message"/> vào thành phần <c>_textWorld</c>.</description></item>
        /// <item><description>Đặt vị trí bắt đầu cho text ở mép phải của panel.</description></item>
        /// <item><description>Di chuyển text đến gần giữa màn hình trong <c>moveTime / 2</c> giây.</description></item>
        /// <item><description>Sau 2 giây, tiếp tục di chuyển text ra khỏi panel về bên trái.</description></item>
        /// <item><description>Sau khi text biến mất, nếu không còn message nào trong <c>listTextWorld</c>, thì ẩn panel hiển thị và tắt trạng thái <c>_isShowTextWorld</c>.</description></item>
        /// </list>
        /// Sử dụng <c>DOTween</c> cho hiệu ứng chuyển động tuyến tính.
        /// </remarks>
        public void ShowMessage(string message)
        {
            _textWorld.text = message;

            textRect.anchoredPosition = new Vector2(panelRect.sizeDelta.x - textRect.sizeDelta.x / 2, 0);
            float targetX = -panelRect.sizeDelta.x / 2 + 20;
            float endTargetX = -panelRect.sizeDelta.x - textRect.sizeDelta.x / 2;

            textRect.DOAnchorPosX(targetX, moveTime / 2)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    DOVirtual.DelayedCall(2f, () =>
                    {
                        textRect.DOAnchorPosX(endTargetX, moveTime)
                            .SetEase(Ease.Linear)
                            .OnComplete(() =>
                            {
                                if (listTextWorld.Count == 0)
                                {
                                    panelRect.gameObject.SetActive(false);
                                }

                                _isShowTextWorld = false;
                            });
                    });
                });
        }


        public void ActionOther(int value)
        {
            _canvasGroupOther.alpha = value;
        }
        //skillbar
        public void ActionSkillBar(int value)
        {
            _canvasGroupSkill.alpha = value;
        }
        /// <summary>
        /// Khởi tạo thanh kỹ năng (skill bar) dựa trên dữ liệu kỹ năng của người chơi.
        /// </summary>
        /// <remarks>
        /// Thực hiện các bước sau:
        /// <list type="number">
        /// <item><description>Lặp qua danh sách ID kỹ năng trong <c>GameData.Instance._DataMain._skillbar</c>.</description></item>
        /// <item><description>Instantiate prefab <c>_skillSlotpre</c> và gán vào <c>_contentSkill</c> để tạo ô kỹ năng mới.</description></item>
        /// <item><description>Gán ID kỹ năng cho mỗi slot và đánh số thứ tự hiển thị lên UI.</description></item>
        /// <item><description>Gọi <c>Init()</c> để khởi tạo dữ liệu kỹ năng cho slot.</description></item>
        /// <item><description>Nếu kỹ năng có thời gian hồi chiêu (<c>_timeBar > 0</c>), gọi <c>SetCoolDown()</c> để thiết lập thời gian hồi.</description></item>
        /// <item><description>Chỉ hiển thị các kỹ năng có ID hợp lệ (khác -1).</description></item>
        /// <item><description>Thêm slot đã khởi tạo vào danh sách <c>_skillSlots</c> để quản lý.</description></item>
        /// </list>
        /// </remarks>
        public void GetSkillBar()
        {
            for (int i = 0; i < GameData.Instance._DataMain._skillbar.Count; i++)
            {
                var newo = Instantiate(_skillSlotpre, _contentSkill.transform);
                newo.idSkill = GameData.Instance._DataMain._skillbar[i];
                newo._count.text = $"{i + 1}";
                newo.Init();

                foreach (var data in GameData.Instance._DataMain._Skills)
                {
                    if (data._Id == GameData.Instance._DataMain._skillbar[i])
                    {
                        if (data._timeBar > 0)
                        {
                            newo.SetCoolDown(data._timeBar);
                        }
                    }
                }

                if (newo.idSkill != -1)
                {
                    newo.gameObject.SetActive(true);
                }

                _skillSlots.Add(newo);
            }
        }

        /// <summary>
        /// Thiết lập lại thời gian hồi chiêu (cooldown) cho một kỹ năng cụ thể trong thanh kỹ năng.
        /// </summary>
        /// <param name="id">ID của kỹ năng cần cập nhật thời gian hồi.</param>
        /// <remarks>
        /// - Tìm kỹ năng trong danh sách <c>GameData.Instance._DataMain._Skills</c> theo ID.
        /// - Nếu tìm thấy, lặp qua các slot kỹ năng hiện có trong <c>_skillSlots</c>.
        /// - Với mỗi slot có ID trùng khớp, gọi <see cref="SkillSlot.SetCoolDown(float)"/> để cập nhật thời gian hồi.
        /// </remarks>
        public void SetCoolDownSkill(int id)
        {
           
            Skill skill = GameData.Instance._DataMain._Skills.FirstOrDefault(x => x._Id == id);
            if (skill != null)
            {
                foreach (var data in UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD)._skillSlots)
                {
                   
                    if (data.idSkill == id)
                    {
                        data.SetCoolDown(skill._coolDown);
                       
                    }
                }
            }
        }

        //UPdateValue
        /// <summary>
        /// Khởi tạo các giá trị hiển thị ban đầu cho UI nhân vật chính: HP, MP, EXP và cấp độ.
        /// </summary>
        /// <remarks>
        /// - Gán giá trị tối đa và hiện tại cho các thanh trạng thái: <c>_sliderHP</c>, <c>_sliderHP2</c>, <c>_sliderMP</c>, <c>_sliderEXP</c>.
        /// - Hiển thị số HP, MP, và EXP dưới dạng text với định dạng theo văn hóa Việt Nam.
        /// - Tính phần trăm kinh nghiệm hiện tại dựa trên EXP cần để lên cấp.
        /// - Cập nhật cấp độ người chơi.
        /// - Gọi <c>GetSkillBar()</c> bị comment, có thể được bật nếu muốn khởi tạo kỹ năng ngay tại đây.
        /// </remarks>
        private void InitValue()
        {
            _sliderHP.maxValue = GameData.Instance._DataMain._hpFull;
            _sliderHP.value = GameData.Instance._DataMain._hp;

            _sliderHP2.maxValue = GameData.Instance._DataMain._hpFull;
            _sliderHP2.value = GameData.Instance._DataMain._hp;

            _sliderMP.maxValue = GameData.Instance._DataMain._mpFull;
            _sliderMP.value = GameData.Instance._DataMain._mp;

            _sliderEXP.maxValue = GameData.Instance._DataMain._expToUp;
            _sliderEXP.value = GameData.Instance._DataMain._expCurent;

            _HP.text = string.Format(cultureVN, "{0:N0}", GameData.Instance._DataMain._hp);
            _MP.text = string.Format(cultureVN, "{0:N0}", GameData.Instance._DataMain._mp);
            _EXP.text = string.Format(cultureVN, "{0:F2}%",
                ((double)GameData.Instance._DataMain._expCurent / (double)GameData.Instance._DataMain._expToUp) * 100);

            _lever.text = GameData.Instance._DataMain._level.ToString();

            //GetSkillBar(); // Gọi nếu muốn khởi tạo thanh kỹ năng ở đây.
        }


        /// <summary>
        /// Cập nhật giao diện hiển thị trạng thái nhân vật chính (HP, MP, EXP và các giá trị liên quan).
        /// </summary>
        /// <remarks>
        /// Hàm này được gọi khi dữ liệu người chơi thay đổi (thông qua sự kiện).
        /// Thực hiện các bước:
        /// <list type="bullet">
        /// <item><description>Cập nhật thanh HP và text HP hiện tại.</description></item>
        /// <item><description>Cập nhật thanh MP và text MP hiện tại.</description></item>
        /// <item><description>Cập nhật thanh EXP và phần trăm hiển thị EXP hiện tại.</description></item>
        /// <item><description>Cập nhật các thông tin tiền tệ hoặc chỉ số liên quan (nếu có) qua <c>UpdateCurrency</c>.</description></item>
        /// </list>
        /// </remarks>
        private void UpDatePlayer()
        {
            UpdateHP(GameData.Instance._DataMain._hp + GameData.Instance._DataMain._shield, GameData.Instance._DataMain._hpFull + GameData.Instance._DataMain._shield);
            UpdateShied();         
            UpdateMP(GameData.Instance._DataMain._mp, GameData.Instance._DataMain._mpFull);
            UpdateEXP(GameData.Instance._DataMain._expCurent, GameData.Instance._DataMain._expToUp);
            UpdateCurrency(
                GameData.Instance._DataMain._hp,
                GameData.Instance._DataMain._mp,
                GameData.Instance._DataMain._expCurent
            );
          
        }

        /// <summary>
        /// Cập nhật văn bản hiển thị cho HP, MP, EXP và cấp độ của người chơi.
        /// </summary>
        /// <param name="hp">Giá trị HP hiện tại.</param>
        /// <param name="mp">Giá trị MP hiện tại.</param>
        /// <param name="EXP">Giá trị EXP hiện tại.</param>
        /// <remarks>
        /// - HP và MP được cập nhật bằng hiệu ứng số động thông qua <see cref="AnimateTextNumber"/>.
        /// - EXP được định dạng theo phần trăm (2 chữ số thập phân) và hiển thị trực tiếp.
        /// - Cấp độ hiện tại được cập nhật từ <c>GameData.Instance._DataMain._level</c>.
        /// </remarks>
        private void UpdateCurrency(long hp, long mp, long EXP)
        {
            AnimateTextNumber(_HP, hp);
            AnimateTextNumber(_MP, mp);
            _EXP.text = string.Format(cultureVN, "{0:F2}%", ((double)EXP / (double)GameData.Instance._DataMain._expToUp) * 100);
            _lever.text = GameData.Instance._DataMain._level.ToString();
        }

        /// <summary>
        /// Tạo hiệu ứng chuyển động số (đếm tăng dần) cho một thành phần text.
        /// </summary>
        /// <param name="textComponent">Thành phần <see cref="TextMeshProUGUI"/> sẽ hiển thị số.</param>
        /// <param name="newValue">Giá trị mục tiêu cần tăng đến.</param>
        /// <remarks>
        /// - Chuyển đổi giá trị hiện tại trong text thành số <c>long</c>.
        /// - Sử dụng <see cref="DOTween.To"/> để tween từ giá trị hiện tại đến <paramref name="newValue"/> trong 0.3 giây.
        /// - Định dạng số theo chuẩn Việt Nam với dấu phân cách hàng nghìn là dấu chấm (“.”).
        /// - Phù hợp để dùng cho các chỉ số như HP, MP, EXP, tiền tệ, v.v.
        /// </remarks>
        private void AnimateTextNumber(TextMeshProUGUI textComponent, long newValue)
        {
            long currentValue = 0;
            long.TryParse(textComponent.text.Replace(".", ""), out currentValue);

            var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            culture.NumberFormat.NumberGroupSeparator = ".";

            DOTween.To(() => currentValue, x =>
            {
                currentValue = x;
                textComponent.text = currentValue.ToString("N0", culture);
            }, newValue, 0.3f);
        }
        public void UpdateShied()
        {
            if (GameData.Instance._DataMain._shield > 0)
            {
                _slideShiled.gameObject.SetActive(true);
                _slideShiled.maxValue=GameData.Instance._DataMain._shield+GameData.Instance._DataMain._hpFull;
                _slideShiled.value = GameData.Instance._DataMain._shield + GameData.Instance._DataMain._hp;
            }
            else
            {
                _slideShiled.gameObject.SetActive(false);
            }
        }
        /// <summary>
        /// Cập nhật giá trị thanh máu (HP) hiện tại và tối đa trên giao diện người chơi.
        /// </summary>
        /// <param name="hp">Giá trị HP hiện tại.</param>
        /// <param name="maxHP">Giá trị HP tối đa.</param>
        /// <remarks>
        /// - Gán giá trị <paramref name="maxHP"/> cho cả hai thanh máu: <c>_sliderHP</c> và <c>_sliderHP2</c>.
        /// - Sử dụng <see cref="DOTween"/> để tween thanh chính <c>_sliderHP</c> đến <paramref name="hp"/> trong 0.2 giây.
        /// - Sau khi tween xong, tiếp tục tween thanh phụ <c>_sliderHP2</c> đến cùng giá trị — thường dùng để tạo hiệu ứng giảm máu chậm.
        /// - Mỗi tween được hoàn tất và hủy để tránh conflict tween cũ.
        /// </remarks>
        private void UpdateHP(long hp, long maxHP)
        {
            _sliderHP.maxValue = maxHP;
            _sliderHP2.maxValue = maxHP;

            _TweenHP.Complete();
            _TweenHP2.Complete();

            _TweenHP = _sliderHP.DOValue(hp, 0.2f).OnComplete(() =>
            {
                _TweenHP.Kill();

                _TweenHP2 = _sliderHP2.DOValue(hp, 0.2f).OnComplete(() =>
                {
                    _TweenHP2.Kill();
                });
            });
        }

        /// <summary>
        /// Cập nhật giá trị thanh MP (năng lượng phép) hiện tại và tối đa trên giao diện.
        /// </summary>
        /// <param name="mp">Giá trị MP hiện tại.</param>
        /// <param name="maxMP">Giá trị MP tối đa.</param>
        /// <remarks>
        /// - Cập nhật giá trị tối đa cho thanh MP.
        /// - Sử dụng <see cref="DOTween"/> để tween giá trị thanh MP từ giá trị hiện tại đến <paramref name="mp"/> trong 0.2 giây.
        /// - Trước khi tween, hoàn tất tween hiện tại bằng <c>_TweenMP.Complete()</c> để tránh xung đột.
        /// - Sau khi hoàn tất tween, gọi <c>_TweenMP.Kill()</c> để giải phóng tween.
        /// </remarks>
        private void UpdateMP(long mp, long maxMP)
        {
            _sliderMP.maxValue = maxMP;

            _TweenMP.Complete();
            _TweenMP = _sliderMP.DOValue(mp, 0.2f).OnComplete(() =>
            {
                _TweenMP.Kill();
            });
        }

        /// <summary>
        /// Cập nhật giá trị thanh EXP hiện tại và tối đa với hiệu ứng tween mượt.
        /// </summary>
        /// <param name="mp">Giá trị EXP hiện tại (lưu ý: tham số đặt tên là <c>mp</c> nhưng đại diện cho EXP).</param>
        /// <param name="maxMP">Giá trị EXP tối đa để lên cấp (tham số tên <c>maxMP</c>, thực tế là max EXP).</param>
        /// <remarks>
        /// ⚠️ Lưu ý: các tham số <c>mp</c> và <c>maxMP</c> đặt tên không đúng chức năng, nên đổi thành <c>exp</c> và <c>maxExp</c> để rõ nghĩa.
        /// 
        /// - Cập nhật <c>_sliderEXP</c> với giá trị tối đa và giá trị hiện tại.
        /// - Sử dụng <see cref="DOTween"/> để tween giá trị EXP trong 0.2 giây.
        /// - Trước khi tween, gọi <c>Complete()</c> để đảm bảo tween trước kết thúc.
        /// - Kết thúc tween sẽ gọi <c>Kill()</c> để giải phóng bộ nhớ tween.
        /// </remarks>
        private void UpdateEXP(long mp, long maxMP) // Nên đổi thành: UpdateEXP(long exp, long maxExp)
        {
            _sliderEXP.maxValue = maxMP;

            _TweenEXP.Complete();
            _TweenEXP = _sliderEXP.DOValue(mp, 0.2f).OnComplete(() =>
            {
                _TweenEXP.Kill();
            });
        }

        //ItemTime
        public void Set(int id, int time)
        {
            var data = _listItemTime.FirstOrDefault(x => x.id == id);
            if (data != null)
            {
                _listItemTime.Remove(data);
                Destroy(data.gameObject);
            }
            var newa = Instantiate(_itmeTimePre, _ItemTimeParent.transform);
            _listItemTime.Add(newa);
            newa.Set(id, time);
            newa.gameObject.SetActive(true);
        }
        public void RemoveItemTime(ItemTime itemTime)
        {
            var data = _listItemTime.FirstOrDefault(x => x.id == itemTime.id);
            if (data != null)
            {
                _listItemTime.Remove(data);
                Destroy(data.gameObject);
            }
        }
        private void UpdateOther()
        {
            var target = TargetController.Instance._targetNow;

            // Nếu không có target hoặc target là NPC thì ẩn UI
            if (target is null or NpcCharacter)
            {
                _canvasGroupOther.alpha = 0;
                return;
            }

            // Nếu target là EnemyCharacter
            if (target is EnemyCharacter enemy)
            {
                if (enemy._enemyData?._hpEnemy < 1)
                {
                    _canvasGroupOther.alpha = 0;
                    return;
                }

                _canvasGroupOther.alpha = 1;
                switch (enemy._enemyData._levelBoss)
                {
                    case 1:
                        _nameOther.text = "(TA) " + enemy._enemyData._nameEnemy;
                        break;
                    case 2:
                        _nameOther.text = "(TL) " + enemy._enemyData._nameEnemy;
                        break;
                    default:
                        _nameOther.text = enemy._enemyData._nameEnemy;
                        break;
                }

                _sliderOtherHP.maxValue = enemy._enemyData._maxHp;
                _TweenHpOther?.Kill();
                _TweenHpOther = _sliderOtherHP.DOValue(enemy._enemyData._hpEnemy, 0.5f).OnComplete(() => _TweenHpOther?.Kill());
                _HPOther.text = enemy._enemyData._hpEnemy.ToString();
                _levelOther.text = enemy._enemyData._level.ToString();
                return;
            }

            // Nếu target là CharacterPlayer
            if (target is CharacterPlayer player)
            {
                if (player._CharData?._hp < 1)
                {
                    _canvasGroupOther.alpha = 0;
                    return;
                }

                _canvasGroupOther.alpha = 1;
                _nameOther.text = player._CharData._namePlayer;
                _sliderOtherHP.maxValue = player._CharData._hpFull;
                _TweenHpOther?.Kill();
                _TweenHpOther = _sliderOtherHP.DOValue(player._CharData._hp, 0.5f).OnComplete(() => _TweenHpOther?.Kill());
                _HPOther.text = player._CharData._hp.ToString();
                _levelOther.text = player._CharData._level.ToString();
                return;
            }
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
        }

        public override void Close()
        {
            base.Close();
        }
        public override void CloseMe()
        {
           base.CloseMe();
        }

        protected override void OnDestroy()
        {
           base.OnDestroy();
            GameEvent.Instance.Unsubscribe(ListEvent.UpdatePlayer.ToString(), UpDatePlayer);
            GameEvent.Instance.Unsubscribe(ListEvent.UPdateOther.ToString(), UpdateOther);          
            GameEvent.Instance.Unsubscribe<int, int>(ListEvent.SetItemTIme.ToString(), Set);
            GameEvent.Instance.Unsubscribe<ItemTime>(ListEvent.RemoveItemTime.ToString(), RemoveItemTime);
            GameEvent.Instance.Unsubscribe<int, CharData>(ListEvent.OpenOther.ToString(), OpenMenuOther);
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

