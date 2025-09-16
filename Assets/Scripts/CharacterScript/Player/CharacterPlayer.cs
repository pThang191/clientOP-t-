using CharacterScript.Base;
using CharacterScript.Interface;
using Cysharp.Threading.Tasks;
using Data;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIWindow;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
namespace CharacterScript.Player
{
    public class CharacterPlayer : Character, ISelect, IAttackable
    {
        #region Component

        [Header("Component")]

        /// <summary>
        /// Dữ liệu chính của nhân vật (Level, HP, tên, kỹ năng...).
        /// </summary>
        public CharData _CharData = new CharData();

        /// <summary>
        /// Hệ thống điều khiển chuyển động của nhân vật.
        /// </summary>
        [InfoBox("Đây là script DI chuyển Player")]
        public CharacterMovement _Movment;

        /// <summary>
        /// Hệ thống xử lý hoạt ảnh (animation) cho nhân vật.
        /// </summary>
        public CharacterAnimation _Animation;

        /// <summary>
        /// Hệ thống quản lý kỹ năng của nhân vật (học, nâng cấp, dùng...).
        /// </summary>
        public CharacterSkillSystem _SkillSystem;

        /// <summary>
        /// Hệ thống kỹ năng hành động (kỹ năng chủ động sử dụng trong trận).
        /// </summary>
        public CharacterActionSkill _ActionSkill;
        public CharacterAuto _characterAuto;

        #endregion

        #region BoolValue

        [Header("BoolValue")]

        /// <summary>
        /// Xác định đây có phải là nhân vật chính do người chơi điều khiển hay không.
        /// </summary>
        public bool _isMain;

        /// <summary>
        /// Nhân vật đang ở chế độ tự động điều khiển (AI hoặc auto-battle).
        /// </summary>
        public bool _isAuto;

        /// <summary>
        /// Xác định nhân vật này có phải là boss hay không.
        /// </summary>
        public bool _isBoss;

        public bool _isBlock;

        #endregion

        #region Gameobject

        /// <summary>
        /// Canvas riêng của nhân vật, thường chứa UI popup hoặc tên.
        /// </summary>
        public Canvas _Canvas;

        /// <summary>
        /// Mũi tên chỉ hướng hoặc đánh dấu trên đầu nhân vật.
        /// </summary>
        [SerializeField] private GameObject _arrow;

        /// <summary>
        /// Nút chọn nhân vật (ví dụ: khi click vào nhân vật trong danh sách hoặc chiến trường).
        /// </summary>
        [SerializeField] private Button _Select;

        /// <summary>
        /// Hiển thị tên nhân vật lên trên đầu.
        /// </summary>
        [SerializeField] private TextMeshProUGUI _name;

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
        public int indexTarget;
        #endregion


        /// <summary>
        /// Hàm Awake của Unity, được gọi khi đối tượng được khởi tạo.
        /// Gọi base và ẩn popup ban đầu.
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            popup.gameObject.SetActive(false);
        }
        public float GetLocalScaleAnimation() { return _Animation.transform.localScale.x; }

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
        /// Hàm update vật lý (FixedUpdate) cho nhân vật.
        /// Kế thừa từ base – hiện tại chưa thêm logic riêng.
        /// </summary>
        public override void DoFixedUpdate()
        {
            base.DoFixedUpdate();
            _Movment.DoFixedUpdate();
        }

        /// <summary>
        /// Hàm update mỗi khung hình.
        /// Cập nhật movement, animation sorting layer dựa trên vị trí Y (để đảm bảo nhân vật sâu hơn được vẽ sau).
        /// </summary>
        public override void DoUpdate()
        {
            base.DoUpdate();
            DetectTargets();
            // Cập nhật chuyển động
            _Movment.DoUpdate();
            _characterAuto.DoUpdate();
            if (_Animation._isSkill || !_Animation.isChange || _Animation.GetLayer() == "Front4") return;
            // Tính sorting order dựa trên vị trí Y (càng thấp càng ở trên)        
            int sorting = Mathf.RoundToInt(-transform.position.y * 100);
            if (_Animation.GetSorting() != sorting)
            {
                _Animation.ChangeSorting(sorting);
                _Canvas.sortingOrder = sorting;
            }
        }


        /// <summary>
        /// Hàm khởi tạo nhân vật khi được spawn vào bản đồ.
        /// Thực hiện:
        /// - Gán tên nhân vật lên UI.
        /// - Ẩn tên nếu đây là nhân vật chính.
        /// - Đăng ký các sự kiện: tấn công, chết, sống lại.
        /// - Khởi tạo hệ thống animation và kỹ năng.
        /// - Gán sự kiện chọn nhân vật vào nút UI (_Select).
        /// </summary>
        public override void Init()
        {
            base.Init();

            _name.text = _CharData._namePlayer;
            _name.gameObject.SetActive(!_isMain);

            GameEvent.Instance.Subscribe<CharacterTarger>(PlayerEvent.ActionAttack.ToString(), _ActionSkill.Attack);
            GameEvent.Instance.Subscribe<int>(ListEventGame.Game_PlayerDie.ToString(), PlayerDie);
            GameEvent.Instance.Subscribe<int>(ListEventGame.Game_PlayerLive.ToString(), PlayerLive);

            _Animation.Init();
            _SkillSystem.Init();


            _Select.onClick.AddListener(() =>
            {
                UISelectOther uIManager = UIManager.Instance.Get<UISelectOther>(WindowType.UI_SelectOther);

                if (TargetController.Instance._targetNow != null)
                {
                    if (TargetController.Instance._targetNow is CharacterPlayer)
                    {
                        CharacterPlayer characterPlayer = TargetController.Instance._targetNow.GetComponent<CharacterPlayer>();
                        uIManager.idplayer = characterPlayer._CharData._playerId;
                        uIManager.OpenMe();
                        _Select.gameObject.SetActive(false);
                    }

                }


            });
        }

        /// <summary>
        /// Bật hoặc tắt tất cả collider dạng `BoxCollider` của nhân vật.
        /// Dùng để khóa hoặc mở va chạm.
        /// </summary>
        /// <param name="value">True để bật, false để tắt collider.</param>
        public void SetBoxActive(bool value)
        {
            BoxCollider[] colliders = GetComponents<BoxCollider>();
            foreach (BoxCollider col in colliders)
            {
                col.enabled = value;
            }
        }

        /// <summary>
        /// Bật hoặc tắt collider chính của nhân vật chính (BoxCollider2D thứ 2).
        /// Dùng để xử lý va chạm riêng biệt cho main player.
        /// </summary>
        /// <param name="value">True để bật, false để tắt.</param>
        public void SetBoxMain(bool value)
        {
            BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
            colliders[1].enabled = value;
        }

        /// <summary>
        /// Hàm dùng để xử lý logic khi nhân vật được load (chưa sử dụng).
        /// Có thể dùng để khôi phục trạng thái từ server hoặc load save.
        /// </summary>
        public void Onload()
        {
            // TODO: Xử lý sau nếu cần
        }

        /// <summary>
        /// Hàm xử lý khi nhân vật rời khỏi bản đồ.
        /// Gỡ đăng ký khỏi danh sách, hủy đối tượng và hủy đăng ký sự kiện.
        /// </summary>
        public void LeaveMap()
        {
            GameData.Instance._CharacterInMap.Remove(_CharData);
            GameController.Instance._characterPlayers.Remove(this);
            PoolingContronller.Instance.Despawn(gameObject);

            // Hủy các sự kiện đã đăng ký
            GameEvent.Instance.Unsubscribe<CharacterTarger>(PlayerEvent.ActionAttack.ToString(), _ActionSkill.Attack);
            GameEvent.Instance.Unsubscribe<int>(ListEventGame.Game_PlayerDie.ToString(), PlayerDie);
            GameEvent.Instance.Unsubscribe<int>(ListEventGame.Game_PlayerLive.ToString(), PlayerLive);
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
        /// <summary>
        /// Thiết lập màu tên nhân vật hiển thị trên đầu.
        /// </summary>
        /// <param name="color">Chuỗi mã màu hex (ví dụ "#FF0000").</param>
        public void SetNameColor(string color)
        {
            _name.color = ReadColor.FromHex(color);
        }

        /// <summary>
        /// Bật/tắt hiển thị mũi tên chỉ nhân vật và nút chọn.
        /// </summary>
        /// <param name="value">True để bật, False để tắt.</param>
        public void ActiveArow(bool value)
        {
            _arrow.SetActive(value);
            _Select.gameObject.SetActive(value);
        }

        /// <summary>
        /// Sự kiện khi người chơi click chuột vào nhân vật.
        /// Nếu không có UI nào đang mở thì thực hiện chọn.
        /// </summary>
        protected override void OnMouseDown()
        {
            if (UIManager.Instance.IsOpenUI) return;
            Selectobject();
        }

        /// <summary>
        /// Logic xử lý tấn công đối tượng mục tiêu.
        /// (Hiện chưa được cài đặt, có thể mở rộng sau).
        /// </summary>
        /// <param name="target">Mục tiêu bị tấn công.</param>
        public void Attack(Character target)
        {
            // TODO: Triển khai logic tấn công
        }

        /// <summary>
        /// Xử lý khi người chơi click chọn nhân vật.
        /// Nếu không phải là nhân vật chính và không đang mở UI, phát sự kiện chọn mục tiêu.
        /// </summary>
        public void Selectobject()
        {
            if (!_isMain && !UIManager.Instance.IsOpenUI)
            {
                GameEvent.Instance.Trigger<Character>(ListEventGame.Game_SelectTarget.ToString(), this);
            }
        }

        /// <summary>
        /// Sự kiện khi nhân vật chết (theo ID).
        /// Phát hoạt ảnh chết và xử lý riêng cho nhân vật chính (đóng vật lý, ghi nhớ vị trí).
        /// </summary>
        /// <param name="id">ID người chơi bị chết.</param>
        private void PlayerDie(int id)
        {
            if (id == _CharData._playerId)
            {
                _Animation.PlayAnimation(PlayerAnimationState.PlayerDie);
                _Animation._isSkill = false;
                if (_isMain)
                {
                    _Movment.rb.bodyType = RigidbodyType2D.Static;
                    _Movment.jumpPosition = transform.position;

                }
            }
        }

        /// <summary>
        /// Sự kiện khi nhân vật sống lại (theo ID).
        /// Phát hoạt ảnh idle và mở lại vật lý nếu là nhân vật chính.
        /// </summary>
        /// <param name="id">ID người chơi sống lại.</param>
        private void PlayerLive(int id)
        {
            if (id == _CharData._playerId)
            {
                _Animation.PlayAnimation(PlayerAnimationState.PlayerIdle);

                if (_isMain)
                {
                    _Movment.rb.bodyType = RigidbodyType2D.Dynamic;
                }
            }
        }

        /// <summary>
        /// Hiển thị popup sát thương khi nhân vật bị tấn công.
        /// Hiện số lượng sát thương và màu sắc khác nhau nếu chí mạng.
        /// </summary>
        /// <param name="damage">Số sát thương nhận.</param>
        /// <param name="isCrit">Có phải đòn chí mạng không.</param>
        public void TakeDamage(float damage, bool isCrit)
        {
            if (damage <= 0) return;

            var pp = PoolingContronller.Instance.Spawn(
                PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()),
                Vector2.zero
            );
            if (!_Animation._isSkill) { _isBlock = true; }
            var ppx = pp.GetComponent<TextPopup>();
            ppx.SetPos(transform);
            if (damage > 0)
            {
                if (isCrit)
                    ppx.Show($"-{damage}", ReadColor.Yellow);
                else
                    ppx.Show($"-{damage}", ReadColor.Red);
            }
            else
            {
                ppx.Show($"Né", ReadColor.LightGray);
            }

        }

        /// <summary>
        /// Hiển thị popup khi nhân vật nhận kinh nghiệm (EXP).
        /// </summary>
        /// <param name="exp">Số lượng EXP nhận được.</param>
        public void PlusExp(long exp)
        {
            var pp = PoolingContronller.Instance.Spawn(
                PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()),
                Vector2.zero
            );

            var ppx = pp.GetComponent<TextPopup>();
            ppx.SetPos(transform);
            ppx.Show($"+{exp} exp", ReadColor.Green);
        }

        public void DetectTargets()
        {
            var targetNow = TargetController.Instance._targetNow;

            if (targetNow != null && targetNow.CompareTag("Player"))
            {
                var character = targetNow.GetComponent<Character>();
                if (character == null) return;
            }

            if (targetNow != null /*|| TargetController.Instance._target2 != null*/) return;

            var targets = Physics2D.OverlapCircleAll(transform.position, 3)
             .Where(c =>
             {
               if (c.CompareTag("Player"))
               {
                  var cp = c.GetComponent<CharacterPlayer>();
                  return cp != null && !cp._isMain;
                }
                return c.CompareTag("Enemy") || c.CompareTag("NPC");
              })
              .OrderBy(c => Vector2.Distance(transform.position, c.transform.position))
              .ToArray();


            if (targets.Length == 0) return;

            float minDistance = 4f;
            var closest = targets.FirstOrDefault(t =>
                Vector2.Distance(transform.position, t.transform.position) < minDistance);

            if (closest != null)
            {
                Character character = closest.GetComponent<Character>();
                indexTarget = Array.IndexOf(targets, closest);
                TargetController.Instance.Target2(character);

            }
        }

    }

    public class PlayerTakeDame
    {

    }
}

