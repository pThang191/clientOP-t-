using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using static UnityEngine.GraphicsBuffer;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;

/// <summary>
/// Camera tự động theo dõi đối tượng (nhân vật chính), giới hạn trong vùng cho phép và di chuyển mượt.
/// </summary>
public class CameraFollow : Singleton<CameraFollow>
{
    /// <summary>
    /// Đối tượng mà camera sẽ theo dõi (thường là nhân vật chính).
    /// </summary>
    public GameObject _target;

    /// <summary>
    /// Tốc độ di chuyển camera (không được sử dụng trực tiếp trong code hiện tại).
    /// </summary>
    public float _speed;

    /// <summary>
    /// Thời gian làm mượt khi camera di chuyển đến vị trí mới.
    /// </summary>
    public float _smoothTime = 0.3f;

    /// <summary>
    /// Vận tốc tạm thời dùng cho <see cref="Vector3.SmoothDamp"/>.
    /// </summary>
    private Vector3 _velocity = Vector3.zero;

    /// <summary>
    /// Giá trị Y tùy chỉnh nếu cần cố định chiều cao camera (không dùng hiện tại).
    /// </summary>
    public float yChar;

    /// <summary>
    /// Vùng giới hạn cho camera di chuyển (được tính bằng BoxCollider2D).
    /// </summary>
    public BoxCollider2D cameraBounds;

    /// <summary>
    /// Chiều cao của camera theo đơn vị thế giới (world units).
    /// </summary>
    private float camHeight;

    /// <summary>
    /// Chiều rộng của camera theo đơn vị thế giới (world units).
    /// </summary>
    private float camWidth;

    /// <summary>
    /// Tham chiếu tới camera chính trong scene.
    /// </summary>
    private Camera cam;

    /// <summary>
    /// Vị trí mục tiêu mà camera sẽ di chuyển đến sau khi clamp và xử lý offset.
    /// </summary>
    public Vector3 transformTarget;

    /// <summary>
    /// Khởi tạo camera, lấy các thông số kích thước ban đầu.
    /// </summary>
    void Start()
    {
        cam = Camera.main;
        camHeight = cam.orthographicSize;
        camWidth = camHeight * cam.aspect;
        if (GameController.Instance != null && _target == null)
        {
            _target = GameController.Instance._mainCharacter?.gameObject;
        }

        if (cameraBounds == null) return;

        Bounds bounds = cameraBounds.bounds;

        float minX = bounds.min.x + camWidth;
        float maxX = bounds.max.x - camWidth;
        float minY = bounds.min.y + camHeight;
        float maxY = bounds.max.y - camHeight;

        if (_target != null && _target.activeInHierarchy)
        {
            Vector3 targetPosition = _target.transform.position;
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
            targetPosition.z = -10;

            // Offset theo trục Y (ví dụ để nhân vật không nằm đúng giữa khung hình)
            transformTarget = new Vector3(targetPosition.x, targetPosition.y + 1.8f, targetPosition.z);

            transform.position = Vector3.SmoothDamp(transform.position, transformTarget, ref _velocity, _smoothTime);
        }
    }

    /// <summary>
    /// Cập nhật vị trí camera mỗi frame:
    /// - Theo dõi nhân vật chính.
    /// - Giới hạn trong vùng <see cref="cameraBounds"/>.
    /// - Di chuyển mượt đến vị trí đích bằng <see cref="Vector3.SmoothDamp"/>.
    /// </summary>
    void Update()
    {
        // Tự động gán _target nếu bị null
        if (GameController.Instance != null && _target == null)
        {
            _target = GameController.Instance._mainCharacter?.gameObject;
        }

        if (cameraBounds == null) return;
       /* if (UIManager.Instance.Get<UILoading>(WindowType.UI_Loading) != null)
        {
            if (UIManager.Instance.Get<UILoading>(WindowType.UI_Loading).isOpen)
            {
                return;
            }
           
        }*/
       cameraBounds.size= new Vector2(cameraBounds.size.x, 500);
        Bounds bounds = cameraBounds.bounds;

        float minX = bounds.min.x + camWidth;
        float maxX = bounds.max.x - camWidth;
        float minY = bounds.min.y + camHeight;
        float maxY = bounds.max.y - camHeight;

        if (_target != null && _target.activeInHierarchy)
        {
            Vector3 targetPosition = _target.transform.position;
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
            targetPosition.z = -10;

            // Offset theo trục Y (ví dụ để nhân vật không nằm đúng giữa khung hình)
            transformTarget = new Vector3(targetPosition.x, targetPosition.y + 2.5f, targetPosition.z);

            transform.position = Vector3.SmoothDamp(transform.position, transformTarget, ref _velocity, _smoothTime);
        }
    }
}


