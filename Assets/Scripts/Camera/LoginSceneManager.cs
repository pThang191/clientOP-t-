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
    [Header("Login")]
    private Tween cameraMapMove;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private GameObject LoginMain, ChangeAccCount, CreateCharacter, SelectSever;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI txt_Status, txt_SerVer, txt_StatusConnect, txt_UserContinue, nameCharacterSelect;

    [Header("Button")]
    [SerializeField] private Image sever_Status;
    [SerializeField] private Button btn_KeepContinune, btn_ChangeAccount, btn_Server, btn_Back, btn_Login, btn_Create;
    [SerializeField] private List<Button>  btn_ChooseServer;

    [Header("Input")]
    public TMP_InputField txt_User, txt_Password, currentInputField;
    public TMP_InputField nameCreateChar;

    [Header("Color")]
    private readonly Color defaultColor = Color.white;
    private readonly Color highlightColor = new(0.6549f, 0.9490f, 0.6745f, 1);

    [Header("Map")]
    public GameObject mapcurrent;
    private Tween map;
    public GameObject pannel;
    public TextMeshProUGUI texttp;
    [Header("CreateCha")]
    public Button Male;
    public Button FMale;
    public Button _selectHair;
    public Button _selectEyes;
    public GameObject _tabHair;
    public GameObject _tabEyes;
    public List<Button> _ListselectHair;
    public List<Button> _ListselectEyes;
    public int gender;
    public int hair=-1;
    public int eyes=-1;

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

        if (!string.IsNullOrEmpty(PlayerPrefs.GetString("TK")))
            txt_UserContinue.text = "Chơi Tiếp: " + PlayerPrefs.GetString("TK");
    }
    private void Start()
    {
        txt_User.onValueChanged.AddListener(OnUserChanged);
        txt_Password.onValueChanged.AddListener(OnPasswordChanged);
    }

    private void OnUserChanged(string value)
    {
        string sanitized = SanitizeInput(value);
        if (sanitized != value)
        {
            txt_User.SetTextWithoutNotify(sanitized); 
        }
    }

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
    }

    private void SetupButtonEvents()
    {
        btn_KeepContinune.onClick.AddListener(StartGame);
        btn_ChangeAccount.onClick.AddListener(ShowLogin);
        btn_Back.onClick.AddListener(BackToSelection);
        btn_Login.onClick.AddListener(Login);
        btn_Server.onClick.AddListener(ChooseSerVer);
        Male.onClick.AddListener(() =>
        {
            gender = 0;
            Image image = Male.GetComponent<Image>();
            Image image1 = FMale.GetComponent<Image>();
            image.color = ReadColor.FromHex(ReadColor.Green);
            image1.color = ReadColor.FromHex(ReadColor.White);
        }

        );

        FMale.onClick.AddListener(() => {
            gender = 1;
            Image image = Male.GetComponent<Image>();
            Image image1 = FMale.GetComponent<Image>();
            image1.color = ReadColor.FromHex(ReadColor.Green);
            image.color = ReadColor.FromHex(ReadColor.White);
        } );
        _selectHair.onClick.AddListener(() => SwitchTabHair());
        _selectEyes.onClick.AddListener(() => SwitchTabEyes());
        for(int i = 0; i < _ListselectHair.Count; i++)
        {
            int c = i;
            _ListselectHair[i].onClick.AddListener(
                () =>
                SelectHair(c)
             );

        }
        for (int i = 0; i < _ListselectEyes.Count; i++)
        {
            int c = i;
            _ListselectEyes[i].onClick.AddListener(() => SelectEye(c));
        }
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

    private void SetupInputFieldEvents()
    {
        txt_User.onSelect.AddListener(_ => ChangeInputFieldColor(txt_User, highlightColor));
        txt_User.onDeselect.AddListener(_ => ChangeInputFieldColor(txt_User, defaultColor));
        txt_Password.onSelect.AddListener(_ => ChangeInputFieldColor(txt_Password, highlightColor));
        txt_Password.onDeselect.AddListener(_ => ChangeInputFieldColor(txt_Password, defaultColor));

        currentInputField = txt_User;
    }

    public void ActiveLogin()
    {
        LoginMain.SetActive(true);
        CreateCharacter.SetActive(false);
        ChangeAccCount.SetActive(false);

        bool hasTK = !string.IsNullOrEmpty(PlayerPrefs.GetString("TK"));
        txt_UserContinue.text = hasTK ? "Chơi Tiếp: " + PlayerPrefs.GetString("TK") : "";
        btn_KeepContinune.gameObject.SetActive(hasTK);
    }

    public void ActiveThongBao(string text)
    {
        texttp.text = text;
        pannel.SetActive(true);
    }

    public void SetServer(int i)
    {
        SelectSever.SetActive(false);
        GameServer.gI().Shutdown();
        ActiveServer(i);
    }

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
        for (int i = 0; i < btn_ChooseServer.Count; i++)
            btn_ChooseServer[i].gameObject.SetActive(i < ListServer.Count);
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

    public void ActiveCreateCharacter()
    {
        _mainCamera.transform.position = new Vector3(0, 0, -10);
        CreateCharacter.SetActive(true);
        LoginMain.SetActive(false);
        ChangeAccCount.SetActive(false);
    }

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
    public void SwitchTabHair()
    {
        _tabHair.SetActive(true);
        _tabEyes.SetActive(false);
        Image image= _selectHair.GetComponent<Image>();
        Image image1= _selectEyes.GetComponent<Image>();
        image.color = ReadColor.FromHex(ReadColor.Green);
        image1.color = ReadColor.FromHex(ReadColor.White);
    }
    public void SwitchTabEyes()
    {
        _tabHair.SetActive(false);
        _tabEyes.SetActive(true);
        Image image = _selectHair.GetComponent<Image>();
        Image image1 = _selectEyes.GetComponent<Image>();
        image1.color = ReadColor.FromHex(ReadColor.Green);
        image.color = ReadColor.FromHex(ReadColor.White);
    }
    public void SelectHair(int x)
    {
        hair = x;
        for(int i = 0; i < _ListselectHair.Count; i++)
        {
            if (i == x)
            {
                Image image= _ListselectHair[i].GetComponent<Image>();
                image.color=ReadColor.FromHex(ReadColor.Green);
            }
            else
            {
                Image image = _ListselectHair[i].GetComponent<Image>();
                image.color = ReadColor.FromHex(ReadColor.White);
            }
        }
    }
    public void SelectEye(int x)
    {
        eyes = x;
        for (int i = 0; i < _ListselectEyes.Count; i++)
        {
            if (i == x)
            {
                Image image = _ListselectEyes[i].GetComponent<Image>();
                image.color = ReadColor.FromHex(ReadColor.Green);
            }
            else
            {
                Image image = _ListselectEyes[i].GetComponent<Image>();
                image.color = ReadColor.FromHex(ReadColor.White);
            }
        }
    }
}
