using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Drawing;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.UIOverlay
{
    public class UIPlayerDie : UIBase
    {
        /// <summary>
        /// Nút chính dùng làm trigger hoặc nút trung tâm trong nhóm.
        /// </summary>
        public Button _MainButton;

        /// <summary>
        /// Danh sách các nút lựa chọn (các nút con hoặc nút phụ thuộc) trong nhóm.
        /// </summary>
        public List<Button> _select;

        /// <summary>
        /// Kích thước (chiều rộng và chiều cao) dùng để tính toán di chuyển hoặc bố trí các nút.
        /// </summary>
        public Vector2 size;

        /// <summary>
        /// Khoảng thời gian trì hoãn giữa các hiệu ứng di chuyển của từng nút trong chuỗi.
        /// </summary>
        private readonly float delayBetween = 0.05f;

        /// <summary>
        /// Thời gian di chuyển của mỗi nút khi chạy hiệu ứng (tính bằng giây).
        /// </summary>
        private readonly float moveDuration = 0.1f;

        /// <summary>
        /// Loại hiệu ứng easing được sử dụng cho tween di chuyển các nút.
        /// </summary>
        public Ease easeType;


        /// <summary>
        /// Hiển thị danh sách các nút lựa chọn (_select) với hiệu ứng di chuyển và thiết lập điều hướng giữa các nút.
        /// </summary>
        /// <remarks>
        /// - Ẩn nút chính <c>_MainButton</c> khi danh sách được mở ra.
        /// - Tính tổng chiều rộng toàn bộ nút cộng khoảng cách giữa các nút (10 đơn vị).
        /// - Tính vị trí bắt đầu <c>startX</c> để căn giữa toàn bộ danh sách.
        /// - Với từng nút trong <c>_select</c>:
        ///   <list type="number">
        ///     <item><description>Thiết lập <c>Navigation.Mode.Explicit</c> để cho phép di chuyển giữa các nút bằng phím mũi tên trái/phải.</description></item>
        ///     <item><description>Gán nút bên trái và bên phải theo vòng tròn (ví dụ, nút cuối kết nối với nút đầu).</description></item>
        ///     <item><description>Đặt vị trí ban đầu ngoài màn hình (ở phía dưới), căn theo trục x tính được.</description></item>
        ///     <item><description>Tạo tween di chuyển nút lên vị trí đích (y = -420) với thời gian <c>moveDuration</c>, hiệu ứng easing <c>easeType</c> và độ trễ lần lượt <c>i * delayBetween</c>.</description></item>
        ///     <item><description>Khi tween của nút cuối cùng hoàn thành, tự động set nút đầu tiên trong danh sách thành nút đang được chọn.</description></item>
        ///   </list>
        /// </remarks>
        public void ShowList()
        {
            _MainButton.gameObject.SetActive(false);
            int count = _select.Count;
            float totalWidth = count * size.x + (count - 1) * 10;
            float startX = -totalWidth / 2 + size.x / 2;
            for (int i = 0; i < count; i++)
            {                       
                Navigation navigation = new Navigation();
                navigation.mode = Navigation.Mode.Explicit;
                navigation.selectOnLeft = _select[(i - 1 + 3) % 3];
                navigation.selectOnRight = _select[(i + 1) % 3];
                _select[i].navigation = navigation;
                float xPos = startX + i * (size.x + 10);
                RectTransform rectTransform = _select[i].GetComponent<RectTransform>();
                rectTransform.anchoredPosition = new Vector2(xPos, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y / 2));
                Vector2 originalPos = rectTransform.anchoredPosition;
                Vector2 end = new Vector2(originalPos.x, -420);
                Tween tween = rectTransform.DOAnchorPos(end, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);
                if (i == _select.Count - 1)
                {
                    tween.OnComplete(() =>
                    {

                        UIManager.Instance.SetSelectUICurrent(_select[0].gameObject);

                    });
                }
            }                        
        }
        /// <summary>
        /// Ẩn danh sách các nút lựa chọn (_select) bằng hiệu ứng di chuyển xuống dưới màn hình,
        /// sau đó hiển thị lại nút chính (_MainButton).
        /// </summary>
        /// <remarks>
        /// - Lặp qua từng nút trong danh sách <c>_select</c> và tạo tween di chuyển nút xuống vị trí ngoài màn hình.
        /// - Mỗi tween được trì hoãn lần lượt theo chỉ số để tạo hiệu ứng nối tiếp.
        /// - Khi tween của nút cuối cùng hoàn thành, nút chính sẽ được bật lại và lựa chọn UI được đặt về null.
        /// </remarks>
        public void ShowMainButton()
        {
            for (int i = 0; i < _select.Count; i++)
            {
                var btn = _select[i];
                RectTransform rectTransform = btn.GetComponent<RectTransform>();
                Vector2 originalPos = rectTransform.anchoredPosition;
                Vector2 end = new Vector2(originalPos.x, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y));
                Tween tween = rectTransform.DOAnchorPos(end, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);
                if (i == _select.Count - 1)
                {
                    tween.OnComplete(() =>
                    {
                        UIManager.Instance.SetSelectUICurrent(null);
                        _MainButton.gameObject.SetActive(true);
                    });
                }
            }
        }
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }

        public override void Init()
        {
            base.Init();

            _MainButton.onClick.AddListener(() =>{
                ShowList();
            });
            _select[0].onClick.AddListener(() =>
            {
                ShowMainButton();
            });
            _select[1].onClick.AddListener(() =>
            {
                CloseMe();
                GameServer.gI().BackHome();
            });
            _select[2].onClick.AddListener(() =>
            {
                GameServer.gI().LiveFromDead();
             
            });
            GameEvent.Instance.Subscribe(ListEvent.PlayerLive.ToString(), CloseMe);
            GameEvent.Instance.Subscribe(ListEvent.PlayerDie.ToString(), OpenMe);
        }
       
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
        }

        public override void OpenMe()
        {
            base.OpenMe();
            UIManager.Instance.CloseAllWindow();
            UIManager.Instance.CloseAllOverlay();
            gameObject.SetActive(true);
            ShowList();
        }

        protected override void OnDestroy()
        {
            GameEvent.Instance.Unsubscribe(ListEvent.PlayerLive.ToString(),CloseMe);
            GameEvent.Instance.Unsubscribe(ListEvent.PlayerDie.ToString(), OpenMe);
            base.OnDestroy();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
    }
}

