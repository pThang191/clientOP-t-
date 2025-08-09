using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;

public class InputController : Singleton<InputController>
{
    /// <summary>
    /// Joystick điều khiển hướng di chuyển.
    /// </summary>
    [Header("Input")]
    public Joystick Joystick;

    /// <summary>
    /// Giá trị đại diện hướng di chuyển hiện tại.
    /// </summary>
    [ShowInInspector]
    private int moveValue;

    /// <summary>
    /// Cho biết người chơi có thể thực hiện thao tác bấm hay không.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public bool canPress;

    /// <summary>
    /// Đánh dấu nếu người chơi thực hiện double click.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public bool isDoubleClick;

    /// <summary>
    /// Bật/tắt chế độ di chuyển tự động.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public bool isAuto;

    /// <summary>
    /// Đánh dấu nếu đang trong trạng thái tấn công.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public bool isAttack;

    /// <summary>
    /// Đánh dấu trạng thái double enter.
    /// </summary>
    [ShowInInspector, ReadOnly]
    public bool isDoubleEnter;

    /// <summary>
    /// Thời gian thực hiện click chuột trái đầu tiên (dùng để tính double click).
    /// </summary>
    [ShowInInspector, ReadOnly]
    public float firstLeftClickTime;

    /// <summary>
    /// Vị trí chuột được click (tọa độ thế giới).
    /// </summary>
    public Vector3 clickPosition;

    /// <summary>
    /// Layer xác định mặt đất (dùng cho Raycast).
    /// </summary>
    public LayerMask groundLayer;

    /// <summary>
    /// Mã phím hoặc hành động đặc biệt.
    /// </summary>
    [SerializeField] private int key;

    /// <summary>
    /// Thời gian tối đa giữa 2 lần nhấn phím để được tính là double press.
    /// </summary>
    [ShowInInspector, ReadOnly]
    private float doublePressTime = 0.5f;

    /// <summary>
    /// Thời điểm nhấn phím gần nhất.
    /// </summary>
    [ShowInInspector, ReadOnly]
    private float lastPressTime = -1f;

    /// <summary>
    /// Sự kiện được gọi khi xảy ra single click.
    /// </summary>
    public Action OnSingleClick;

    /// <summary>
    /// Sự kiện được gọi khi xảy ra double click.
    /// </summary>
    public Action OnDoubleClick;

    /// <summary>
    /// Khoảng thời gian tối đa giữa 2 lần click để tính là double click.
    /// </summary>
    [SerializeField] private float doubleClickThreshold = 0.3f;

    /// <summary>
    /// Thời điểm xảy ra lần click gần nhất.
    /// </summary>
    private float lastClickTime = 0f;

    /// <summary>
    /// Trả về giá trị di chuyển hiện tại.
    /// </summary>
    /// <returns>Giá trị kiểu int thể hiện hướng di chuyển.</returns>
    public int GetMove() => moveValue;

    /// <summary>
    /// Gán giá trị di chuyển mới.
    /// </summary>
    /// <param name="value">Giá trị mới cho hướng di chuyển.</param>
    public void SetMove(int value) => moveValue = value;


    protected void Start()
    {
        isDoubleEnter = false;
        canPress = true;
        isAuto = false;
    }

    public void Update()
    {
        if (!canPress) return;

        CheckInput();

      /*  if (Main.main.IsIphone())
            HandleTouchInput();
        else*/
        HandleMouseInput();

        CheckInputKeyboard();

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            HandleReturnKey();

        }
    }

    /// <summary>
    /// Xử lý hành vi nhấn phím Return (Enter) để kiểm tra double press.
    /// Nếu hai lần nhấn xảy ra trong khoảng thời gian quy định, thì gán <c>isDoubleEnter = true</c>.
    /// Ngược lại, cập nhật thời điểm nhấn mới nhất.
    /// </summary>
    private void HandleReturnKey()
    {
        if (Time.time - lastPressTime <= doublePressTime)
        {
            isDoubleEnter = true;
            lastPressTime = -1f;
        }
        else
        {
            isDoubleEnter = false;
            lastPressTime = Time.time;
        }
    }


    /// <summary>
    /// Xử lý đầu vào điều khiển từ bàn phím và joystick để xác định hướng di chuyển.
    /// </summary>
    /// <remarks>
    /// Ưu tiên kiểm tra các tổ hợp phím hướng chéo trước (ví dụ: lên-phải, lên-trái...).
    /// Sau đó xử lý từng hướng cơ bản: lên, xuống, trái, phải.
    /// Nếu không có phím nào được nhấn và joystick đứng yên, gán trạng thái đứng yên (6).
    /// 
    /// Các mã hướng quy định:
    /// <list type="bullet">
    /// <item><description>1 = Trái</description></item>
    /// <item><description>2 = Phải</description></item>
    /// <item><description>3 = Lên</description></item>
    /// <item><description>4 = Xuống</description></item>
    /// <item><description>5 = Nhảy (Space)</description></item>
    /// <item><description>6 = Đứng yên</description></item>
    /// <item><description>7 = Lên-Phải</description></item>
    /// <item><description>8 = Lên-Trái</description></item>
    /// <item><description>9 = Xuống-Phải</description></item>
    /// <item><description>10 = Xuống-Trái</description></item>
    /// </list>
    /// </remarks>
    private void CheckInput()
    {
        Vector2 joyDir = Joystick.Direction;
        float angle = Mathf.Atan2(joyDir.y, joyDir.x) * Mathf.Rad2Deg;

        // Ưu tiên các hướng chéo
        if (Input.GetKey(KeyCode.Space))
            SetMove(5);
        else if (CheckDirection(KeyCode.UpArrow, KeyCode.RightArrow, angle, 30, 70))
            SetMove(7); // Lên-Phải
        else if (CheckDirection(KeyCode.UpArrow, KeyCode.LeftArrow, angle, 110, 150))
            SetMove(8); // Lên-Trái
        else if (CheckDirection(KeyCode.DownArrow, KeyCode.LeftArrow, angle, -130, -110))
            SetMove(10); // Xuống-Trái
        else if (CheckDirection(KeyCode.DownArrow, KeyCode.RightArrow, angle, -70, -25))
            SetMove(9); // Xuống-Phải

        // Các hướng cơ bản
        else if ((Input.GetKey(KeyCode.UpArrow) || (angle > 70 && angle < 110)))
            SetMove(3); // Lên
        else if (Input.GetKey(KeyCode.DownArrow) || (angle < -70 && angle > -110))
            SetMove(4); // Xuống
        else if (Input.GetKey(KeyCode.RightArrow) || (angle > 0 && angle < 45) || (angle < 0 && angle > -25))
            SetMove(2); // Phải
        else if (Input.GetKey(KeyCode.LeftArrow) || (angle > 135 && angle <= 180) || (angle > -179 && angle < -130))
            SetMove(1); // Trái

        // Không có input nào
        else if (!Input.anyKey && Joystick.Horizontal == 0 && Joystick.Vertical == 0 && !isAuto)
            SetMove(6); // Đứng yên
    }


    /// <summary>
    /// Kiểm tra xem người chơi có đang nhấn đồng thời hai phím định hướng
    /// hoặc hướng joystick có nằm trong khoảng góc chỉ định hay không.
    /// </summary>
    /// <param name="key1">Phím hướng thứ nhất (ví dụ: <c>KeyCode.UpArrow</c>).</param>
    /// <param name="key2">Phím hướng thứ hai (ví dụ: <c>KeyCode.RightArrow</c>).</param>
    /// <param name="angle">Góc hiện tại của joystick (đơn vị: độ).</param>
    /// <param name="minAngle">Giá trị góc tối thiểu được xem là hợp lệ.</param>
    /// <param name="maxAngle">Giá trị góc tối đa được xem là hợp lệ.</param>
    /// <returns>
    /// <c>true</c> nếu người chơi nhấn cả hai phím <paramref name="key1"/> và <paramref name="key2"/> 
    /// hoặc nếu <paramref name="angle"/> nằm giữa <paramref name="minAngle"/> và <paramref name="maxAngle"/>.
    /// Ngược lại trả về <c>false</c>.
    /// </returns>
    private bool CheckDirection(KeyCode key1, KeyCode key2, float angle, float minAngle, float maxAngle)
    {
        return (Input.GetKey(key1) && Input.GetKey(key2)) || (angle > minAngle && angle < maxAngle);
    }


    private bool CheckMP() => true;

    /// <summary>
    /// Kiểm tra xem người chơi có nhấn một phím số từ 1 đến 9 trên bàn phím hay không.
    /// </summary>
    /// <returns>
    /// Giá trị số nguyên từ 1 đến 9 nếu một phím số tương ứng được nhấn.
    /// Trả về <c>0</c> nếu không có phím hợp lệ nào được nhấn.
    /// </returns>
    /// <remarks>
    /// Hàm sử dụng <c>Input.anyKeyDown</c> để phát hiện lần nhấn phím đầu tiên trong frame.
    /// Sau đó đọc ký tự phím bằng <c>Input.inputString</c> và kiểm tra xem nó có nằm trong chuỗi "123456789" hay không.
    /// Nếu hợp lệ, gán giá trị đó cho biến <c>key</c> và trả về.
    /// </remarks>
    public int CheckInputKeyboard()
    {
        if (Input.anyKeyDown)
        {
            string buttonPressed = Input.inputString;
            if (!string.IsNullOrEmpty(buttonPressed) && "123456789".Contains(buttonPressed))
            {
                key = int.Parse(buttonPressed);
                return key;
            }
        }
        return 0;
    }


    protected void OnEnable()
    {
        OnSingleClick += SingleClickHandle;
        OnDoubleClick += DoubleClickHandle;
    }

    protected void OnDisable()
    {
        OnSingleClick -= SingleClickHandle;
        OnDoubleClick -= DoubleClickHandle;
    }

    private void SingleClickHandle() { }

    /// <summary>
    /// Xử lý sự kiện double click chuột trái để kích hoạt chế độ di chuyển tự động.
    /// </summary>
    /// <remarks>
    /// - Chỉ thực hiện khi <c>isDoubleClick</c> đang bật và nhân vật chính đang tồn tại và hoạt động.
    /// - Lấy vị trí chuột trên màn hình và chuyển đổi sang tọa độ thế giới.
    /// - Raycast từ vị trí chuột xuống dưới để kiểm tra xem có click vào nền đất "GroundA" hay không.
    /// - Nếu đúng, bật <c>isAuto</c> và lưu lại vị trí click làm điểm đến.
    /// </remarks>
    private void DoubleClickHandle()
    {
        if (!isDoubleClick || GameController.Instance._mainCharacter == null || !GameController.Instance._mainCharacter.gameObject.activeInHierarchy)
            return;

        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        Vector2 clickPos = new Vector2(worldPosition.x, worldPosition.y);

        int layerMask = ~(1 << LayerMask.NameToLayer("MainCamera"));
        RaycastHit2D hit = Physics2D.Raycast(clickPos, Vector2.down, Mathf.Infinity, layerMask);

        Debug.Log(hit.collider.name.ToLower());

        if (hit.collider != null && hit.collider.CompareTag("GroundA"))
        {
            isAuto = true;
            clickPosition = new Vector2(Mathf.Round(clickPos.x), Mathf.Round(clickPos.y));

            // Hiển thị hiệu ứng click nếu cần
            /*
            GameObject click = PoolingContronller.Instance.GetClickPool();
            click.transform.position = clickPosition;

            TargetController.Instance.TarGetNow(null);
            isAttack = false;
            GameController.Instance.mainChar.GetComponent<Character>().isStartTuDongLuyenTap = false;
            */
        }
    }



    /// <summary>
    /// Xử lý input chuột trái để phân biệt giữa click đơn và double click.
    /// </summary>
    /// <remarks>
    /// - Bỏ qua nếu con trỏ đang nằm trên UI (sử dụng <see cref="IsPointerOverUI"/>).
    /// - Nếu thời gian giữa hai lần click nhỏ hơn hoặc bằng <c>doubleClickThreshold</c>, 
    ///     thì xem là double click: gán <c>isDoubleClick = true</c>, gọi <see cref="DoubleClickHandle"/> và sự kiện <see cref="OnDoubleClick"/>.
    /// - Nếu không, coi là click đơn và gọi <c>TriggerSingleClick</c> sau một khoảng delay để chờ xem có click tiếp theo hay không.
    /// </remarks>
    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (IsPointerOverUI()) return;

            float timeSinceLastClick = Time.time - lastClickTime;

            if (timeSinceLastClick <= doubleClickThreshold)
            {
                isDoubleClick = true;
                DoubleClickHandle();
                OnDoubleClick?.Invoke();
            }
            else
            {
                isDoubleClick = false;
                Invoke(nameof(TriggerSingleClick), doubleClickThreshold);
            }

            lastClickTime = Time.time;
        }
    }


    /// <summary>
    /// Xử lý thao tác chạm màn hình trên thiết bị cảm ứng để phân biệt giữa tap đơn và double tap.
    /// </summary>
    /// <remarks>
    /// - Chỉ xử lý nếu đang có đúng một ngón tay chạm màn hình.
    /// - Nếu người dùng nhấc tay (touch phase <see cref="TouchPhase.Ended"/>) và không chạm vào UI, thì kiểm tra thời gian giữa 2 lần chạm.
    /// - Nếu khoảng thời gian nhỏ hơn hoặc bằng <c>doubleClickThreshold</c>, coi là double tap: gán <c>isDoubleClick = true</c> và gọi <see cref="OnDoubleClick"/>.
    /// - Nếu không, coi là tap đơn: gán <c>isDoubleClick = false</c> và gọi <see cref="TriggerSingleClick"/> sau một khoảng delay.
    /// </remarks>
    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Ended && !IsPointerOverUI())
            {
                float timeSinceLastClick = Time.time - lastClickTime;

                if (timeSinceLastClick <= doubleClickThreshold)
                {
                    isDoubleClick = true;
                    OnDoubleClick?.Invoke();
                }
                else
                {
                    isDoubleClick = false;
                    Invoke(nameof(TriggerSingleClick), doubleClickThreshold);
                }

                lastClickTime = Time.time;
            }
        }
    }


    private void TriggerSingleClick()
    {
        if (!isDoubleClick)
            OnSingleClick?.Invoke();
    }

    /// <summary>
    /// Kiểm tra xem người dùng có đang chạm hoặc nhấn chuột lên một phần tử UI không.
    /// </summary>
    /// <returns>
    /// Trả về <c>true</c> nếu vị trí nhấn hiện tại nằm trên một phần tử UI.
    /// Trả về <c>false</c> nếu không có tương tác với UI.
    /// </returns>
    /// <remarks>
    /// - Trên iPhone (hoặc thiết bị cảm ứng), sử dụng Raycast qua <see cref="EventSystem.RaycastAll"/> với vị trí của ngón tay đầu tiên.
    /// - Trên thiết bị không phải iPhone (ví dụ: PC), sử dụng <see cref="EventSystem.current.IsPointerOverGameObject()"/> để kiểm tra chuột.
    /// </remarks>
    public bool IsPointerOverUI()
    {
        if (Main.main.IsIphone())
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                PointerEventData eventData = new(EventSystem.current)
                {
                    position = touch.position
                };

                var results = new System.Collections.Generic.List<RaycastResult>();
                EventSystem.current.RaycastAll(eventData, results);

                return results.Count > 0;
            }
            return false;
        }
        else
        {
            return EventSystem.current.IsPointerOverGameObject();
        }
    }

}
