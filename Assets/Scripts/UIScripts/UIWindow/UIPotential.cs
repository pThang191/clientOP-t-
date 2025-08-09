using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIWindow
{
    public class UIPotential : MonoBehaviour
    {
        #region UI References

        /// <summary>
        /// Hiển thị tổng số điểm tiềm năng còn lại mà người chơi có thể phân bổ.
        /// </summary>
        public TextMeshProUGUI _potentialPoint;

        /// <summary>
        /// Hiển thị số điểm đã cộng vào HP (máu).
        /// </summary>
        public TextMeshProUGUI _PointHP;

        /// <summary>
        /// Hiển thị số điểm đã cộng vào MP (năng lượng).
        /// </summary>
        public TextMeshProUGUI _PointMP;

        /// <summary>
        /// Hiển thị số điểm đã cộng vào sát thương (Damage).
        /// </summary>
        public TextMeshProUGUI _PointDamage;

        /// <summary>
        /// Hiển thị số điểm đã cộng vào giáp (defense).
        /// </summary>
        public TextMeshProUGUI _PointGiap;

        /// <summary>
        /// Hiển thị số điểm đã cộng vào xuyên giáp.
        /// </summary>
        public TextMeshProUGUI _PointXuyenGiap;

        /// <summary>
        /// Hiển thị mô tả hoặc hướng dẫn liên quan đến điểm tiềm năng.
        /// </summary>
        public TextMeshProUGUI _Des;

        /// <summary>
        /// Nút sử dụng vật phẩm tăng điểm tiềm năng.
        /// </summary>
        public Button _useItem;

        /// <summary>
        /// Danh sách các nút "+" để cộng điểm cho từng loại chỉ số.
        /// Thứ tự tương ứng với các chỉ số như HP, MP, Damage, v.v...
        /// </summary>
        [SerializeField] private List<Button> _buttonPlus;

        /// <summary>
        /// Danh sách các đối tượng tiềm năng, mỗi đối tượng tương ứng với một loại chỉ số có thể nâng.
        /// </summary>
        public List<Potential> _listPotential;

        #endregion


        #region State

        /// <summary>
        /// Chỉ số vị trí của loại tiềm năng được chọn trong danh sách.
        /// Giá trị mặc định là -1 khi chưa có lựa chọn.
        /// </summary>
        public int indexPotential = -1;

        /// <summary>
        /// Số điểm tiềm năng mà người chơi muốn cộng hoặc sử dụng.
        /// </summary>
        public int point;

        /// <summary>
        /// Loại dữ liệu hoặc trạng thái khi gửi điểm lên server.
        /// Dùng để xác định hành động: ví dụ 0 = cộng điểm, 1 = reset, 2 = dùng vật phẩm...
        /// </summary>
        public int typeSend;


        #endregion

        #region Init

        /// <summary>
        /// Khởi tạo giao diện hệ thống tiềm năng.
        /// Gán sự kiện cho các nút cộng điểm và các tab chỉ số.
        /// Đồng thời đăng ký lắng nghe sự kiện cập nhật điểm tiềm năng từ hệ thống.
        /// </summary>
        public void Init()
        {
            try
            {
                // Gán sự kiện cho từng nút "+"
                for (int i = 0; i < _buttonPlus.Count; i++)
                {
                    int type = i; // Cần gán biến tạm để tránh lỗi closure
                    _buttonPlus[i].onClick.AddListener(() =>
                    {
                        // Chỉ gửi yêu cầu cộng điểm nếu còn điểm tiềm năng
                        if (GameData.Instance._DataMain._potentialPoint > 0)
                            GameServer.gI().SendUp(type, 1);
                    });
                }

                // Gán sự kiện khi nhấn vào từng loại tiềm năng (tab chỉ số)
                _listPotential[0]._button.onClick.AddListener(() => OnPotentialTabClicked(0, "HP", 0));
                _listPotential[1]._button.onClick.AddListener(() => OnPotentialTabClicked(1, "MP", 1));
                _listPotential[2]._button.onClick.AddListener(() => OnPotentialTabClicked(2, "Tấn Công", 2));
                _listPotential[3]._button.onClick.AddListener(() => OnPotentialTabClicked(3, "Giáp", 4));
                _listPotential[4]._button.onClick.AddListener(() => OnPotentialTabClicked(4, "Xuyên Giáp", 3));

                // Cập nhật giao diện điểm tiềm năng ban đầu
                UpdatePotial();

                // Đăng ký sự kiện để cập nhật khi có thay đổi điểm tiềm năng từ server
                GameEvent.Instance.Subscribe(ListEvent.UpdatePotential.ToString(), UpdatePotial);
            }
            catch (Exception ex)
            {
                // Ghi log chi tiết nếu có lỗi trong quá trình khởi tạo
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:UIPotential", $"\n{errorDetail}", ReadColor.Silver);
            }
        }


        #endregion

        #region Update UI

        /// <summary>
        /// Cập nhật giao diện điểm tiềm năng hiện tại của người chơi.
        /// Hiển thị số điểm khả dụng và các chỉ số đã cộng: HP, MP, Tấn Công, Giáp, Xuyên Giáp.
        /// </summary>
        public void UpdatePotial()
        {
            var data = GameData.Instance._DataMain;

            // Cập nhật số điểm tiềm năng khả dụng
            point = data._potentialPoint;
            _potentialPoint.text = $"Điểm Khả Dụng: {point}";

            // Cập nhật từng chỉ số đã cộng
            _PointHP.text = data._pointHP.ToString();
            _PointMP.text = data._pointMP.ToString();
            _PointDamage.text = data._pointDamage.ToString();
            _PointGiap.text = data._pointGiap.ToString();
            _PointXuyenGiap.text = data._pointXuyenGiap.ToString();
        }


        private void OnPotentialTabClicked(int index, string description, int type)
        {
            indexPotential = index;
            typeSend = type;         
            HighlightSelected(_listPotential[index]);
        }

        private void HighlightSelected(Potential selected)
        {
            foreach (var potential in _listPotential)
            {
                potential._icon.color = ReadColor.FromHex(potential == selected ? ReadColor.Green : ReadColor.White);
            }
        }

        #endregion

        #region Popup Handling

        public void ShowUseItem()
        {
            _useItem.gameObject.SetActive(false);

            if (indexPotential == -1) return;

            var popup = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (popup == null) return;

            if (point > 1)
            {
                CreatePopupButton(popup, "Cộng", () =>
                {
                    popup.CloseMe();
                    _useItem.gameObject.SetActive(true);
                    GameServer.gI().SendUp(typeSend, 1);
                });

                CreatePopupButton(popup, "Cộng Nhiều", () =>
                {
                    popup.CloseMe();
                    var input = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                    if (input != null)
                    {
                        input.SetTypeInput(TypeInput.Plus, typeSend, "Nhập Điểm Tiềm Năng");
                        input.OpenMe();
                        input._Ok.onClick.AddListener(() =>
                        {
                            _useItem.gameObject.SetActive(true);
                        });
                    }
                });
            }
            else
            {
                CreatePopupButton(popup, "Cộng", () =>
                {
                    popup.CloseMe();
                    _useItem.gameObject.SetActive(true);
                });
            }

            popup.OpenMe();
        }

        private void CreatePopupButton(UIShowItem popup, string label, UnityEngine.Events.UnityAction onClick)
        {
            var btn = popup.CreateButtonconfirm();
            btn._des.text = label;
            btn.button.onClick.AddListener(onClick);
        }

        #endregion

        #region Unity Lifecycle

        private void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.UpdatePotential.ToString(), UpdatePotial);
        }

        private void OnDisable() { }
        private void OnEnable() { }

        #endregion

        #region Optional UIBase-style Hooks

        public void OnPointerClick(PointerEventData pointerEventData) { }
        public void Open() { }
        public void OpenMe() { }
        public void Close() => gameObject.SetActive(false);
        public void CloseMe() { }
        public void SendToServer() { }
        public void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null) { }

        #endregion
    }
}
