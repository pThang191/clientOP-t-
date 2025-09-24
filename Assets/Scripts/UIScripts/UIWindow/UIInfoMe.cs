using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// UI hiển thị toàn bộ thông tin nhân vật người chơi.
    /// Gồm nhiều tab: Trang bị, Túi đồ, Thông tin chỉ số, Tiềm năng...
    /// </summary>
    public class UIInfoMe : UIBase
    {
        #region UI References

        [Title("🔗 Sub UI Modules")]
        [LabelText("UI Trang Bị")]
        public UIEquipment UIEquipment;

        [LabelText("UI Túi Đồ")]
        public UIInventory UIInventory;

        [LabelText("UI Thông Tin Nhân Vật")]
        public UIInfoPlayer uIInfoPlayer;

        [LabelText("UI Tiềm Năng")]
        public UIPotential UIPotential;
        [LabelText("UI Skill")]
        public UISkill UISkill;
        public RectTransform backGround;
       
        [Title("🖼️ Tab Panel Controls")]
        [LabelText("Danh sách panel theo từng tab")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        [SerializeField] private List<RectTransform> rectTransforms;

        [LabelText("Danh sách button chuyển tab")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        [SerializeField] private List<Button> buttons;

        [LabelText("Danh sách hình ảnh hiển thị trạng thái tab")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        [SerializeField] private List<Image> images;

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Hàm khởi tạo toàn bộ UI con khi UIInfoMe được mở.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();

                UIEquipment.Init();
                UIInventory.Init();
                uIInfoPlayer.Init();
                UIPotential.Init();
                UISkill.Init();
                for (int i = 0; i < buttons.Count; i++)
                {
                    int index = i;
                    buttons[i].onClick.RemoveAllListeners();
                    buttons[i].onClick.AddListener(() => OpenTab(index));
                }
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi khởi tạo {WindowType}:", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();
        protected override void OnDestroy() => base.OnDestroy();

        #endregion

        #region UIBase Overrides

        public override void Open() {

            base.Open();
            UIInventory.SetLayout();
            backGround.localScale = Vector3.one * 0.1f;          
            backGround.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
          
        } 
        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();

        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        #endregion

        #region Tab Switching

        /// <summary>
        /// Mở tab theo ID (index), chỉ hiển thị duy nhất 1 panel active.
        /// </summary>
        /// <param name="id">Chỉ số tab (0-based index)</param>
        [Button("OpenTab Test (Editor Only)")]
        public void OpenTab(int id)
        {
            for (int i = 0; i < rectTransforms.Count; i++)
            {
                bool isActive = (i == id);
                rectTransforms[i].gameObject.SetActive(isActive);
                images[i].color = isActive ? Color.green : Color.white;
            }

            OpenMe();
        }

        #endregion
    }
}
