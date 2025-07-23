using System;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// Giao diện tuỳ chọn trong game.
    /// Bao gồm chức năng Đăng Xuất và Thoát Game.
    /// </summary>
    public class UIOption : UIBase
    {
        #region UI References

        [Title("Buttons"), Required]
        [Tooltip("Nút đăng xuất, load lại scene đăng nhập.")]
        public Button _LogOut;

        [Required, Tooltip("Nút thoát ứng dụng.")]
        public Button _Quit;

        #endregion

        #region Init / Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI, gán các sự kiện cho nút.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();

                _LogOut.onClick.AddListener(() =>
                {
                    GameController.Instance.ActiveDisConncet();
                    
                });

                _Quit.onClick.AddListener(() =>
                {
                    Application.Quit(); // Thoát ứng dụng
                });
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnDestroy() => base.OnDestroy();
        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        #endregion

        #region UIBase Overrides

        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();

        /// <summary>
        /// Đóng UI tuỳ chọn.
        /// </summary>
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        #endregion
    }
}
