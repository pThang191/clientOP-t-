using Data;
using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// UI hiển thị thông tin người chơi khác (xem profile người khác).
    /// Cho phép xem các chỉ số cơ bản, trang bị, mô tả item chi tiết.
    /// </summary>
    public class UIInfoOther : UIBase
    {
        #region UI References

        [Title("📊 Thông Tin Hiển Thị")]
        [LabelText("Thông tin nhân vật")]
        public TextMeshProUGUI _textInfo;           
        [LabelText("Danh sách các slot trang bị")]
        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<ItemSlot> _listItemEquipment;
        public Transform backGround;
        #endregion



        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI và đăng ký sự kiện lắng nghe dữ liệu từ server.
        /// </summary>
        public override void Init()
        {
            try
            {
                base.Init();

                // Đăng ký lắng nghe sự kiện khi có dữ liệu nhân vật khác gửi về
                GameEvent.Instance.Subscribe<CharData>(ListEvent.GetInforOther.ToString(), LoadInfoPlayer);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi khởi tạo {WindowType}:", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<CharData>(ListEvent.GetInforOther.ToString(), LoadInfoPlayer);
        }

        #endregion

        #region UIBase Overrides

        public override void Open()
        {
                        base.Open();
            backGround.localScale = Vector3.one * 0.1f;
            backGround.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
        public override void OpenMe() => base.OpenMe();

        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        /// <summary>
        /// Override hiển thị thông tin item khi click vào item khác.
        /// </summary>
        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);

            
        }

        #endregion

        #region Logic

        /// <summary>
        /// Nhận dữ liệu từ server và load toàn bộ thông tin nhân vật khác.
        /// </summary>
        public void LoadInfoPlayer(CharData charData)
        {
            UIInfoMe uIInfoPlayer = UIManager.Instance.Get<UIInfoMe>(WindowType.UI_MenuMe);
            if (uIInfoPlayer != null)
            {
                StringBuilder sb = new StringBuilder();
                sb = uIInfoPlayer.uIInfoPlayer.ShowInfo(charData);
                _textInfo.text = sb.ToString();
                uIInfoPlayer.UIEquipment.LoadItemBody(charData, _listItemEquipment);
            }
            

           

            OpenMe();
        }

        #endregion
    }
}
