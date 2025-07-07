using TMPro;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Text;
using System.Globalization;
using Data;
using System;
using Sirenix.OdinInspector;

namespace UIScripts.UIWindow
{
    /// <summary>
    /// UI hiển thị thông tin chi tiết nhân vật người chơi chính.
    /// Được dùng để render dữ liệu `CharData` thành chuỗi hiển thị.
    /// </summary>
    public class UIInfoPlayer : MonoBehaviour
    {
        #region UI Reference

        [Title("📊 Text Hiển Thị Thông Tin")]
        [LabelText("Text Output")]
        public TextMeshProUGUI TextInfo;

        #endregion

        #region Data

        [Title("🌐 Format Culture (VN)")]
        private readonly CultureInfo _vi = new CultureInfo("vi-VN");

        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo, đăng ký sự kiện khi dữ liệu nhân vật cập nhật.
        /// </summary>
        public void Init()
        {
            try
            {
                if (GameData.HasInstance)
                    UpdateInfo();

                GameEvent.Instance.Subscribe(ListEvent.UpdateInfoPlayer.ToString(), UpdateInfo);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo UIInfoPlayer:", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.UpdateInfoPlayer.ToString(), UpdateInfo);
        }

        protected void OnEnable() { }
        protected void OnDisable() { }

        #endregion

        #region UI Control

        // Do thiết kế UI này chỉ đơn thuần là renderer, nên các phương thức Open/Close giữ nguyên
        public void Open() { }
        public void OpenMe() { }
        public void Close() => gameObject.SetActive(false);
        public void CloseMe() { }
        public void OnPointerClick(PointerEventData pointerEventData) { }

        #endregion

        #region Info Update

        /// <summary>
        /// Cập nhật dữ liệu hiển thị từ GameData hiện tại.
        /// </summary>
        [Button("🔄 Update Info (Editor Test)")]
        public void UpdateInfo()
        {
            TextInfo.text = $"<color={ReadColor.Gold}>{ShowInfo(GameData.Instance._DataMain)}</color>";
        }

        /// <summary>
        /// Hiển thị tên vũ khí theo class nhân vật.
        /// </summary>
        private string GetWeaponName(int classId) => classId switch
        {
            0 => "Kiếm",
            1 => "Phi Tiêu",
            2 => "Kunai",
            3 => "Quạt",
            _ => "Không rõ"
        };

        /// <summary>
        /// Hiển thị hệ nguyên tố có màu.
        /// </summary>
        private string GetElementNameColored(int element) => element switch
        {
            1 => "<color=#FF5500>Hỏa</color>",
            2 => "<color=#3399FF>Thủy</color>",
            3 => "<color=#00FFCC>Phong</color>",
            _ => "Không có hệ"
        };

        /// <summary>
        /// Tạo chuỗi thông tin chi tiết của nhân vật từ dữ liệu `CharData`.
        /// </summary>
        public StringBuilder ShowInfo(CharData charData)
        {
            StringBuilder sb = new StringBuilder();

            void Line(string label, object value) => sb.AppendLine($"    • {label}: {value}");

            Line("Tên", charData._namePlayer);
            Line("Trình Độ", charData._level);
            Line("Hệ", GetElementNameColored(charData._element));
            Line("HP", $"{charData._hp:N0} / {charData._hpFull:N0}");
            Line("MP", $"{charData._mp:N0} / {charData._mpFull:N0}");
            Line("EXP", $"{charData._expCurent:N0} / {charData._expToUp:N0}");
            Line("Tấn Công", charData._damageFull.ToString("N0", _vi));
            Line("Thủ", charData._defFull.ToString("N0", _vi));
            Line("Né Đòn", charData._dodge.ToString("N0", _vi));
            Line("Chí mạng", $"{charData._critFull} %");
            Line("Tốc độ", charData._Speed);
            Line("Vũ khí", GetWeaponName(charData._class));
            Line("Giới tính", charData._gender == 0 ? "Nam" : "Nữ");
            Line("PK", charData._pk);
            Line("Type PK", charData._typePK);
            Line("HP gốc", charData._originHP.ToString("N0", _vi));
            Line("MP gốc", charData._originMP.ToString("N0", _vi));
            Line("Thủ gốc", charData._originDef.ToString("N0", _vi));
            Line("Chí mạng gốc", $"{charData._originCrit} %");
            Line("Sức Đánh Gốc", charData._originDamege.ToString("N0", _vi));
            Line("Nội công", charData._InternalForce.ToString("N0", _vi));
            Line("Chính xác", charData._Precision.ToString("N0", _vi));
            Line("Xuyên Giáp", charData._XuyenGiap.ToString("N0", _vi));
            Line("Kháng Hỏa", charData._KhangHoa);
            Line("Kháng Băng", charData._KhangBang);
            Line("Kháng Gió", charData._KhangGio);

            sb.AppendLine("• • • Điểm Hokage:");
            Line("Vũ Khí", charData._pointHokageVukhi);
            Line("Nón", charData._pointHokageNon);
            Line("Áo", charData._pointHokageAo);
            Line("Quần", charData._pointHokageQuan);
            Line("Giày", charData._pointHokageGiay);
            Line("Găng", charData._pointHokageGang);
            Line("Liên", charData._pointHokageLien);
            Line("Nhẫn", charData._pointHokageNhan);
            Line("Ngọc Bội", charData._pointHokageNgocBoi);
            Line("Phù", charData._pointHokagePhu);

            return sb;
        }

        #endregion
    }
}
