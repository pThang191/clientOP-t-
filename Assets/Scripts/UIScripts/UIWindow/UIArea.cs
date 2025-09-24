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


namespace UIScripts.UIWindow
{
    /// <summary>
    /// Giao diện chọn khu vực di chuyển trong bản đồ.
    /// Hiển thị danh sách ZoneArea, hiển thị mô tả và cho phép chuyển vùng.
    /// </summary>
    public class UIArea : UIBase
    {
        #region UI References

        [Title("Prefab và UI thành phần")]
        [Required] public ItemSlotArea _itemSlotPre;
        [Required] public GameObject _content;
        [Required] public TextMeshProUGUI _nameArea;      
        [Required] public Button _use;

        #endregion

        #region Runtime Data

        [FoldoutGroup("Runtime Data")]
        [ReadOnly] public List<ItemSlotArea> _listSlot = new();

        [FoldoutGroup("Runtime Data")]
        [ReadOnly] public int _areSelect = -1;

        [FoldoutGroup("Runtime Data"), ShowInInspector]
        [TableList(IsReadOnly = true)]
        public List<ZoneArea> ListzoneAreas = new();
        public RectTransform backGround;
        #endregion

        #region Unity Lifecycle

        /// <summary>
        /// Khởi tạo UI và gán listener cho nút "Dùng".
        /// </summary>
        public override void Init()
        {
            try
            {            
                base.Init();
                _use.onClick.AddListener(ChangeArea);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo: {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();

        /// <summary>
        /// Cleanup khi đối tượng bị huỷ.
        /// </summary>
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _use.onClick.RemoveAllListeners();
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
        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();
        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        /// <summary>
        /// Đóng UI, reset trạng thái chọn, xoá slot, xoá thông tin.
        /// </summary>
        public override void Close()
        {
            base.Close();
            UIManager.Instance.SelectUI(null);
            foreach (var item in _listSlot)
                Destroy(item.gameObject);
            _listSlot.Clear();
            ListzoneAreas.Clear();
            _use.gameObject.SetActive(false);
            _nameArea.text = string.Empty;            
            _areSelect = -1;

            gameObject.SetActive(false);
        }

        #endregion

        #region Core Logic

        /// <summary>
        /// Gán danh sách các ZoneArea và hiển thị lên UI.
        /// </summary>
        /// <param name="zoneAreas">Danh sách vùng cần hiển thị.</param>
        public void Set(List<ZoneArea> zoneAreas)
        {
            try
            {
                _nameArea.text = GameData.Instance._titleMapData._mapName;
                ListzoneAreas = zoneAreas;
                _listSlot.Clear();

                for (int i = 0; i < zoneAreas.Count; i++)
                {
                    var neo = Instantiate(_itemSlotPre, _content.transform);
                    neo.id = i;
                    int current = zoneAreas[i]._numberCha;
                    int max = zoneAreas[i]._charmax;
                    float ratio = (float)current / max;

                    string color = ratio < 0.5f ? ReadColor.Green :
                                   ratio < 0.7f ? ReadColor.Yellow :
                                   ReadColor.Red;

                    neo._textArea.text = $"<color={color}>{i}</color>";

                    neo.Button.onClick.AddListener(() =>
                    {
                        _nameArea.text=string.Empty;
                        _nameArea.text = GameData.Instance._titleMapData._mapName;
                        _nameArea.text  += $"\nDân số: <color={color}>{current}/{max}</color>, Khu Vực Hiện Tại: {GameData.Instance._titleMapData._zoneID}";
                        UIManager.Instance.SelectUI(neo.rectTransform);
                        _areSelect = neo.id;
                        _use.gameObject.SetActive(true);
                    });

                    neo.gameObject.SetActive(true);
                    _listSlot.Add(neo);
                }             
                OpenMe();
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Call Zone", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        /// <summary>
        /// Gửi yêu cầu chuyển sang zone đã chọn.
        /// </summary>
        public void ChangeArea()
        {
            if (_areSelect != -1)
            {
                GameServer.gI().RequestChangeZone((byte)_areSelect);
            }
        }

        #endregion
    }

    /// <summary>
    /// Dữ liệu cho một khu vực cụ thể trong bản đồ.
    /// </summary>
    [Serializable]
    public class ZoneArea
    {
        [LabelText("Tối đa dân số")] public int _charmax;
        [LabelText("Dân số hiện tại")] public int _numberCha;
    }
}
