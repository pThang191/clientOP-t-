using System;
using System.Text;
using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIHUD;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIWindow
{
    public class UIMission : UIBase
    {
        #region UI References

        /// <summary>
        /// Tiêu đề chính hiển thị trong giao diện.
        /// </summary>
        public TextMeshProUGUI _title;

        /// <summary>
        /// Phần nội dung trung tâm, có thể là thông tin phụ hoặc trạng thái.
        /// </summary>
        public TextMeshProUGUI _middle;

        /// <summary>
        /// Phần mô tả chi tiết cho nhiệm vụ hoặc nội dung hiện tại.
        /// </summary>
        public TextMeshProUGUI _des;

        /// <summary>
        /// Panel hiển thị nhiệm vụ chính (nhiệm vụ quan trọng nhất hiện tại).
        /// </summary>
        public PanelTask _taskMain;

        /// <summary>
        /// Nút tương tác để nhận, hoàn thành hoặc xem chi tiết nhiệm vụ chính.
        /// </summary>
        public Button _ButtonTaskMain;


        #endregion

        #region Init

        /// <summary>
        /// Khởi tạo giao diện nhiệm vụ chính.
        /// Gán dữ liệu nhiệm vụ từ hệ thống vào panel hiển thị, cập nhật tiêu đề,
        /// và thiết lập sự kiện khi nhấn nút xem chi tiết nhiệm vụ.
        /// </summary>
        public override void Init()
        {
            try
            {
                // Gọi hàm Init của lớp cha
                base.Init();

                // Gán nhiệm vụ chính từ dữ liệu người chơi
                _taskMain._task = GameData.Instance._DataMain._taskMaint;

                // Cập nhật tiêu đề hiển thị tên nhiệm vụ
                _taskMain._title.text = _taskMain._task._names;

                // Hiển thị nội dung nhiệm vụ chính
                Set(_taskMain._task);

                // Gán sự kiện nhấn nút để cập nhật lại nội dung nhiệm vụ
                _ButtonTaskMain.onClick.AddListener(() =>
                {
                    Set(_taskMain._task);
                });
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết nếu có lỗi xảy ra trong quá trình khởi tạo
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }


        #endregion

        #region Set Task Info

        /// <summary>
        /// Cập nhật giao diện hiển thị nội dung nhiệm vụ: tiêu đề, các bước nhỏ, mô tả.
        /// Đồng thời cập nhật nội dung nhiệm vụ hiện tại lên khung chat HUD.
        /// </summary>
        /// <param name="task">Đối tượng <see cref="Task"/> chứa thông tin nhiệm vụ cần hiển thị.</param>
        public void Set(Task task)
        {
            // Cập nhật tiêu đề nhiệm vụ
            _title.text = $"<size=50>{task._names}</size>";

            // Xử lý và hiển thị danh sách các bước nhỏ của nhiệm vụ
            var sbMiddle = new StringBuilder();
            sbMiddle.AppendLine();

            for (int i = 0; i < task._subNames.Length; i++)
            {
                if (i > task._index) continue; // Bỏ qua những bước chưa đến lượt thực hiện

                string progressText = task._counts[i] != -1 ? $" ({task._counts[i]}/{task._counts[i]})" : "";
                string lineText = $"- {task._subNames[i]}{progressText}";

                if (i == task._count) // Bước hiện tại
                {
                    sbMiddle.AppendLine($"<color={ReadColor.Green}>{lineText}</color>");

                    // Cập nhật nội dung nhiệm vụ hiện tại lên UI Chat HUD
                    UIManager.Instance.Get<UIChatHUD>(WindowType.UI_ChatHUD)._textMissionCurrent.text = sbMiddle.ToString();
                    continue;
                }
                else // Các bước đã hoàn thành
                {
                    sbMiddle.AppendLine($"<color={ReadColor.PastelBlue}>{lineText}</color>");
                }
            }

            sbMiddle.AppendLine("...");
            _middle.text = sbMiddle.ToString();

            // Cập nhật mô tả chi tiết nhiệm vụ
            _des.text = AddLineBreakAfterPeriod(task._details);
        }


        #endregion

        #region Utils

        /// <summary>
        /// Chèn xuống dòng sau mỗi dấu chấm (.) trong chuỗi văn bản.
        /// Mỗi câu sẽ bắt đầu bằng dấu gạch đầu dòng để dễ đọc hơn.
        /// </summary>
        /// <param name="input">Chuỗi văn bản đầu vào cần xử lý định dạng.</param>
        /// <returns>
        /// Chuỗi đã được xử lý, mỗi câu được đặt trên một dòng riêng,
        /// bắt đầu bằng dấu “- ” và kết thúc bằng dấu chấm.
        /// </returns>
        private string AddLineBreakAfterPeriod(string input)
        {
            var sb = new StringBuilder();
            sb.AppendLine();

            string[] parts = input.Split('.');
            foreach (var part in parts)
            {
                string trimmed = part.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    sb.Append("- ").Append(trimmed).Append('.').AppendLine();
                }
            }

            return sb.ToString();
        }


        #endregion

        #region Overrides

        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);
        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }
        public override void CloseMe() => base.CloseMe();
        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();
        protected override void OnDestroy() => base.OnDestroy();

        #endregion
    }
}
