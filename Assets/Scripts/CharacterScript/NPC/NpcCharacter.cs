using CharacterScript.Base;
using CharacterScript.Interface;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Spine.Unity;
using TMPro;
using UIScripts.SystemUI;
using Unity.VisualScripting;
using UnityEngine;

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

        #region Character
        public void Attack(Character target)
        {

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

