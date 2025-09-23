using System;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using CharacterScript.Player;
using CharacterScript.NPC;
using CharacterScript.Enemy;

namespace UIScripts.UIHUD
{
    /// <summary>
    /// Giao diện HUD chính hiển thị Joystick và xử lý tương tác người dùng trong màn hình chính.
    /// </summary>
    public class UIActionHUD : UIBase
    {
        [Title("Joystick Settings", "Tham chiếu Joystick hiển thị trên HUD", titleAlignment: TitleAlignments.Centered)]
        [Required, Tooltip("Joystick điều khiển di chuyển nhân vật.")]
        public Joystick Joystick;
        public Button _attack;
        public Button _changeTarget;
        public Button  _Jump;
        public CharacterSkillSystem CharacterSkillSystem;
        public CharacterMovement characterMovement;
        private void Update()
        {
            if (CharacterSkillSystem == null)
            {
                if (GameController.Instance._mainCharacter != null)
                {
                    CharacterSkillSystem = GameController.Instance._mainCharacter.GetComponentInChildren<CharacterSkillSystem>();
                }
            }
            if (characterMovement == null)
            {
                if (GameController.Instance._mainCharacter != null)
                {
                    characterMovement = GameController.Instance._mainCharacter.GetComponentInChildren<CharacterMovement>();
                }
            }
        }
        /// <summary>
        /// Gọi khi UI bị đóng (ẩn đi), không huỷ GameObject.
        /// </summary>
        public override void Close()
        {
            base.Close();
        }

        /// <summary>
        /// Gọi khi muốn đóng UI và thực hiện xử lý cleanup riêng (nếu có).
        /// </summary>
        public override void CloseMe()
        {
            base.CloseMe();
        }

        /// <summary>
        /// Hàm khởi tạo UI, đồng bộ Joystick với hệ thống InputController.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();
                _attack.onClick.AddListener(() =>
                {
                    switch (TargetController.Instance._targetNow)
                    {
                        case NpcCharacter or EnemyCharacter:
                            InputController.Instance.isAuto=true;
                            InputController.Instance.isAttack=true;
                            InputController.Instance.isDoubleEnter=true;
                            break;
                    }
                   /* if (CharacterSkillSystem != null)
                    {
                        CharacterSkillSystem.UseSkill(CharacterSkillSystem.idskill);
                    }  */ 
                });
                _changeTarget.onClick.AddListener(() =>
                {
                    TargetController.Instance.TarGetNow(TargetController.Instance.FindTargetInMap());
                });
               /* _Jump.onClick.AddListener(() =>
                {
                    InputController.Instance.SetMove(5);
                    characterMovement.MoveInputKey();
                });*/
                InputController.Instance.Joystick = Joystick;
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        /// <summary>
        /// Sự kiện khi người dùng click lên HUD.
        /// </summary>
        /// <param name="pointerEventData">Dữ liệu sự kiện con trỏ.</param>
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        /// <summary>
        /// Gọi khi mở UI (hiển thị trên màn hình).
        /// </summary>
        public override void Open()
        {
            base.Open();
        }

        /// <summary>
        /// Gọi khi muốn mở UI theo logic riêng biệt.
        /// </summary>
        public override void OpenMe()
        {
            base.OpenMe();
        }

        /// <summary>
        /// Gán target (mục tiêu) cho UI nếu cần.
        /// </summary>
        public override void SetUITarget()
        {
            base.SetUITarget();
        }

        ///// <summary>
        ///// Hiển thị thông tin vật phẩm hoặc kỹ năng được chọn.
        ///// </summary>
        ///// <param name="sb">StringBuilder để xây dựng mô tả.</param>
        ///// <param name="item">Item được chọn.</param>
        ///// <param name="skill">Kỹ năng (nếu có).</param>
        ///// <param name="itemSlot">Slot chứa item (nếu có).</param>
        //public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        //{
        //    base.ShowInfoItem(sb, item, skill, itemSlot);
        //}

        /// <summary>
        /// Gọi khi GameObject bị huỷ. Dọn dẹp tài nguyên liên quan nếu cần.
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        /// <summary>
        /// Gọi khi UI bị disable (ẩn đi hoặc tạm thời không hoạt động).
        /// </summary>
        protected override void OnDisable()
        {
            base.OnDisable();
        }

        /// <summary>
        /// Gọi khi UI được enable (hiển thị hoặc kích hoạt lại).
        /// </summary>
        protected override void OnEnable()
        {
            base.OnEnable();
        }
    }
}
