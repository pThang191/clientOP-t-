using CharacterScript.Base;
using CharacterScript.Interface;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Spine.Unity;
using System.Threading;
using TMPro;
using UIScripts.SystemUI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace CharacterScript.NPC
{
    public class NpcCharacter : Character, IAttackable, ISelect
    {
        [Header("NPC")]

        /// <summary>
        /// Dữ liệu cơ bản của NPC, chứa thông tin ID, tên, vị trí, nhiệm vụ,...
        /// </summary>
        [ShowInInspector, ReadOnly] public NpcData _npcData;

        /// <summary>
        /// Component điều khiển hoạt ảnh của NPC, sử dụng Spine.
        /// </summary>
        [SerializeField] private NpcAnimation _npcAnimation;

        /// <summary>
        /// UI hiển thị tên của NPC bằng TextMeshPro.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _namePlayer;

        /// <summary>
        /// Biểu tượng mũi tên trên đầu NPC (chỉ định hoặc dẫn đường).
        /// </summary>
        [SerializeField] private GameObject _arrow;

        /// <summary>
        /// Collider dùng để phát hiện va chạm hoặc click với NPC.
        /// </summary>
        [SerializeField] private BoxCollider2D _BoxCollider2D;

        /// <summary>
        /// RectTransform dùng để định vị các UI liên quan đến NPC (thanh máu, tên,...).
        /// </summary>
        [SerializeField] private RectTransform _rec;

        /// <summary>
        /// Text dùng để hiển thị popup thông báo (ví dụ: nhận sát thương, hồi máu...).
        /// </summary>
        public TextMeshProUGUI popupText;

        /// <summary>
        /// Thời gian hiển thị popup (theo giây).
        /// </summary>
        public float displayDuration = 3f;

        /// <summary>
        /// Transform chứa text popup.
        /// </summary>
        public RectTransform popup;

        /// <summary>
        /// Nền của popup, dùng để hiển thị đằng sau text.
        /// </summary>
        public RectTransform backgroundpopup;

        /// <summary>
        /// Token dùng để huỷ hiển thị popup nếu bị ghi đè hoặc kết thúc sớm.
        /// </summary>
        private CancellationTokenSource cts;
        #region Character
        public void Attack(Character target)
        {

        }

        /// <summary>
        /// Hiển thị popup văn bản trên nhân vật (ví dụ: sát thương, hồi máu...).
        /// Thời gian hiển thị sẽ tự động biến mất sau `displayDuration`.
        /// </summary>
        /// <param name="text">Nội dung văn bản cần hiển thị.</param>
        public void ShowText(string text)
        {
            popupText.text = text;
            popup.gameObject.SetActive(true);

            // Cập nhật layout để căn lại popup
            LayoutRebuilder.ForceRebuildLayoutImmediate(popupText.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(backgroundpopup);
            LayoutRebuilder.ForceRebuildLayoutImmediate(popup);

            // Hủy token cũ nếu đang chạy popup cũ
            cts?.Cancel();
            cts = new CancellationTokenSource();

            // Bắt đầu đếm ngược để ẩn popup
            HideLaterAsync(cts.Token).Forget();
        }

        /// <summary>
        /// Ẩn popup sau một khoảng thời gian chờ (dựa trên `displayDuration`).
        /// Có thể bị huỷ nếu có token cancel.
        /// </summary>
        /// <param name="token">Token để huỷ hiển thị nếu cần.</param>
        private async UniTaskVoid HideLaterAsync(CancellationToken token)
        {
            try
            {
                await UniTask.Delay((int)(displayDuration * 1000), cancellationToken: token);
                popup.gameObject.SetActive(false);
            }
            catch
            {
                // Bị hủy thì không làm gì cả
            }
        }

        /// <summary>
        /// Xử lý sự kiện khi người chơi chọn NPC.
        /// Nếu NPC đang được chọn và UI không mở:
        ///     - Bật chế độ tự động và tấn công.
        ///     - Nếu khoảng cách đủ gần (< 3), gửi lệnh mở menu NPC từ server.
        /// Nếu chưa được chọn, kích hoạt sự kiện chọn mục tiêu.
        /// </summary>
        public void Selectobject()
        {
            if (TargetController.Instance._targetNow == this && !UIManager.Instance.IsOpenUI)
            {
                InputController.Instance.isAuto = true;
                InputController.Instance.isAttack = true;
                float distance = Vector2.Distance(transform.localPosition, GameController.Instance._mainCharacter.transform.localPosition);
                if (distance < 3)
                {
                    GameServer.gI().OpenMenu(_npcData._npcId);
                }
              
                return;
            }
            {
                GameEvent.Instance.Trigger<Character>(ListEventGame.Game_SelectTarget.ToString(), this);

            }
        }

        protected override void Awake()
        {
            base.Awake();
        }

        public override void DoUpdate()
        {
            base.DoUpdate();
        }
        private void Update()
        {
           
        }
        /// <summary>
        /// Khởi tạo NPC trên bản đồ:
        /// - Gán `NpcAnimation` nếu chưa có.
        /// - Đặt vị trí UI theo dữ liệu đã lưu.
        /// - Load hoạt ảnh từ Addressables.
        /// - Đặt vị trí thực tế của NPC trên bản đồ.
        /// - Hiển thị tên NPC.
        /// </summary>
        public override void Init()
        {
            base.Init();

            // Gán component animation nếu chưa có
            if (_npcAnimation == null)
            {
                _npcAnimation = GetComponentInChildren<NpcAnimation>();
            }

            // Lấy vị trí UI nếu có dữ liệu đã lưu
            if (LoadData.GetNpcPosition(_npcData._npcId, out Vector2 npcPos))
            {
                _rec.anchoredPosition = npcPos;
            }

            // Load dữ liệu hoạt ảnh từ Addressables
            _npcAnimation.OnLoad();

            // Đặt lại vị trí NPC trong world
            transform.position = Vector3.zero;
            transform.position = new Vector2(_npcData._x, _npcData._y);
            transform.position = new Vector3(transform.position.x + 0.1f, transform.position.y, transform.position.z); // Bù lệch nhỏ để hiển thị đúng

            // Hiển thị tên
            _namePlayer.text = _npcData._nameNpc;
        }


        protected override void OnDisable()
        {
            base.OnDisable();


        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        protected override void Start()
        {
            base.Start();
        }

        public void ActiveArow(bool value)
        {
            _arrow.SetActive(value);
        }

        protected override void OnMouseDown()
        {
            Debug.Log("davaodayyy");
            base.OnMouseDown();
            if (UIManager.Instance.IsOpenUI) return;
            Selectobject();
        }
        #endregion



    }
}

