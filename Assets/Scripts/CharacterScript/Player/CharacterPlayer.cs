using CharacterScript.Base;
using CharacterScript.Interface;
using Cysharp.Threading.Tasks;
using Data;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.ComponentModel;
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
        public CharData _CharData=new CharData();
        [InfoBox("Đây là script DI chuyển Player")] public CharacterMovement _Movment;
        public CharacterAnimation _Animation;
        public CharacterSkillSystem _SkillSystem;
        public CharacterActionSkill _ActionSkill;
        #endregion 
        #region BoolValue
        [Header("BoolValue")]
        public bool _isMain,_isAuto,_isBoss;
        #endregion
        #region Gameobject
        public Canvas _Canvas;
        [SerializeField]private GameObject _arrow;
        [SerializeField]private Button _Select;
        [SerializeField]private TextMeshProUGUI _name;
        public TextMeshProUGUI popupText;
        public float displayDuration = 3f;
        public RectTransform popup;
        public RectTransform backgroundpopup;
        private CancellationTokenSource cts;
        #endregion

        protected override void Awake()
        {
            base.Awake();
            popup.gameObject.SetActive(false);
        }
        public void ShowText(string text)
        {
            popupText.text = text;         
            popup.gameObject.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(popupText.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(backgroundpopup);
            LayoutRebuilder.ForceRebuildLayoutImmediate(popup);
            cts?.Cancel();
            cts = new CancellationTokenSource();

            HideLaterAsync(cts.Token).Forget();
        }

        private async UniTaskVoid HideLaterAsync(CancellationToken token)
        {
            try
            {
                await UniTask.Delay((int)(displayDuration * 1000), cancellationToken: token);
                popup.gameObject.SetActive(false);
            }
            catch
            {
                
                
            }
        }
        public override void DoFixedUpdate()
        {
            base.DoFixedUpdate();
        }
        public override void DoUpdate()
        {
            base.DoUpdate();
            _Movment.DoUpdate();
           
            int sorting = Mathf.RoundToInt(-transform.position.y * 100);
            if (_Animation.GetSorting() != sorting)
            {
                _Animation.ChangeSorting(sorting);
                _Canvas.sortingOrder = sorting;
            }

        }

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
                if (TargetController.Instance._targetNow!=null && TargetController.Instance._targetNow is CharacterPlayer)
                {
                    CharacterPlayer characterPlayer= TargetController.Instance._targetNow as CharacterPlayer;
                    uIManager.idplayer= characterPlayer._CharData._playerId;
                }
                uIManager.OpenMe();
                _Select.gameObject.SetActive(false);
            });
        }
        public void SetBoxActive(bool value)
        {
           
            BoxCollider[] colliders = GetComponents<BoxCollider>();

            foreach (BoxCollider col in colliders)
            {
                col.enabled = value;
            }
        }

        public void SetBoxMain(bool value)
        {
            BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();

            colliders[1].enabled = value;
        }

        public void Onload()
        {
            
        }
        public void LeaveMap()
        {
            GameData.Instance._CharacterInMap.Remove(_CharData);
            GameController.Instance._characterPlayers.Remove(this);
            PoolingContronller.Instance.Despawn(gameObject);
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
        public void SetNameColor( string color)
        {
            _name.color= ReadColor.FromHex(color);   
        }
        public void ActiveArow(bool value)
        {
            _arrow.SetActive(value);
            _Select.gameObject.SetActive(value);
        }

        protected override void OnMouseDown()
        {
            if (UIManager.Instance.IsOpenUI) return;
            Selectobject();
        }
        public void Attack(Character target)
        {

        }

        public void Selectobject()
        {
            if (!_isMain&& !UIManager.Instance.IsOpenUI)
            {
                GameEvent.Instance.Trigger<Character>(ListEventGame.Game_SelectTarget.ToString(), this);

            }
        }
        private void PlayerDie(int id)
        {
            if (id == _CharData._playerId)
            {
                _Animation.PlayAnimation(PlayerAnimationState.PlayerDie);
                if (_isMain)
                {
                    _Movment.rb.bodyType = RigidbodyType2D.Static;
                    _Movment.jumpPosition=transform.position;
                }
            }
        }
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
        public void TakeDamage(float damage, bool isCrit)
        {
            if (damage <= 0) return;
            var pp = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()), Vector2.zero);
            var ppx= pp.GetComponent<TextPopup>();
            ppx.SetPos(transform);
            if (isCrit)
            {
                ppx.Show($"-{damage.ToString()}", ReadColor.Yellow);
            }
            else
            {
                ppx.Show($"-{damage.ToString()}", ReadColor.Red);
            }
        }
        public void PlusExp(long exp)
        {
            var pp = PoolingContronller.Instance.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.TextPopUp.ToString()), Vector2.zero);
            var ppx = pp.GetComponent<TextPopup>();
            ppx.SetPos(transform);
            ppx.Show($"+{exp.ToString()} exp", ReadColor.Green);
        }

       
    }

    public class PlayerTakeDame
    {

    }
}

