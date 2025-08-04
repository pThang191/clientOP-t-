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
        [Header("PlayerMain")]
        [SerializeField] private TextMeshProUGUI _HP;
        [SerializeField] private TextMeshProUGUI _MP;
        [SerializeField] private TextMeshProUGUI _EXP;
        [SerializeField] private TextMeshProUGUI _lever;
        [SerializeField] private TextMeshProUGUI _namePlayer;
        [SerializeField] private Slider _sliderHP;
        [SerializeField] private Slider _sliderHP2;
        [SerializeField] private Slider _sliderMP;
        [SerializeField] private Slider _sliderEXP;
        [SerializeField] private Image _image_player;
        #endregion
        #region Tween
        [Header("Tween")]
        private Tween _TweenHP;
        private Tween _TweenHP2;
        private Tween _TweenMP;
        private Tween _TweenEXP;
        private Tween _TweenHpOther;
        public Button _OpenInventory;
        public Button _OpenInfoOther;
        #endregion
        #region Other
        [Header("other")]
        [SerializeField] private TextMeshProUGUI _nameOther;
        [SerializeField] private TextMeshProUGUI _HPOther;
        [SerializeField] private TextMeshProUGUI _levelOther;
        [SerializeField] private Slider _sliderOtherHP;
        [SerializeField] private Slider _sliderOtherMP;
        [SerializeField] private Image _imageOtherPlayer;
        [SerializeField] private Button _openChat;
        #endregion
        #region Skill
        [Header("SkillBar")]
        public GameObject _contentSkill;
        public SkillSlot _skillSlotpre;
        public List<SkillSlot> _skillSlots;
        public CanvasGroup _canvasGroupSkill;
        #endregion
        #region ItemUse
        [Header("ItemUse")]
        public CanvasGroup _canvasGroupOther;
        public Button _ButtonHP;
        public Button _ButtonMP;
        public TextMeshProUGUI _QuantityHP;
        public TextMeshProUGUI _QuantityMP;
        #endregion
        #region TextWorld
        [Header("TextWorld")]
        public RectTransform panelRect;
        public List<string> listTextWorld;
        public TextMeshProUGUI _textWorld;
        public RectTransform textRect;
        public float moveTime = 3f;
        public bool _isShowTextWorld;
        #endregion
        #region ItemTIme
        [Header("ItemTime")]
        private CultureInfo cultureVN = new CultureInfo("vi-VN");
        public ItemTime _itmeTimePre;
        public List<ItemTime> _listItemTime;
        public GameObject _ItemTimeParent;
        #endregion
        #region MenuButton
        [Header("MenuButton")]
        public RectTransform[] buttons;
        public Button _ChatArea;
        public Button arrowToggle;
        public Button _buttonInventory;
        public Button _buttonOption;
        public Button _buttonMessage;
        public Button _buttonClan;
        public Button _buttonRanking;
        public Button _buttonGift;
        public Button _buttonTopUp;
        public Button _buttonArea;
        public float moveDistance = 60f; // khoảng cách giữa các nút
        public float duration = 0.3f;
        private Tween currentTween;
        [SerializeField] private RectTransform togglerGroup;
        [SerializeField] private RectTransform shownPosition;       
        [SerializeField] private float tweenDuration = 0.3f;
        #endregion
        [SerializeField] private bool isShown = false;
        #region InitData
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
               
               // _buttonPK.GetComponentInChildren<TextMeshProUGUI>().text=GameData.Instance._DataMain.textPK;

                HideTogger();
                InitValue();
            }
            catch(Exception ex)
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
            _buttonMessage.onClick.AddListener(() => { UIManager.Instance.Get<UIMessage>(WindowType.UI_Message).OpenMe(); });
            _buttonClan.onClick.AddListener(() => {
                if (GameData.Instance._DataMain._roleInParty != -1)
                {
                    GameServer.gI().GetInfoPartyMe();
                }
                else
                {
                    GameServer.gI().SendParty(0);
                }
            });
         _buttonRanking.onClick.AddListener(() => {
             UIManager.Instance.Get<UIRanking>(WindowType.UI_Rankking).OpenMe();
         });
        _buttonGift.onClick.AddListener(() => { UIManager.Instance.Get<UIGift>(WindowType.UI_Gift).OpenMe(); });
         _buttonTopUp.onClick.AddListener(() => { });
         _buttonArea.onClick.AddListener(() => { GameServer.gI().CallZone(); });
        /* _buttonMe.onClick.AddListener(() =>
         {
             UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).OpenTab(1);
         });
         _buttonSkill.onClick.AddListener(() =>
         {
             UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).OpenTab(2);

         });
         _buttonInventory.onClick.AddListener(() =>
         {
             UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe).OpenTab(0);

         });
         _buttonArea.onClick.AddListener(() =>
         {
             GameServer.gI().CallZone();
         });
         _buttonChat.onClick.AddListener(() =>
         {
             UIManager.Instance.Get<UIMessage>(WindowType.UI_Message).OpenMe();
         });
         _buttonOption.onClick.AddListener(() =>
         {
             UIManager.Instance.Get<UIOption>(WindowType.UI_Option).OpenMe();
         });
         _buttonParty.onClick.AddListener(() =>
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
         _buttonPK.onClick.AddListener(() =>
         {
             GameServer.gI().ChangeTypePK(GameData.Instance._DataMain._typePK == -1 ? 1 : -1);

         });*/
    }
        #endregion
        #region Toggle
        public void ShowTogger()
        {
            if (togglerGroup == null) return;

            togglerGroup.gameObject.SetActive(true);
            currentTween?.Kill();
            currentTween = togglerGroup.DOAnchorPos(new Vector2(shownPosition.anchoredPosition.x, shownPosition.anchoredPosition.y), tweenDuration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                arrowToggle.gameObject.SetActive(false);
            });
           
        }

        public void HideTogger()
        {
            if (togglerGroup == null) return;

            currentTween?.Kill();
            currentTween = togglerGroup
                .DOAnchorPos(new Vector2(shownPosition.localPosition.x - 500, shownPosition.localPosition.y), tweenDuration)
                .SetEase(Ease.InCubic)
                .OnComplete(() => { 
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

        public void ShowMessage(string message)
        {
            _textWorld.text = message;
            textRect.anchoredPosition = new Vector2(panelRect.sizeDelta.x - textRect.sizeDelta.x / 2, 0);
            float targetX = -panelRect.sizeDelta.x / 2 + 20;
            float endTargetX = -panelRect.sizeDelta.x - textRect.sizeDelta.x / 2;
            textRect.DOAnchorPosX(targetX, moveTime / 2).SetEase(Ease.Linear).OnComplete(() =>
            {
                DOVirtual.DelayedCall(2f, () =>
                {
                    textRect.DOAnchorPosX(endTargetX, moveTime).SetEase(Ease.Linear).OnComplete(() =>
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
        public void SetCoolDownSkill(int id)
        {
            Skill skill = GameData.Instance._DataMain._Skills.FirstOrDefault(x => x._Id == id);
            if (skill != null)
            {
                foreach (var data in _skillSlots)
                {
                    if (data.idSkill == id)
                    {
                        data.SetCoolDown(skill._coolDown);
                    }
                }
            }
        }
        //UPdateValue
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
            _EXP.text = string.Format(cultureVN, "{0:F2}%", ((double)GameData.Instance._DataMain._expCurent / (double)GameData.Instance._DataMain._expToUp) * 100);
            _lever.text = GameData.Instance._DataMain._level.ToString();
            //GetSkillBar();
        }
       
        private void UpDatePlayer()
        {
            UpdateHP(GameData.Instance._DataMain._hp, GameData.Instance._DataMain._hpFull);
            UpdateMP(GameData.Instance._DataMain._mp, GameData.Instance._DataMain._mpFull);
            UpdateEXP(GameData.Instance._DataMain._expCurent, GameData.Instance._DataMain._expToUp);
            UpdateCurrency(GameData.Instance._DataMain._hp, GameData.Instance._DataMain._mp, GameData.Instance._DataMain._expCurent);
        }
        private void UpdateCurrency(long hp, long mp, long EXP)
        {
            AnimateTextNumber(_HP, hp);
            AnimateTextNumber(_MP, mp);
            _EXP.text = string.Format(cultureVN, "{0:F2}%", ((double)EXP / (double)GameData.Instance._DataMain._expToUp) * 100);
            _lever.text = GameData.Instance._DataMain._level.ToString();
        }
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
        private void UpdateMP(long mp, long maxMP)
        {
            _sliderMP.maxValue = maxMP;
            _TweenMP.Complete();
            _TweenMP = _sliderMP.DOValue(mp, 0.2f).OnComplete(() =>
            {
                _TweenMP.Kill();

            });
        }
        private void UpdateEXP(long mp, long maxMP)//updateHP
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

