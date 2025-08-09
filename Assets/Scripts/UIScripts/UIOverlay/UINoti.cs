using DG.Tweening;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UIScripts.UIOverlay
{
    public class UINoti : UIBase
    {
        /// <summary>
        /// Thành phần TextMeshPro để hiển thị nội dung thông báo hoặc text động.
        /// </summary>
        public TextMeshProUGUI _des;

        /// <summary>
        /// RectTransform mục tiêu dùng để xác định vị trí và kích thước hiển thị text.
        /// </summary>
        public RectTransform target;

        /// <summary>
        /// Vị trí bắt đầu của text trên khung hình (thường là điểm xuất phát khi text bắt đầu hiển thị).
        /// </summary>
        private Vector2 startPos;

        /// <summary>
        /// Vị trí giữa màn hình, là điểm trung gian khi text di chuyển.
        /// </summary>
        private Vector2 midPos;

        /// <summary>
        /// Vị trí kết thúc, thường là vị trí bay lên khi text biến mất.
        /// </summary>
        private Vector2 endPos;

        /// <summary>
        /// Danh sách các chuỗi text sẽ được hiển thị tuần tự.
        /// </summary>
        public List<string> _listString;

        /// <summary>
        /// Đối tượng Sequence của DOTween để quản lý chuỗi hiệu ứng di chuyển và animation của text.
        /// </summary>
        private Sequence moveSequence;


        /// <summary>
        /// Khởi tạo trạng thái ban đầu và đăng ký sự kiện nhận thông báo.
        /// </summary>
        /// <remarks>
        /// - Gọi hàm khởi tạo của lớp cơ sở (<c>base.Init()</c>).
        /// - Thiết lập điểm neo (anchor) của <c>target</c> về bên phải giữa màn hình (x=1, y=0.5).
        /// - Lưu vị trí bắt đầu (<c>startPos</c>) và vị trí kết thúc (<c>endPos</c>) bằng vị trí hiện tại của <c>target</c>.
        /// - Tính vị trí trung gian (<c>midPos</c>) bằng cách dịch chuyển vị trí dọc lên trên 1080 đơn vị.
        /// - Đặt vị trí của <c>target</c> tại <c>midPos</c>, tức ban đầu text sẽ nằm ngoài màn hình ở phía trên.
        /// - Đăng ký lắng nghe sự kiện <c>Noti</c> (với tham số kiểu <c>string</c>) để nhận và xử lý thông báo.
        /// </remarks>
        public override void Init()
        {
            base.Init();

            target.anchorMin = new Vector2(1, 0.5f);
            target.anchorMax = new Vector2(1, 0.5f);

            startPos = target.anchoredPosition;
            endPos = startPos;
            midPos = new Vector2(target.anchoredPosition.x, target.anchoredPosition.y + 1080);

            target.localPosition = midPos;

            GameEvent.Instance.Subscribe<string>(ListEvent.Noti.ToString(), Set);
        }

        /// <summary>
        /// Bắt đầu hoặc tiếp tục chuỗi hiệu ứng di chuyển text.
        /// </summary>
        /// <remarks>
        /// - Nếu <see cref="moveSequence"/> đang hoạt động và chưa hoàn thành,
        ///   hàm sẽ đăng ký lại sự kiện <c>OnComplete</c> để gọi lại <see cref="StartMoveInternal"/> khi kết thúc.
        /// - Nếu <see cref="moveSequence"/> không hoạt động hoặc đã hoàn thành,
        ///   hàm sẽ gọi trực tiếp <see cref="StartMoveInternal"/> để bắt đầu hiệu ứng mới.
        /// </remarks>
        public void StartMove()
        {
            if (moveSequence != null && moveSequence.IsActive() && !moveSequence.IsComplete())
            {
                moveSequence.OnComplete(() => StartMoveInternal());
                return;
            }

            StartMoveInternal();
        }


        /// <summary>
        /// Thực hiện chuỗi hiệu ứng di chuyển text thông báo từ vị trí giữa màn hình đến vị trí kết thúc và quay lại.
        /// </summary>
        /// <remarks>
        /// - Lấy dòng text đầu tiên trong danh sách <c>_listString</c> và gán cho thành phần <c>_des</c>.
        /// - Xóa dòng text vừa lấy khỏi danh sách.
        /// - Đặt vị trí bắt đầu cho <c>target</c> ở <c>midPos</c> (vị trí giữa màn hình).
        /// - Tạo một chuỗi tween gồm:
        ///   <list type="number">
        ///     <item><description>Di chuyển <c>target</c> đến <c>endPos</c> trong 0.2 giây với hiệu ứng ease out cubic.</description></item>
        ///     <item><description>Giữ nguyên vị trí trong 1.5 giây (đệm).</description></item>
        ///     <item><description>Di chuyển <c>target</c> trở lại <c>midPos</c> trong 0.2 giây với hiệu ứng ease in cubic.</description></item>
        ///   </list>
        /// - Sau khi chuỗi hoàn thành, giải phóng biến <c>moveSequence</c> bằng cách gán về <c>null</c>.
        /// </remarks>
        private void StartMoveInternal()
        {
            _des.text = _listString[0];
            _listString.RemoveAt(0);
            target.anchoredPosition = midPos;

            moveSequence = DOTween.Sequence();
            moveSequence.Append(target.DOAnchorPos(endPos, 0.2f).SetEase(Ease.OutCubic))
                        .AppendInterval(1.5f)
                        .Append(target.DOAnchorPos(midPos, 0.2f).SetEase(Ease.InCubic))
                        .OnComplete(() => moveSequence = null);
        }

        private void Update()
        {
            if (_listString.Count > 0)
            {
                StartMove();

            }
        }
        public void Set(string info)
        {
            _listString.Add(info);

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
        }
        public override void Close()
        {
            base.Close();
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        public override void SetUITarget()
        {
            base.SetUITarget();
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvent.Instance.Unsubscribe<string>(ListEvent.Noti.ToString(), Set);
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

