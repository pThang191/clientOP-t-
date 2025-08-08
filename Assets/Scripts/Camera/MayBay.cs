using DG.Tweening;

using UnityEngine;
/// <summary>
/// Điều khiển một đối tượng bay từ điểm A sang điểm B theo chiều ngẫu nhiên.
/// Sử dụng DOTween để tween vị trí theo trục X.
/// Sau khi bay xong, đối tượng sẽ ẩn đi và được bật lại sau 1 giây.
/// </summary>
public class MayBay : MonoBehaviour
{
    /// <summary>
    /// Tween hiện tại đang chạy (dùng để hủy khi cần).
    /// </summary>
    Tween tween;

    /// <summary>
    /// Vị trí bắt đầu bay.
    /// </summary>
    public Vector3 start;

    /// <summary>
    /// Vị trí kết thúc bay.
    /// </summary>
    public Vector3 end;

    /// <summary>
    /// Thời gian thực hiện tween bay.
    /// </summary>
    public float time;

    /// <summary>
    /// Vị trí bắt đầu thực tế (có thể là start hoặc end tùy hướng bay).
    /// </summary>
    private Vector3 Start1;

    /// <summary>
    /// Vị trí kết thúc thực tế.
    /// </summary>
    private Vector3 Final;

    /// <summary>
    /// Xác định hướng bay: true = bay sang phải, false = bay sang trái.
    /// </summary>
    private bool IsMoveRight;


    /// <summary>
    /// Hàm gọi khi object được bật (enable).
    /// Chọn ngẫu nhiên hướng bay, đặt vị trí ban đầu và thực hiện tween.
    /// Sau khi tween hoàn tất, object sẽ bị ẩn đi và được bật lại sau 1 giây.
    /// </summary>
    protected void OnEnable()
    {
        int x = Random.Range(0, 2);
        if (x == 0) { IsMoveRight = false; } else { IsMoveRight = true; }
        if (!IsMoveRight)
        {
            Final = start;
            Start1 = end;
            transform.position = Start1;
            tween = transform.DOLocalMoveX(Final.x, time).SetEase(Ease.Linear).OnComplete(() =>
            {
                tween.Kill();
                transform.position = Final;
                gameObject.SetActive(false);
                Invoke("UnHide", 1f);
            });
        }
        else
        {

            Final = end;
            Start1 = start;
            transform.position = Start1;
            tween = transform.DOLocalMoveX(Final.x, time).SetEase(Ease.Linear).OnComplete(() =>
            {
                tween.Kill();
                transform.position = Final;
                gameObject.SetActive(false);
                Invoke("UnHide", 1f);
            });
        }
    }

    protected  void OnDestroy()
    {
        tween.Kill();
    }
    public void UnHide()
    {
        gameObject.SetActive(true);
    }
}