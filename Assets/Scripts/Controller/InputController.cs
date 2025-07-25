using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Sirenix.OdinInspector;

public class InputController : Singleton<InputController>
{
    [Header("Input")]
    public Joystick Joystick;

    [ShowInInspector]
    private int moveValue;

    [ShowInInspector, ReadOnly]
    public bool canPress, isDoubleClick, isAuto, isAttack, isDoubleEnter;

    [ShowInInspector, ReadOnly]
    public float firstLeftClickTime;
    public Vector2 clickPosition;
    public LayerMask groundLayer;

    [SerializeField] private int key;
    [ShowInInspector, ReadOnly]
    private float doublePressTime = 0.5f;
    [ShowInInspector, ReadOnly]
    private float lastPressTime = -1f;

    public Action OnSingleClick;
    public Action OnDoubleClick;

    [SerializeField] private float doubleClickThreshold = 0.3f;
    private float lastClickTime = 0f;

    public int GetMove() => moveValue;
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
            //HandleMouseInput();

        CheckInputKeyboard();

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            HandleReturnKey();

        }
    }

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

    private void CheckInput()
    {
        Vector2 joyDir = Joystick.Direction;
        float angle = Mathf.Atan2(joyDir.y, joyDir.x) * Mathf.Rad2Deg;

        // Ưu tiên các hướng chéo
        if (Input.GetKey(KeyCode.Space))
            SetMove(5);
        else if (CheckDirection(KeyCode.UpArrow, KeyCode.RightArrow, angle, 30, 70))
            SetMove(7);
        else if (CheckDirection(KeyCode.UpArrow, KeyCode.LeftArrow, angle, 110, 150))
            SetMove(8);
        else if (CheckDirection(KeyCode.DownArrow, KeyCode.LeftArrow, angle, -130, -110))
            SetMove(10);
        else if (CheckDirection(KeyCode.DownArrow, KeyCode.RightArrow, angle, -70, -25))
            SetMove(9);
        else if ((Input.GetKey(KeyCode.UpArrow) || (angle > 70 && angle < 110)))
            SetMove(3);
        else if (Input.GetKey(KeyCode.DownArrow) || (angle < -70 && angle > -110))
            SetMove(4);
        else if (Input.GetKey(KeyCode.RightArrow) || (angle > 0 && angle < 45) || (angle < 0 && angle > -25))
            SetMove(2);
        else if (Input.GetKey(KeyCode.LeftArrow) || (angle > 135 && angle <= 180) || (angle > -179 && angle < -130))
            SetMove(1);

        else if (!Input.anyKey && Joystick.Horizontal == 0 && Joystick.Vertical == 0 && !isAuto)
            SetMove(6);
      
    }

    private bool CheckDirection(KeyCode key1, KeyCode key2, float angle, float minAngle, float maxAngle)
    {
        return (Input.GetKey(key1) && Input.GetKey(key2)) || (angle > minAngle && angle < maxAngle);
    }

    private bool CheckMP() => true;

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

    private void DoubleClickHandle()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        Vector2 clickPosition1 = new Vector2(worldPosition.x, worldPosition.y);

        int layerMask = ~(1 << LayerMask.NameToLayer("Box"));
        RaycastHit2D hit = Physics2D.Raycast(clickPosition1, Vector2.zero, Mathf.Infinity, layerMask);

        if (hit.collider == null || hit.collider.tag == "Ground")
        {
            if (isDoubleClick && GameController.Instance._mainCharacter != null && GameController.Instance._mainCharacter.gameObject.activeInHierarchy)
            {
                isAuto = true;
                clickPosition = new Vector2(Mathf.Round(clickPosition1.x), Mathf.Round(clickPosition1.y));

                // Uncomment if you use pooling for click effects:
                /*
                GameObject click = PoolingContronller.Instance.GetClickPool();
                click.transform.position = clickPosition;
                TargetController.Instance.TarGetNow(null);
                isAttack = false;
                GameController.Instance.mainChar.GetComponent<Character>().isStartTuDongLuyenTap = false;
                */
            }
        }
    }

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
