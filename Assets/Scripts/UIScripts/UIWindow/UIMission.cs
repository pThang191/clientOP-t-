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

        public TextMeshProUGUI _title;
        public TextMeshProUGUI _middle;
        public TextMeshProUGUI _des;
        public PanelTask _taskMain;
        public Button _ButtonTaskMain;

        #endregion

        #region Init

        public override void Init()
        {
            try
            {
                base.Init();

                _taskMain._task = GameData.Instance._DataMain._taskMaint;
                _taskMain._title.text = _taskMain._task._names;

                Set(_taskMain._task);

                _ButtonTaskMain.onClick.AddListener(() =>
                {
                    Set(_taskMain._task);
                });
            }
            catch(Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:{WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
           
        }

        #endregion

        #region Set Task Info

        public void Set(Task task)
        {
            // Title
            _title.text = $"<size=50>{task._names}</size>";

            // Middle - sub tasks
            var sbMiddle = new StringBuilder();
            sbMiddle.AppendLine();

            for (int i = 0; i < task._subNames.Length; i++)
            {
                if (i > task._index) continue;

                string progressText = task._counts[i] != -1 ? $" ({task._counts[i]}/{task._counts[i]})" : "";
                string lineText = $"- {task._subNames[i]}{progressText}";

                if (i == task._count)
                {
                    sbMiddle.AppendLine($"<color={ReadColor.Green}>{lineText}</color>");
                    UIManager.Instance.Get<UIChatHUD>(WindowType.UI_ChatHUD)._textMissionCurrent.text = sbMiddle.ToString();
                    continue;
                }
                else
                {
                    sbMiddle.AppendLine($"<color={ReadColor.PastelBlue}>{lineText}</color>");
                }
            }

            sbMiddle.AppendLine("...");
            _middle.text = sbMiddle.ToString();

            // Description
            _des.text = AddLineBreakAfterPeriod(task._details);
        }

        #endregion

        #region Utils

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
