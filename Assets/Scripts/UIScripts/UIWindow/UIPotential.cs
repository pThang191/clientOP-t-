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

        [Header("Text")]
        public TextMeshProUGUI _potentialPoint;
        public TextMeshProUGUI _PointSM;
        public TextMeshProUGUI _PointTP;
        public TextMeshProUGUI _PointTL;
        public TextMeshProUGUI _PointCharka;
        public TextMeshProUGUI _PointPenetration;
        public TextMeshProUGUI _Des;
        public Button _useItem;
        [SerializeField] private List<Button> _buttonPlus;
        public List<Potential> _listPotential;

        #endregion

        #region State

        public int indexPotential = -1;
        public int point;
        public int typeSend;

        #endregion

        #region Init

        public void Init()
        {
            try
            {
                for (int i = 0; i < _buttonPlus.Count; i++)
                {
                    int type = i;
                    _buttonPlus[i].onClick.AddListener(() =>
                    {
                        if (GameData.Instance._DataMain._potentialPoint > 0)
                            GameServer.gI().SendUp(type, 1);
                    });
                }

                _listPotential[0]._button.onClick.AddListener(() => OnPotentialTabClicked(0, "Sức Mạnh = Tấn Công", 2));
                _listPotential[1]._button.onClick.AddListener(() => OnPotentialTabClicked(1, "Thân Pháp = Né, Chính Xác", 3));
                _listPotential[2]._button.onClick.AddListener(() => OnPotentialTabClicked(2, "Thể Lực = HP", 0));
                _listPotential[3]._button.onClick.AddListener(() => OnPotentialTabClicked(3, "Charka = MP", 1));
                _listPotential[4]._button.onClick.AddListener(() => OnPotentialTabClicked(4, "Xuyên Giáp = Xuyên tất cả", 4));

                UpdatePotial();
                GameEvent.Instance.Subscribe(ListEvent.UpdatePotential.ToString(), UpdatePotial);
            }
            catch(Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:UIPotential", $"\n{errorDetail}", ReadColor.Silver);
            }
           
        }

        #endregion

        #region Update UI

        public void UpdatePotial()
        {
            var data = GameData.Instance._DataMain;
            point = data._potentialPoint;
            _potentialPoint.text = $"Điểm Khả Dụng: {point}";
            _PointSM.text = data._pointPower.ToString();
            _PointCharka.text = data._pointCharka.ToString();
            _PointTP.text = data._pointThanPhap.ToString();
            _PointTL.text = data._pointStamina.ToString();
            _PointPenetration.text = data._pointPenetration.ToString();
        }

        private void OnPotentialTabClicked(int index, string description, int type)
        {
            indexPotential = index;
            typeSend = type;
            _Des.text = description;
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
