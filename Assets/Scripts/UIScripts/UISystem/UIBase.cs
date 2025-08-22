using Cysharp.Threading.Tasks;
using System.Text;
using UIScripts.Items;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace UIScripts.SystemUI
{
    /// <summary>
    /// Nhóm chính phân loại UI.
    /// </summary>
    public enum UIKey
    {
        HUD,       // UI hiển thị trên màn hình (ví dụ: HP, Minimap)
        Window,    // UI dạng cửa sổ chính
        Popup      // UI dạng popup ngắn hạn
    }

    /// <summary>
    /// Danh sách loại UI cụ thể trong game.
    /// </summary>
    public enum WindowType
    {
        UI_PlayerHUD, UI_ActionHUD, UI_SkillHUD, UI_ChatHUD,
        UI_PopupNPC, UI_Message, UI_Loading,
        UI_Input, UI_Party, UI_Confirm, UI_ShowItem, UI_Upgrade,
        UI_Noti, UI_Shop, UI_PlayerDie, UI_Friend,
        UI_Mission, UI_Area, UI_Option, UI_MenuMe,UI_Clan,
        UI_InfoOther,UI_Pet,UI_TailedBeast, UI_TradeItem, UI_VFX,UI_WorldChat,
        UI_Gift,UI_Rankking,UI_SelectOther, UI_AuctionHouse
    }

    /// <summary>
    /// Lớp cha quản lý tất cả các UI trong game.
    /// Tất cả UI cụ thể đều kế thừa từ đây.
    /// </summary>
    public abstract class UIBase : MonoBehaviour, IPointerClickHandler
    {
        #region Inspector Variables

        [Title("⚙️ UI Config")]
        [LabelText("UI Group Key")]
        [EnumToggleButtons]
        public UIKey Key;

        [LabelText("Window Type")]
        [EnumToggleButtons]
        public WindowType WindowType;

        [Title("🔒 Status Control")]
        [ReadOnly]
        [LabelText("Is Open (Active)")]
        [ShowInInspector]
        public bool isOpen;
       
        [LabelText("Is Hide (Overlay Hidden)")]
        [ShowInInspector]
        public bool isHide;

        [LabelText("Never Hide (Always Active)")]
        [ToggleLeft]
        public bool isNeverHide;

        [Title("🎯 Canvas Control")]
        [LabelText("Canvas Group")]
        [InlineEditor(InlineEditorObjectFieldModes.CompletelyHidden)]
        public CanvasGroup _canvasGroup;

        #endregion

        #region Init

        /// <summary>
        /// Khởi tạo UI (gọi khi UI được sinh ra lần đầu từ prefab).
        /// </summary>
        [Button("Init (Editor)")]
        public virtual void Init()
        {
            MainLog.Log($"✅ Khởi tạo thành công 'UIKey': [{Key}]", $"WindowType: {WindowType}", ReadColor.Turquoise);

            if (!isNeverHide)
            {
                gameObject.SetActive(false);
                isOpen = false;
            }
            else
            {
                isOpen = true;
            }
        }

        #endregion

        #region UI Open / Close

        /// <summary>
        /// Mở UI ngay lập tức.
        /// </summary>
        [Button("Open (Force Active)")]
        public virtual void Open()
        {
            gameObject.SetActive(true);
            isOpen = true;
        }

        /// <summary>
        /// Mở UI thông qua UIManager đảm bảo luồng đóng mở hợp lệ.
        /// </summary>
        public virtual void OpenMe()
        {
            if (!gameObject.activeInHierarchy)
            {             
                UIManager.Instance.Open(WindowType);
            }
        }

        /// <summary>
        /// Đóng UI (ẩn nhưng không huỷ đối tượng).
        /// </summary>
        [Button("Close (Disable Visible)")]
        public virtual void Close()
        {
            isOpen = false;
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Đóng UI thông qua UIManager.
        /// </summary>
        public virtual void CloseMe()
        {         
            UIManager.Instance.Close(WindowType);
        }

        #endregion

        #region Pointer Click Handle

        /// <summary>
        /// Xử lý click lên nền UI (nếu cần đóng popup khi click bên ngoài nội dung).
        /// </summary>
        public virtual void OnPointerClick(PointerEventData pointerEventData)
        {
            if (pointerEventData.pointerCurrentRaycast.gameObject == this.gameObject && isHide && !isNeverHide)
            {
                CloseMe();
            }
        }

        #endregion

        #region Info Binding

        /// <summary>
        /// Hiển thị thông tin item vào UI (override lại ở từng UI cụ thể).
        /// </summary>
        public virtual void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            // Override ở từng UI con.
        }

        #endregion

        #region Extra Virtual Hooks

        protected virtual void OnEnable() { }
        protected virtual void OnDisable() { }
        protected virtual void OnDestroy() { }

        /// <summary>
        /// Hàm thiết lập UI target theo vị trí đối tượng khác.
        /// Ví dụ dùng để set tooltip bám theo object.
        /// </summary>
        public virtual void SetUITarget() { }

        #endregion
    }
}
