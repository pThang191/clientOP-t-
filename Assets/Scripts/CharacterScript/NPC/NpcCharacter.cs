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
        [ShowInInspector, ReadOnly] public NpcData _npcData;
        [SerializeField] private NpcAnimation _npcAnimation;
        [SerializeField] private TextMeshProUGUI _namePlayer;
        [SerializeField] private GameObject _arrow;
        [SerializeField]private BoxCollider2D _BoxCollider2D;
        [SerializeField] private RectTransform _rec;
        #region Character
        public void Attack(Character target)
        {

        }
     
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
        public override void Init()
        {
            base.Init();
            if (_npcAnimation == null) { _npcAnimation = GetComponentInChildren<NpcAnimation>(); }
            if (LoadData.GetNpcPosition(_npcData._npcId, out Vector2 npcPos))
            {
                _rec.anchoredPosition = npcPos;
            }
                _npcAnimation.OnLoad();
            transform.position = Vector3.zero;
            transform.position = new Vector2(_npcData._x, _npcData._y);
            transform.position = new Vector3(transform.position.x + 0.1f, transform.position.y, transform.position.z);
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

