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
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using TMPro;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.UI;
namespace CharacterScript.Enemy
{
    public class EnemyCharacter : Character,ISelect,IAttackable
    {     
        public MobData _enemyData;
        public CharacterPlayer _player;
        #region Component
        [Header("Component")]
        [SerializeField] public EnemyAnimation _enemyAnimation;
        [SerializeField] public EnemyMove _enemyMove;
        [ShowInInspector] private EnemyAttack _enemyAttack= new EnemyAttack();
        #endregion
        #region Gameobject
        [Header("Gameobject ")]
        [SerializeField] private GameObject vfxElite;
        [SerializeField] private GameObject vfxBoss;
        [SerializeField] private GameObject _arrow;
        [SerializeField] private Slider _healthBar;
        [SerializeField] private Image _iconElemen;
        #endregion
        #region Character method
        public void Attack(Character target)
        {
            
        }

        public void Selectobject()
        {
            if(UIManager.Instance.IsOpenUI)return;
            if (TargetController.Instance._targetNow == this)
            {
              
                InputController.Instance.isAuto = true;
                InputController.Instance.isAttack = true;
                InputController.Instance.isDoubleEnter = true;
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
        private void SetHealth()
        {
            _healthBar.maxValue=_enemyData._maxHp;
            _healthBar.value=_enemyData._hpEnemy;
        }
        public void TakeDame(EnemyTakeDamage enemyTakeDamage)
        {
            if (enemyTakeDamage == null) return;           
            if (enemyTakeDamage._index == _enemyData._indexEnemy)
            {              
                _enemyData._hpEnemy = enemyTakeDamage._hp;
                _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_block);
                GameEvent.Instance.Trigger(ListEvent.UPdateOther.ToString());
                SetHealth();
                var pp = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()), Vector2.zero);
                var ppx = pp.GetComponent<TextPopup>();
                ppx.SetPos(transform);
                if (enemyTakeDamage._iscrit)
                {
                    ppx.Show($"-{enemyTakeDamage._damage.ToString()}", ReadColor.Yellow);
                }
                else
                {
                    ppx.Show($"-{enemyTakeDamage._damage.ToString()}", ReadColor.Red);
                }
               
            }
        }
        private void LoadIconElement(int id)
        {
            if (id > 0)
            {
                _iconElemen.sprite = Resources.Load<Sprite>("Enemy/" + id);
                _iconElemen.gameObject.SetActive(true);
            }
            else
            {
                _iconElemen.gameObject.SetActive(false);
            }
        }
        public override void Init()
        {
            base.Init();
            transform.position = new Vector2(_enemyData._xEnemy, _enemyData._yEnemy);
            _enemyAnimation.OnLoad();
            LoadIconElement(_enemyData._chakra);
            SetHealth();
            _enemyMove.OnsetMove();
            GameEvent.Instance.Subscribe<EnemyTakeDamage>(EnemyEvent.EnemyTakeDamage.ToString(), TakeDame);
            GameEvent.Instance.Subscribe<int>(EnemyEvent.EnemyDead.ToString(), EnemyDead);
            GameEvent.Instance.Subscribe<EnemyRevive>(EnemyEvent.EnemyLive.ToString(), EnemyRevive);
            GameEvent.Instance.Subscribe<int,long>(EnemyEvent.EnemyHealth.ToString(), EnemyHeal);
            GameEvent.Instance.Subscribe<EnemyAttack>(EnemyEvent.EnemyAttack.ToString(), EnemyAttack);
        }
        private void EnemyAttack(EnemyAttack enemyAttack)
        {
            if (enemyAttack._index == _enemyData._indexEnemy)
            {
                _enemyAttack=enemyAttack;
                CharacterPlayer characterPlayer=GameController.Instance.FindPlayerInMap(enemyAttack._idplayer);
                _player=characterPlayer;
                if (characterPlayer != null)
                {
                    float cx=Mathf.Abs(transform.position.x-characterPlayer.gameObject.transform.position.x);
                    float cy=Mathf.Abs(transform.position.y-characterPlayer.gameObject.transform.position.y);
                    if (cx <= 1 && cy<=1)
                    {
                        _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_attack1);
                        characterPlayer.TakeDamage(enemyAttack._dame, false);

                    }
                    else
                    {
                        _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_attack2);
                        
                    }
                }
            }
        }
        public void AttackAni()
        {
            CharacterPlayer characterPlayer = GameController.Instance.FindPlayerInMap(_enemyAttack._idplayer);
            var data = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.BulletEnemy.ToString()), Vector2.zero);
            data.transform.position = new Vector2(transform.position.x, transform.position.y + 0.5f);
            BulletBase bulletBase = data.GetComponent<BulletBase>();
            if (bulletBase != null)
            {
                bulletBase.Init(characterPlayer, characterPlayer.gameObject.transform.position, _enemyAttack._dame, false);
            }
        }
        private void EnemyRevive(EnemyRevive enemyRevive)
        {
            if (enemyRevive._index == _enemyData._indexEnemy)
            {
                _enemyData._hpEnemy= enemyRevive._hp;
                _enemyData._level=enemyRevive._level;
                _enemyData._isBoss=enemyRevive._isboss;
                SetHealth() ;
                gameObject.transform.position = new Vector2(_enemyData._xEnemy, _enemyData._yEnemy);
                gameObject.SetActive(true);
            }
        }
        private void EnemyDead(int index)
        {
            if (_enemyData._indexEnemy == index)
            {
                if (this == TargetController.Instance._targetNow)
                {
                    TargetController.Instance.TarGetNow(null);
                }
                _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_die);
            }
        }
        public void EnemyHeal(int x, long hp)
        {
            if (_enemyData._indexEnemy == x)
            {
                _enemyData._hpEnemy = hp;
                SetHealth();
            }
        }
        public void DestroyEvent()
        {
            GameEvent.Instance.Unsubscribe<EnemyTakeDamage>(EnemyEvent.EnemyTakeDamage.ToString(), TakeDame);
            GameEvent.Instance.Unsubscribe<int>(EnemyEvent.EnemyDead.ToString(), EnemyDead);
            GameEvent.Instance.Unsubscribe<EnemyRevive>(EnemyEvent.EnemyLive.ToString(), EnemyRevive);
            GameEvent.Instance.Unsubscribe<int, long>(EnemyEvent.EnemyHealth.ToString(), EnemyHeal);
            GameEvent.Instance.Unsubscribe<EnemyAttack>(EnemyEvent.EnemyAttack.ToString(), EnemyAttack);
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
