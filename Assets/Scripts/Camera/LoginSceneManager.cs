using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UIScripts.SystemUI;

public class LoginSceneManager : MonoBehaviour
{
    // ============================
    //      LOGIN UI MANAGER
    // ============================

    [Header("Login")]
    /// <summary>
    /// Tween di chuyển camera ở màn hình đăng nhập.
    /// </summary>
    private Tween cameraMapMove;

    /// <summary>
    /// Tham chiếu đến camera chính.
    /// </summary>
    [SerializeField] private Camera _mainCamera;

    /// <summary>
    /// Giao diện chính của màn hình đăng nhập.
    /// </summary>
    [SerializeField] private GameObject LoginMain;

    /// <summary>
    /// Panel đổi tài khoản.
    /// </summary>
    [SerializeField] private GameObject ChangeAccCount;

    /// <summary>
    /// Panel tạo nhân vật.
    /// </summary>
    [SerializeField] private GameObject CreateCharacter;

    /// <summary>
    /// Panel chọn server.
    /// </summary>
    [SerializeField] private GameObject SelectSever;

    // ============================
    //      TEXT HIỂN THỊ
    // ============================
    [Header("Text")]

    /// <summary>
    /// Text hiển thị trạng thái kết nối hoặc lỗi.
    /// </summary>
    [SerializeField] private TextMeshProUGUI txt_Status;

    /// <summary>
    /// Text hiển thị tên server hiện tại.
    /// </summary>
    [SerializeField] private TextMeshProUGUI txt_SerVer;

    /// <summary>
    /// Text hiển thị trạng thái kết nối tới server.
    /// </summary>
    [SerializeField] private TextMeshProUGUI txt_StatusConnect;

    /// <summary>
    /// Text hiển thị người dùng đang tiếp tục (ghi nhớ đăng nhập).
    /// </summary>
    [SerializeField] private TextMeshProUGUI txt_UserContinue;

    /// <summary>
    /// Text hiển thị tên nhân vật đang chọn.
    /// </summary>
    [SerializeField] private TextMeshProUGUI nameCharacterSelect;

    // ============================
    //         BUTTON
    // ============================
    [Header("Button")]

    /// <summary>
    /// Icon trạng thái server (màu sắc biểu thị online/offline).
    /// </summary>
    [SerializeField] private Image sever_Status;

    /// <summary>
    /// Nút tiếp tục chơi với tài khoản cũ.
    /// </summary>
    [SerializeField] private Button btn_KeepContinune;

    /// <summary>
    /// Nút đổi tài khoản.
    /// </summary>
    [SerializeField] private Button btn_ChangeAccount;

    /// <summary>
    /// Nút mở panel chọn server.
    /// </summary>
    [SerializeField] private Button btn_Server;

    /// <summary>
    /// Nút quay lại từ chọn server hoặc tạo nhân vật.
    /// </summary>
    [SerializeField] private Button btn_Back;

    /// <summary>
    /// Nút đăng nhập.
    /// </summary>
    [SerializeField] private Button btn_Login;

    /// <summary>
    /// Nút tạo nhân vật.
    /// </summary>
    [SerializeField] private Button btn_Create;

    /// <summary>
    /// Danh sách các nút chọn server.
    /// </summary>
    [SerializeField] private List<Button> btn_ChooseServer;

    // ============================
    //         INPUT FIELD
    // ============================
    [Header("Input")]

    /// <summary>
    /// Input tên người dùng.
    /// </summary>
    public TMP_InputField txt_User;

    /// <summary>
    /// Input mật khẩu.
    /// </summary>
    public TMP_InputField txt_Password;

    /// <summary>
    /// Input đang được chọn hiện tại (dùng để focus hoặc validate).
    /// </summary>
    public TMP_InputField currentInputField;

    /// <summary>
    /// Input đặt tên khi tạo nhân vật.
    /// </summary>
    public TMP_InputField nameCreateChar;

    // ============================
    //         COLOR
    // ============================
    [Header("Color")]

    /// <summary>
    /// Màu mặc định.
    /// </summary>
    private readonly Color defaultColor = Color.white;

    /// <summary>
    /// Màu được chọn hoặc nhấn vào (highlight).
    /// </summary>
    private readonly Color highlightColor = new(0.6549f, 0.9490f, 0.6745f, 1f);

    // ============================
    //           MAP
    // ============================
    [Header("Map")]

    /// <summary>
    /// Map hiện tại đang hiển thị.
    /// </summary>
    public GameObject mapcurrent;

    /// <summary>
    /// Tween chuyển động map.
    /// </summary>
    private Tween map;

    /// <summary>
    /// Panel thông báo chung.
    /// </summary>
    public GameObject pannel;

    /// <summary>
    /// Text hiển thị trong panel.
    /// </summary>
    public TextMeshProUGUI texttp;

    // ============================
    //        CREATE CHARACTER
    // ============================
    [Header("CreateCha")]

    /// <summary>
    /// Nút chọn giới tính Nam.
    /// </summary>
    public Button Male;

    /// <summary>
    /// Nút chọn giới tính Nữ.
    /// </summary>
    public Button FMale;

    /// <summary>
    /// Nút chọn kiểu tóc.
    /// </summary>
    public Button _selectHair;

    /// <summary>
    /// Nút chọn kiểu mắt.
    /// </summary>
    public Button _selectEyes;

    /// <summary>
    /// Tab hiện các kiểu tóc.
    /// </summary>
    public GameObject _tabHair;

    /// <summary>
    /// Tab hiện các kiểu mắt.
    /// </summary>
    public GameObject _tabEyes;

    /// <summary>
    /// Danh sách các nút chọn tóc.
    /// </summary>
    public List<Button> _ListselectHair;

    /// <summary>
    /// Danh sách các nút chọn mắt.
    /// </summary>
    public List<Button> _ListselectEyes;

    /// <summary>
    /// Giới tính nhân vật được chọn (0 = Nam, 1 = Nữ).
    /// </summary>
    public int gender;

    /// <summary>
    /// Kiểu tóc đã chọn (-1 nếu chưa chọn).
    /// </summary>
    public int hair = -1;

    /// <summary>
    /// Kiểu mắt đã chọn (-1 nếu chưa chọn).
    /// </summary>
    public int eyes = -1;


    public static List<string> ListServer = new() { "Vũ trụ 1:103.249.158.70:14445", "Vũ trụ 2:192.168.123.91:14445", "Vũ trụ 3:192.168.123.186:14445" };
    public static LoginSceneManager Instance;
    public static bool HasInstance => Instance != null;

    protected void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        _mainCamera = Camera.main;

        SetupButtonEvents();
        SetupInputFieldEvents();

        txt_Status.text = "Version: " + GameMidlet.VERSION;

        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("TK"))) ;
            //txt_UserContinue.text = "Chơi Tiếp: " + PlayerPrefs.GetString("TK");
    }
    private void Start()
    {
        txt_User.onValueChanged.AddListener(OnUserChanged);
        txt_Password.onValueChanged.AddListener(OnPasswordChanged);
    }

    /// <summary>
    /// Gọi khi người dùng thay đổi nội dung ô nhập tên tài khoản.
    /// Lọc bỏ các ký tự không hợp lệ nếu cần.
    /// </summary>
    /// <param name="value">Chuỗi người dùng vừa nhập.</param>
    private void OnUserChanged(string value)
    {
        string sanitized = SanitizeInput(value);
        if (sanitized != value)
        {
            txt_User.SetTextWithoutNotify(sanitized); // Gán lại mà không gọi lại sự kiện OnValueChanged
        }
    }

    /// <summary>
    /// Gọi khi người dùng thay đổi nội dung ô nhập mật khẩu.
    /// Lọc bỏ các ký tự không hợp lệ nếu cần.
    /// </summary>
    /// <param name="value">Chuỗi người dùng vừa nhập.</param>
    private void OnPasswordChanged(string value)
    {
        string sanitized = SanitizeInput(value);
        if (sanitized != value)
        {
            txt_Password.SetTextWithoutNotify(sanitized);
        }
    }



    private void Update()
    {     
        ShowStatusGameSever();

        if (Input.GetKeyDown(KeyCode.Tab))
            SwitchInputField();
        if(Input.GetKeyDown(KeyCode.Return)|| Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (LoginMain.activeInHierarchy)
            {
                StartGame();
            }
            if (CreateCharacter.activeInHierarchy)
            {
                btn_Create.onClick.Invoke();
            }
            if (ChangeAccCount.activeInHierarchy)
            {
                Login();
            }
        }
    }

    /// <summary>
    /// Gán các sự kiện <c>onClick</c> cho toàn bộ các nút trên UI: đăng nhập, chọn giới tính, tạo nhân vật, chuyển tab, v.v.
    /// </summary>
    /// <remarks>
    /// - Gán sự kiện cho các nút:
    ///     - <c>btn_KeepContinune</c>: tiếp tục vào game.
    ///     - <c>btn_ChangeAccount</c>: hiển thị UI đăng nhập.
    ///     - <c>btn_Back</c>: quay lại giao diện trước.
    ///     - <c>btn_Login</c>: thực hiện đăng nhập.
    ///     - <c>btn_Server</c>: chọn server.
    /// - Gán sự kiện chọn giới tính:
    ///     - Khi chọn Nam/Nữ sẽ đổi màu để phản hồi UI và gán giá trị `gender`.
    /// - Gán sự kiện chọn tab tóc và mắt.
    /// - Gán sự kiện chọn kiểu tóc / kiểu mắt từ danh sách nút.
    /// - Nút <c>btn_Create</c> sẽ:
    ///     - Kiểm tra tên nhân vật hợp lệ.
    ///     - Gửi lệnh tạo nhân vật đến server nếu hợp lệ.
    /// </remarks>
    private void SetupButtonEvents()
    {
        // Gán các sự kiện cơ bản
        btn_KeepContinune.onClick.AddListener(StartGame);
        btn_ChangeAccount.onClick.AddListener(ShowLogin);
        btn_Back.onClick.AddListener(BackToSelection);
        btn_Login.onClick.AddListener(Login);
        btn_Server.onClick.AddListener(ChooseSerVer);

        // Sự kiện chọn giới tính: Nam
        Male.onClick.AddListener(() =>
        {
            gender = 0;
            Image image = Male.GetComponent<Image>();
            Image image1 = FMale.GetComponent<Image>();
            image.color = ReadColor.FromHex(ReadColor.Green);
            image1.color = ReadColor.FromHex(ReadColor.White);
        });

        // Sự kiện chọn giới tính: Nữ
        FMale.onClick.AddListener(() =>
        {
            gender = 1;
            Image image = Male.GetComponent<Image>();
            Image image1 = FMale.GetComponent<Image>();
            image1.color = ReadColor.FromHex(ReadColor.Green);
            image.color = ReadColor.FromHex(ReadColor.White);
        });

        // Mở tab chọn tóc
        _selectHair.onClick.AddListener(() => SwitchTabHair());

        // Mở tab chọn mắt
        _selectEyes.onClick.AddListener(() => SwitchTabEyes());

        // Sự kiện chọn kiểu tóc
        for (int i = 0; i < _ListselectHair.Count; i++)
        {
            int c = i;
            _ListselectHair[i].onClick.AddListener(() => SelectHair(c));
        }

        // Sự kiện chọn kiểu mắt
        for (int i = 0; i < _ListselectEyes.Count; i++)
        {
            int c = i;
            _ListselectEyes[i].onClick.AddListener(() => SelectEye(c));
        }

        // Tạo nhân vật
        btn_Create.onClick.AddListener(() =>
        {
            string name = nameCreateChar.text;

            if (string.IsNullOrEmpty(name))
            {
                ActiveThongBao("Bạn cần nhập tên nhân vật!");
                return;
            }

            if (name.Length is < 5 or > 10)
            {
                ActiveThongBao("Tên nhân vật từ 5 đến 10 ký tự!");
                return;
            }

            GameServer.gI().CreateChar(name, gender, hair, eyes);
        });
    }


    /// <summary>
    /// Gán sự kiện chọn và bỏ chọn cho các ô nhập liệu (InputField),
    /// giúp thay đổi màu sắc để phản hồi trực quan khi người dùng tương tác.
    /// </summary>
    /// <remarks>
    /// - Khi người dùng chọn vào ô nhập liệu (onSelect), màu sẽ chuyển thành <c>highlightColor</c>.
    /// - Khi bỏ chọn (onDeselect), màu sẽ trở lại <c>defaultColor</c>.
    /// - Gán mặc định <c>currentInputField</c> là <c>txt_User</c>.
    /// </remarks>
    private void SetupInputFieldEvents()
    {
        txt_User.onSelect.AddListener(_ => ChangeInputFieldColor(txt_User, highlightColor));
        txt_User.onDeselect.AddListener(_ => ChangeInputFieldColor(txt_User, defaultColor));
        txt_Password.onSelect.AddListener(_ => ChangeInputFieldColor(txt_Password, highlightColor));
        txt_Password.onDeselect.AddListener(_ => ChangeInputFieldColor(txt_Password, defaultColor));

        currentInputField = txt_User;
    }


    /// <summary>
    /// Kích hoạt giao diện đăng nhập, ẩn các panel khác và kiểm tra xem có tài khoản cũ không.
    /// </summary>
    /// <remarks>
    /// - Hiển thị panel <c>LoginMain</c>.
    /// - Ẩn <c>CreateCharacter</c> và <c>ChangeAccCount</c>.
    /// - Nếu tồn tại tài khoản cũ trong PlayerPrefs ("TK") → hiển thị nút "Chơi tiếp".
    /// </remarks>
    public void ActiveLogin()
    {
        LoginMain.SetActive(true);
        CreateCharacter.SetActive(false);
        ChangeAccCount.SetActive(false);

        bool hasTK = !string.IsNullOrEmpty(PlayerPrefs.GetString("TK"));
        btn_KeepContinune.gameObject.SetActive(hasTK);
    }

    /// <summary>
    /// Hiển thị panel thông báo với nội dung cụ thể.
    /// </summary>
    /// <param name="text">Chuỗi văn bản sẽ hiển thị trong panel thông báo.</param>
    public void ActiveThongBao(string text)
    {
        texttp.text = text;
        pannel.SetActive(true);
    }


    /// <summary>
    /// Tắt panel chọn server, ngắt kết nối hiện tại và chọn server mới theo chỉ số.
    /// </summary>
    /// <param name="i">Chỉ số server trong danh sách <c>ListServer</c>.</param>
    /// <remarks>
    /// - Gọi <see cref="GameServer.Shutdown"/> để đảm bảo ngắt kết nối trước khi chọn server mới.
    /// - Sau đó gọi <see cref="ActiveServer"/> để cấu hình địa chỉ server mới.
    /// </remarks>
    public void SetServer(int i)
    {
        SelectSever.SetActive(false);
        GameServer.gI().Shutdown();
        ActiveServer(i);
    }


    /// <summary>
    /// Cập nhật thông tin server được chọn và lưu cấu hình vào PlayerPrefs.
    /// </summary>
    /// <param name="i">Chỉ số server trong danh sách <c>ListServer</c>.</param>
    /// <remarks>
    /// - Cập nhật IP và Port của <see cref="GameMidlet"/> từ danh sách server.
    /// - Hiển thị tên server trên UI.
    /// - Lưu lại thông tin server vào PlayerPrefs để sử dụng cho lần tiếp theo.
    /// </remarks>
    public void ActiveServer(int i)
    {
        string[] array = ListServer[i].Split(':');
        txt_SerVer.text = "Máy Chủ: " + array[0];
        GameMidlet.IP = array[1];
        GameMidlet.PORT = int.Parse(array[2]);

        PlayerPrefs.SetString("NameServer", array[0]);
        PlayerPrefs.SetString("Host", GameMidlet.IP);
        PlayerPrefs.SetInt("Port", GameMidlet.PORT);
    }


    public void ChooseSerVer()
    {
        SelectSever.SetActive(true);
        
    }

    private void ChangeInputFieldColor(TMP_InputField inputField, Color color)
    {
        var colors = inputField.colors;
        colors.normalColor = color;
        colors.selectedColor = color;
        inputField.colors = colors;
    }

    public void SwitchInputField()
    {
        currentInputField = (currentInputField == txt_User) ? txt_Password : txt_User;
        currentInputField.Select();
    }

    public void LoginSuccess()
    {
        Invoke(nameof(LoadScenceMain), 1f);
    }

    private void LoadScenceMain()
    {
        SceneManager.LoadScene("Main");
    }

    private void ShowStatusGameSever()
    {
        Color statusColor = Session.gI().Status switch
        {
            0 or 4 => Color.red,
            1 => Color.yellow,
            2 => Color.green,
            _ => Color.grey
        };
        sever_Status.color = statusColor;
    }

    /// <summary>
    /// Kích hoạt giao diện tạo nhân vật và chuyển camera về vị trí mặc định.
    /// </summary>
    /// <remarks>
    /// - Đưa camera về vị trí trung tâm (0, 0, -10).
    /// - Hiển thị panel <c>CreateCharacter</c>.
    /// - Ẩn các panel <c>LoginMain</c> và <c>ChangeAccCount</c>.
    /// </remarks>
    public void ActiveCreateCharacter()
    {
        _mainCamera.transform.position = new Vector3(0, 0, -10);
        CreateCharacter.SetActive(true);
        LoginMain.SetActive(false);
        ChangeAccCount.SetActive(false);
        SwitchTabHair();
    }


    /// <summary>
    /// Hiển thị giao diện đăng nhập tài khoản thay vì giao diện chính.
    /// </summary>
    /// <remarks>
    /// - Ẩn <c>LoginMain</c>, hiển thị <c>ChangeAccCount</c>.
    /// - Nếu một input field hiện đang được focus, tự động chọn lại nó để người dùng tiếp tục nhập.
    /// </remarks>
    private void ShowLogin()
    {
        LoginMain.SetActive(false);
        ChangeAccCount.SetActive(true);

        if (currentInputField != null)
        {
            currentInputField.Select();
            EventSystem.current.SetSelectedGameObject(currentInputField.gameObject, null);
        }
    }


    public void BackToSelection()
    {
        txt_User.text = "";
        txt_Password.text = "";
    }

    private void Login()
    {
      /*  ActiveThongBao("Tài khoản hoặc mật khẩu chỉ được từ 5-10 ký tự.");
        txt_User.text = "";
        txt_Password.text = "";*/     
        LoginMain.SetActive(true);
        ChangeAccCount.SetActive(false);
        PlayerPrefs.SetString("TK", txt_User.text);
        PlayerPrefs.SetString("MK", txt_Password.text);
        txt_UserContinue.text = "Chơi Tiếp: " + PlayerPrefs.GetString("TK");
        btn_KeepContinune.gameObject.SetActive(true);
    }

    private void StartGame()
    {
        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("TK")))
        {           
            GameServer.gI().Login(PlayerPrefs.GetString("TK"), PlayerPrefs.GetString("MK"));
            GameServer.gI().clientOk();
        }
        else
        {
            ShowLogin();
        }
    }

    private string SanitizeInput(string input)
    {
        char[] sanitized = input.ToLower().ToCharArray();
        sanitized = Array.FindAll(sanitized, c => char.IsLetterOrDigit(c) || c == '.' || c == '@');
        return new string(sanitized);
    }
    //createChar
    /// <summary>
    /// Mở tab chọn kiểu tóc và đóng tab chọn mắt.
    /// Đồng thời cập nhật màu sắc của các nút để phản hồi trạng thái tab.
    /// </summary>
    public void SwitchTabHair()
    {
        _tabHair.SetActive(true);
        _tabEyes.SetActive(false);

        Image image = _selectHair.GetComponent<Image>();
        Image image1 = _selectEyes.GetComponent<Image>();

        image.color = ReadColor.FromHex(ReadColor.Green);  // tab tóc được chọn
        image1.color = ReadColor.FromHex(ReadColor.White); // tab mắt không được chọn
    }

    /// <summary>
    /// Mở tab chọn mắt và đóng tab chọn kiểu tóc.
    /// Đồng thời cập nhật màu sắc của các nút để phản hồi trạng thái tab.
    /// </summary>
    public void SwitchTabEyes()
    {
        _tabHair.SetActive(false);
        _tabEyes.SetActive(true);

        Image image = _selectHair.GetComponent<Image>();
        Image image1 = _selectEyes.GetComponent<Image>();

        image1.color = ReadColor.FromHex(ReadColor.Green);  // tab mắt được chọn
        image.color = ReadColor.FromHex(ReadColor.White);   // tab tóc không được chọn
    }

    /// <summary>
    /// Chọn kiểu tóc theo chỉ số và cập nhật màu sắc cho các nút tóc tương ứng.
    /// </summary>
    /// <param name="x">Chỉ số kiểu tóc được chọn trong danh sách.</param>
    public void SelectHair(int x)
    {
        hair = x;

        for (int i = 0; i < _ListselectHair.Count; i++)
        {
            Image image = _ListselectHair[i].GetComponent<Image>();
            image.color = (i == x)
                ? ReadColor.FromHex(ReadColor.Green)
                : ReadColor.FromHex(ReadColor.White);
        }
    }

    /// <summary>
    /// Chọn kiểu mắt theo chỉ số và cập nhật màu sắc cho các nút mắt tương ứng.
    /// </summary>
    /// <param name="x">Chỉ số kiểu mắt được chọn trong danh sách.</param>
    public void SelectEye(int x)
    {
        eyes = x;

        for (int i = 0; i < _ListselectEyes.Count; i++)
        {
            Image image = _ListselectEyes[i].GetComponent<Image>();
            image.color = (i == x)
                ? ReadColor.FromHex(ReadColor.Green)
                : ReadColor.FromHex(ReadColor.White);
        }
    }

}
