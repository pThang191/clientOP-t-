using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using UnityEngine;
using TMPro;
using System;
public class Main : Singleton<Main>
{
    [SerializeField] private string linkgame;
    [SerializeField] private string kwolteam;
    [SerializeField] private string iwolteam;
    [SerializeField] private TextMeshProUGUI m_textload;
    public static Main main;
    public static bool started;
    public static string mainThreadName;
    private int count;
    private bool isRun;
    [SerializeField] public short Bundle;
    public GameObject logo;
    private string names = string.Empty;
    private string version = string.Empty;
    private string url = "";
    private static int counttime;
    protected override void Awake()
    {
        if (started) return;
        if (Thread.CurrentThread.Name != "Main")
        {
            Thread.CurrentThread.Name = "Main";
        }
        //string link = connectHTTP(linkgame);
       /* if (link != null)
        {
            LoginSceneManager.ListServer = new List<string>(link.Split(','));
            List<string> ListServer = new List<string>(link.Split(','));
            string[] array = ListServer[0].Split(":");
            version = array[3];
            GameMidlet.VERSION = version;
            names = array[4];
        }*/
        //logo.SetActive(true);
        mainThreadName = Thread.CurrentThread.Name;
        started = true;
        base.enabled = true;
        main = this;
        DontDestroyOnLoad(this);
        QualitySettings.vSyncCount = 1;
        Input.multiTouchEnabled = true;

        //#if UNITY_ANDROID
        //        Input.multiTouchEnabled = true;
        //#endif
    }

    private string bundleUrl;

    protected  void Start()
    {

        string versionew = Path.Combine(Application.persistentDataPath, "version.txt");

        if (File.Exists(versionew))
        {
            if (File.ReadAllText(versionew) != version)
            {
                File.Delete(versionew);
                PlayerPrefs.DeleteAll();
            }

        }
        else
        {
            File.WriteAllText(versionew, version);
            PlayerPrefs.DeleteAll();
        }
        StartGame();
    }

    public bool IsIphone()
    {
        if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
        {
            return true;
        }
        return false;
    }
    private void StartGame()
    {
        Session.gI().SetHandler(GameServer.gI());
        Session.gI().Connect("14.225.205.248", GameMidlet.PORT);

    }
    public void setsizeChange()
    {
        if (!isRun)
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
            Application.targetFrameRate = 60;
            base.useGUILayout = false;
            if (main == null)
            {
                main = this;
            }
            isRun = true;
            Screen.fullScreen = false;

        }
    }
    protected  void FixedUpdate()
    {
        if (GameController.HasInstance) GameController.Instance.DoFixedUpdate();
    }
    private static bool start = false;
    protected void Update() {
        count++;
        if (count >= 10) {
            GameServer.gI().DoUpdate();
            setsizeChange();
            if (GameController.Instance != null) {
                GameController.Instance.DoUpdate();
                //InputController.Instance.DoUpdate();
            }
        }
    }
    public static string connectHTTP(string link)
    {
        using (WebClient webClient = new WebClient())
        {
            return webClient.DownloadString(link);
        }
    }
    protected  void OnApplicationPause(bool pause)
    {
        if (IsIphone() && GameController.HasInstance)
        {
           
        }
    }

    protected  void OnApplicationQuit()
    {
        GameServer.gI().Shutdown();
        if (!IsIphone())
        {
            Application.Quit();
        }
    }
    public long currentTimeMillis()
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (DateTime.UtcNow.Ticks - dateTime.Ticks) / 10000;
    }
}