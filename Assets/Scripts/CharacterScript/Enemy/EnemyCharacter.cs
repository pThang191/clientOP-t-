using CharacterScript.Base;
using CharacterScript.Enemy;
using CharacterScript.Interface;
using CharacterScript.Player;
using Cysharp.Threading.Tasks;
using Data;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;
namespace CharacterScript.Enemy
{
    public class EnemyCharacter : Character,ISelect,IAttackable
    {
        /// <summary>
        /// Dữ liệu của quái (ID, máu, sát thương, cấp độ...).
        /// </summary>
        public MobData _enemyData;

        /// <summary>
        /// Tham chiếu đến người chơi trong scene (mục tiêu của quái).
        /// </summary>
        public CharacterPlayer _player;

        #region Component

        [Header("Component")]

        /// <summary>
        /// Quản lý hoạt ảnh Spine của enemy.
        /// </summary>
        [SerializeField] public EnemyAnimation _enemyAnimation;

        /// <summary>
        /// Điều khiển logic di chuyển của enemy (rượt đuổi, tìm mục tiêu...).
        /// </summary>
        [SerializeField] public EnemyMove _enemyMove;

        /// <summary>
        /// Logic tấn công của enemy.
        /// </summary>
        [ShowInInspector] private EnemyAttack _enemyAttack = new EnemyAttack();

        #endregion
        #region Gameobject

        [Header("Gameobject")]

        /// <summary>
        /// Hiệu ứng VFX hiển thị khi enemy là elite (tinh anh).
        /// </summary>
        [SerializeField] private GameObject vfxElite;

        /// <summary>
        /// Hiệu ứng VFX hiển thị khi enemy là boss.
        /// </summary>
        [SerializeField] private GameObject vfxBoss;

        /// <summary>
        /// Mũi tên hiển thị phía trên enemy (chỉ dẫn, đánh dấu...).
        /// </summary>
        [SerializeField] private GameObject _arrow;

        /// <summary>
        /// Thanh máu của enemy.
        /// </summary>
        public Slider _healthBar;

        /// <summary>
        /// RectTransform của UI thanh máu (để xoay theo camera nếu cần).
        /// </summary>
        public RectTransform _rec;
        UISkillHUD uIActionHUD => UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD);
        #endregion

        #region Character method
        public void Attack(Character target)
        {
            
        }

        /// <summary>
        /// Gọi khi người chơi chọn vào đối tượng (enemy, NPC, v.v...).
        /// Kiểm tra điều kiện UI và kích hoạt hành vi chiến đấu nếu đã chọn trước.
        /// </summary>
        /// <remarks>
        /// - Nếu đang mở UI → bỏ qua xử lý chọn mục tiêu.
        /// - Nếu đối tượng này đã được chọn làm mục tiêu hiện tại:
        ///     - Kích hoạt trạng thái tự động: auto attack, auto move.
        ///     - Đánh dấu là đã double click để bắt đầu tấn công.
        /// - Gửi sự kiện <c>Game_SelectTarget</c> để các hệ thống khác xử lý việc chọn.
        /// </remarks>
        public void Selectobject()
        {
            if (UIManager.Instance.IsOpenUI) return;

            if (TargetController.Instance._targetNow == this)
            {
                InputController.Instance.isAuto = true;
                InputController.Instance.isAttack = true;
                InputController.Instance.isDoubleEnter = true;
                if (_enemyData._hpEnemy > 0)
                {
                    CharacterSkillSystem characterSkillSystem = GameController.Instance._mainCharacter._SkillSystem;
                    if (characterSkillSystem != null)
                    {

                        characterSkillSystem.UseSkill(GameController.Instance._mainCharacter._SkillSystem.idskill);
                    }
                  
                }
                else
                {
                    InputController.Instance.isAuto = false;
                }

              
            }
            GameEvent.Instance.Trigger<Character>(ListEventGame.Game_SelectTarget.ToString(), this);

        }


        protected override void Awake()
        {
            base.Awake();         
        }

        public override void DoUpdate()
        {
            base.DoUpdate();
        }
        /// <summary>
        /// Cập nhật thanh máu (health bar) của quái dựa trên dữ liệu máu hiện tại và tối đa.
        /// </summary>
        /// <remarks>
        /// - Gán giá trị tối đa của thanh máu bằng <c>_enemyData._maxHp</c>.
        /// - Gán giá trị hiện tại của thanh máu bằng <c>_enemyData._hpEnemy</c>.
        /// </remarks>
        private void SetHealth()
        {
            _healthBar.maxValue = _enemyData._maxHp;
            _healthBar.value = _enemyData._hpEnemy;
        }

        /// <summary>
        /// Xử lý khi quái vật nhận sát thương từ phía người chơi hoặc hệ thống.
        /// </summary>
        /// <param name="enemyTakeDamage">Thông tin sát thương bao gồm index, HP còn lại, số damage và trạng thái chí mạng.</param>
        /// <remarks>
        /// - Kiểm tra index quái trùng khớp mới xử lý.
        /// - Cập nhật máu hiện tại của quái.
        /// - Phát animation đỡ đòn (Enemy_block).
        /// - Cập nhật thanh máu qua <see cref="SetHealth"/>.
        /// - Hiển thị popup số damage nhận, màu vàng nếu chí mạng, đỏ nếu thường.
        /// - Kích hoạt sự kiện <c>ListEvent.UPdateOther</c> cho các hệ thống khác theo dõi.
        /// </remarks>
        public void TakeDame(EnemyTakeDamage enemyTakeDamage)
        {
            if (enemyTakeDamage == null) return;

            if (enemyTakeDamage._index == _enemyData._indexEnemy)
            {
                _enemyData._hpEnemy = enemyTakeDamage._hp;
                _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_block);

                GameEvent.Instance.Trigger(ListEvent.UPdateOther.ToString());
                SetHealth();

                var pp = PoolingContronller.Instance.Spawn(
                    PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()),
                    Vector2.zero
                );
                var ppx = pp.GetComponent<TextPopup>();
                ppx.SetPos(transform);
                if (enemyTakeDamage._damage > 0)
                {
                    if (enemyTakeDamage._iscrit)
                    {
                        ppx.Show($"-{enemyTakeDamage._damage}", ReadColor.Yellow);
                    }
                    else
                    {
                        ppx.Show($"-{enemyTakeDamage._damage}", ReadColor.Red);
                    }
                }
                else
                {
                    ppx.Show($"Hụt", ReadColor.DarkGray);
                }
                
            }
        }


        /// <summary>
        /// Khởi tạo toàn bộ dữ liệu và đăng ký các sự kiện cần thiết cho quái vật khi vừa spawn hoặc bắt đầu game.
        /// </summary>
        /// <remarks>
        /// - Thiết lập vị trí ban đầu cho quái.
        /// - Load dữ liệu hiển thị viên đạn từ file (nếu có).
        /// - Gọi <see cref="_enemyAnimation.OnLoad"/> để load animation từ Addressables.
        /// - Gọi <see cref="SetHealth"/> để cập nhật UI thanh máu.
        /// - Thiết lập chuyển động ban đầu qua <see cref="_enemyMove.OnsetMove"/>.
        /// - Đăng ký các sự kiện từ hệ thống: nhận sát thương, chết, hồi sinh, hồi máu, tấn công.
        /// </remarks>
        public override void Init()
        {
            base.Init();

            // Lấy thông tin vị trí và đạn nếu có từ dữ liệu load
            if (LoadData.GetEnemyBulletInfo(5, out var fireOffset, out var bulletId, out var pos))
            {
                _rec.localPosition = pos;
            }

            // Thiết lập vị trí ban đầu của quái
            transform.position = new Vector2(_enemyData._xEnemy, _enemyData._yEnemy);

            // Load animation từ Addressables
            _enemyAnimation.OnLoad();

            // Khởi tạo thanh máu
            SetHealth();
            _healthBar.gameObject.SetActive(false);
            // Bắt đầu xử lý di chuyển
            _enemyMove.OnsetMove();

            // Đăng ký sự kiện game
            GameEvent.Instance.Subscribe<EnemyTakeDamage>(EnemyEvent.EnemyTakeDamage.ToString(), TakeDame);
            GameEvent.Instance.Subscribe<int>(EnemyEvent.EnemyDead.ToString(), EnemyDead);
            GameEvent.Instance.Subscribe<EnemyRevive>(EnemyEvent.EnemyLive.ToString(), EnemyRevive);
            GameEvent.Instance.Subscribe<int, long>(EnemyEvent.EnemyHealth.ToString(), EnemyHeal);
            GameEvent.Instance.Subscribe<EnemyAttack>(EnemyEvent.EnemyAttack.ToString(), EnemyAttack);
            GameEvent.Instance.Subscribe<EnemyDontMove>(EnemyEvent.EnemyDontMove.ToString(), EnemyDontMove);
        }

        /// <summary>
        /// Xử lý sự kiện quái vật thực hiện hành động tấn công.
        /// </summary>
        /// <param name="enemyAttack">Thông tin chi tiết của hành động tấn công từ quái, bao gồm chỉ số sát thương và ID người chơi bị nhắm tới.</param>
        /// <remarks>
        /// Nếu ID quái trong `enemyAttack` trùng với quái hiện tại:
        /// <list type="bullet">
        ///   <item>Gán lại dữ liệu tấn công vào `_enemyAttack`.</item>
        ///   <item>Tìm người chơi mục tiêu bằng ID.</item>
        ///   <item>Nếu mục tiêu còn sống và ở trong tầm gần (<= 1 đơn vị cả X và Y):</item>
        ///     <description>- Phát hoạt ảnh <see cref="EnemyAnimationState.Enemy_attack1"/> và gây sát thương trực tiếp.</description>
        ///   <item>Nếu ở xa hơn: chỉ phát hoạt ảnh <see cref="EnemyAnimationState.Enemy_attack2"/> nhưng không gây sát thương.</item>
        /// </list>
        /// </remarks>
        private void EnemyAttack(EnemyAttack enemyAttack)
        {
            if (enemyAttack._index == _enemyData._indexEnemy)
            {
                _enemyAttack = enemyAttack;

                CharacterPlayer characterPlayer = GameController.Instance.FindPlayerInMap(enemyAttack._idplayer);
                _player = characterPlayer;

                if (characterPlayer != null)
                {
                    float cx = Mathf.Abs(transform.position.x - characterPlayer.transform.position.x);
                    float cy = Mathf.Abs(transform.position.y - characterPlayer.transform.position.y);

                    if (cx <= 1 && cy <= 1)
                    {
                        // Trong phạm vi đánh gần, gây sát thương
                        _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_attack1);
                        characterPlayer.TakeDamage(enemyAttack._dame, false);
                    }
                    else
                    {
                        // Ngoài tầm, chỉ chơi hoạt ảnh tấn công xa
                        _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_attack2);
                    }
                }
            }
        }

        /// <summary>
        /// Kích hoạt hoạt ảnh và logic bắn đạn của quái vật.
        /// </summary>
        /// <remarks>
        /// Phương thức này sẽ:
        /// <list type="bullet">
        ///   <item>Tìm người chơi mục tiêu bằng ID lưu trong <see cref="_enemyAttack"/>.</item>
        ///   <item>Spawn đạn từ pool tại vị trí phía trên quái một chút.</item>
        ///   <item>Khởi tạo viên đạn với thông tin mục tiêu, vị trí bắn, sát thương và trạng thái chí mạng.</item>
        /// </list>
        /// Được gọi bởi Spine event (case 5 trong <c>HandleSpineEvent</c>).
        /// </remarks>
        public void AttackAni()
        {
            CharacterPlayer characterPlayer = GameController.Instance.FindPlayerInMap(_enemyAttack._idplayer);

            var data = PoolingContronller.Instance.Spawn(
                PrefabManager.Instance.GetPrefab(KeyPrefab.BulletEnemy.ToString()),
                Vector2.zero
            );

            data.transform.position = new Vector2(transform.position.x, transform.position.y + 0.5f);

            BulletBase bulletBase = data.GetComponent<BulletBase>();
            if (bulletBase != null)
            {
                bulletBase.Init(characterPlayer, characterPlayer.transform.position, _enemyAttack._dame, false);
            }
        }

        /// <summary>
        /// Hồi sinh quái vật khi nhận được sự kiện từ server.
        /// </summary>
        /// <param name="enemyRevive">Thông tin hồi sinh bao gồm máu, cấp độ, vị trí và trạng thái boss.</param>
        /// <remarks>
        /// Cập nhật lại các dữ liệu từ gói tin `EnemyRevive`, gọi <see cref="SetHealth"/> để cập nhật thanh máu,
        /// đặt lại vị trí và kích hoạt lại GameObject.
        /// </remarks>
        private void EnemyRevive(EnemyRevive enemyRevive)
        {
            if (enemyRevive._index == _enemyData._indexEnemy)
            {
                _enemyData._hpEnemy = enemyRevive._hp;
                _enemyData._level = enemyRevive._level;
                _enemyData._isBoss = enemyRevive._isboss;
                SetHealth();
                gameObject.transform.position = new Vector2(_enemyData._xEnemy, _enemyData._yEnemy);
                gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// Xử lý khi quái vật chết.
        /// </summary>
        /// <param name="index">Index của quái vật đã chết.</param>
        /// <remarks>
        /// Nếu đây là mục tiêu đang bị chọn, bỏ chọn. Sau đó chạy hoạt ảnh chết.
        /// </remarks>
        private void EnemyDead(int index)
        {
            if (_enemyData._indexEnemy == index)
            {
                if (this == TargetController.Instance._targetNow)
                {
                    TargetController.Instance.TarGetNow(null);
                }
                _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_die);
                _healthBar.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Hồi máu cho quái vật.
        /// </summary>
        /// <param name="x">Index của quái vật.</param>
        /// <param name="hp">Số máu mới sau khi hồi.</param>
        /// <remarks>
        /// Chỉ cập nhật máu nếu đúng quái vật đang xử lý. Gọi lại <see cref="SetHealth"/> để cập nhật thanh máu.
        /// </remarks>
        public void EnemyHeal(int x, long hp)
        {
            if (_enemyData._indexEnemy == x)
            {
                _enemyData._hpEnemy = hp;
                SetHealth();
            }
        }
        private void EnemyDontMove(EnemyDontMove enemyDontMove)
        {
            if (_enemyData._indexEnemy == enemyDontMove._indexEnemy)
            {
                _enemyData._isDontMove = enemyDontMove._isDontMove;
            }
        }
        public void DestroyEvent()
        {
            GameEvent.Instance.Unsubscribe<EnemyTakeDamage>(EnemyEvent.EnemyTakeDamage.ToString(), TakeDame);
            GameEvent.Instance.Unsubscribe<int>(EnemyEvent.EnemyDead.ToString(), EnemyDead);
            GameEvent.Instance.Unsubscribe<EnemyRevive>(EnemyEvent.EnemyLive.ToString(), EnemyRevive);
            GameEvent.Instance.Unsubscribe<int, long>(EnemyEvent.EnemyHealth.ToString(), EnemyHeal);
            GameEvent.Instance.Unsubscribe<EnemyAttack>(EnemyEvent.EnemyAttack.ToString(), EnemyAttack);
            GameEvent.Instance.Unsubscribe<EnemyDontMove>(EnemyEvent.EnemyDontMove.ToString(), EnemyDontMove);
            _enemyAnimation.DestroyEvent();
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
            _healthBar.gameObject.SetActive(value);
        }

        protected override void OnMouseDown()
        {
            base.OnMouseDown();
            if (UIManager.Instance.IsOpenUI) return;
            Selectobject();
        }

        public override void DoFixedUpdate()
        {
            base.DoFixedUpdate();
        }

        public override float GetposX()
        {
            return base.GetposX();
        }

        public override float GetposY()
        {
            return base.GetposY();
        }
        #endregion

    }


}
public class EnemyTakeDamage
{
    public int _index;
    public long _hp;
    public float _damage;
    public bool _iscrit;   
}

public class EnemyRevive
{
    public int _index;
    public long _hp;
    public int _level;
    public bool _isboss;
}


public class EnemyAttack
{
    public int _index;
    public int _idplayer;
    public int _dame;
    public int _hpPlayer;
}

public class EnemyDontMove
{
    public int _indexEnemy;
    public bool _isDontMove;
    public int _status;
}
