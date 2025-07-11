using System;
using System.IO;
using System.Net;
using System.Text;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

public class GamePreloadManager : MonoBehaviour
{
    private const string PRELOAD_LABEL = "Preload";

    [Header("Server Config")]
    [SerializeField] private string serverUrl = "http://103.249.158.60:2258";
    [SerializeField] private string linkgame;

    [Header("UI Components")]
    public GameObject popupDownload;
    public TMP_Text progressText;
    public Slider progressSlider;
    public TextMeshProUGUI _textDes;
    public Button ok;
    public Button cancel;

    private AsyncOperationHandle downloadHandle;
    private string version = string.Empty;
    private string versionadd = string.Empty;
    private long totalDownloadSize = 0;
    private bool isDownloading = false;

    private async void Start()
    {
        progressText.text = "Đang kiểm tra dữ liệu...";
        progressSlider.value = 0;

        await CheckVersionAndInitAsync();

        totalDownloadSize = await GetDownloadSizeAsync();

        if (totalDownloadSize > 0)
        {
            // Nếu cần hiển thị popup xác nhận tải thì mở block dưới đây
            /*
            _textDes.text = $"Cần tải thêm ({SizeSuffix(totalDownloadSize)}).\n Bạn có muốn tải không?";
            popupDownload.SetActive(true);

            ok.onClick.RemoveAllListeners();
            ok.onClick.AddListener(async () =>
            {
                popupDownload.SetActive(false);
                await StartPreloadAsync();
            });

            cancel.onClick.RemoveAllListeners();
            cancel.onClick.AddListener(() =>
            {
                popupDownload.SetActive(false);
                progressText.text = "Quá trình tải bị huỷ.";
                Application.Quit();
            });
            */
            // Nếu tự động tải:
            await StartPreloadAsync();
        }
        else
        {
            progressText.text = "Dữ liệu đầy đủ. Đang vào game...";
            progressSlider.value = 1;
            await UniTask.Delay(500);
            PlayGame();
        }
    }

    private async UniTask CheckVersionAndInitAsync()
    {
        string link = ConnectHTTP(linkgame);
        if (!string.IsNullOrEmpty(link))
        {
            var listServer = new System.Collections.Generic.List<string>(link.Split(','));
            string[] array = listServer[0].Split(":");
            version = array[3];
            versionadd = array[5];
        }

        string versionFile = Path.Combine(Application.persistentDataPath, "version.txt");
        if (File.Exists(versionFile) && File.ReadAllText(versionFile) != version)
        {
            File.WriteAllText(versionFile, version);
            PlayerPrefs.DeleteAll();
        }
        else if (!File.Exists(versionFile))
        {
            File.WriteAllText(versionFile, version);
        }

        string verAddrFile = Path.Combine(Application.persistentDataPath, "ver.txt");
        if (File.Exists(verAddrFile) && File.ReadAllText(verAddrFile) != versionadd)
        {
            File.WriteAllText(verAddrFile, versionadd);
            Addressables.ClearResourceLocators();
            Addressables.CleanBundleCache();
            Caching.ClearCache();
        }
        else if (!File.Exists(verAddrFile))
        {
            File.WriteAllText(verAddrFile, versionadd);
        }

        Addressables.InternalIdTransformFunc = CustomHost;
        await Addressables.InitializeAsync().ToUniTask();
    }

    private async UniTask<long> GetDownloadSizeAsync()
    {
        var sizeHandle = Addressables.GetDownloadSizeAsync(PRELOAD_LABEL);
        await sizeHandle.ToUniTask();
        long size = sizeHandle.Status == AsyncOperationStatus.Succeeded ? sizeHandle.Result : 0;
        Addressables.Release(sizeHandle);
        return size;
    }

    private async UniTask StartPreloadAsync()
    {
        if (isDownloading) return;

        isDownloading = true;
        progressText.text = "Bắt đầu tải...";
        progressSlider.value = 0;

        downloadHandle = Addressables.DownloadDependenciesAsync(PRELOAD_LABEL, false);

        while (!downloadHandle.IsDone)
        {
            var status = downloadHandle.GetDownloadStatus();
            UpdateProgress(downloadHandle.PercentComplete, status.DownloadedBytes);
            await UniTask.Yield();
        }

        if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
        {
            progressSlider.value = 1f;
            progressText.text = "Tải dữ liệu thành công. Đang vào game...";
            await UniTask.Delay(500);
            PlayGame();
        }
        else
        {
            progressText.text = "Tải dữ liệu thất bại. Vui lòng thử lại.";
        }

        if (downloadHandle.IsValid()) Addressables.Release(downloadHandle);
        isDownloading = false;
    }

    private void UpdateProgress(float percent, long downloadedBytes)
    {
        int percentInt = totalDownloadSize > 0
            ? Mathf.Clamp((int)((downloadedBytes / (double)totalDownloadSize) * 100), 0, 100)
            : 0;

        progressSlider.value = (float)downloadedBytes / totalDownloadSize;
        progressText.text = $"Đang tải: {SizeSuffix(downloadedBytes)} / {SizeSuffix(totalDownloadSize)} ({percentInt}%)";
    }

    private string ConnectHTTP(string link)
    {
        using (WebClient webClient = new WebClient())
        {
            return webClient.DownloadString(link);
        }
    }

    private string CustomHost(IResourceLocation location)
    {
        if (location.InternalId.StartsWith("http"))
        {
            return location.InternalId.Replace("http://103.249.158.60:2258", serverUrl);
        }
        return location.InternalId;
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Login");
    }

    private string SizeSuffix(long value)
    {
        string[] suffixes = { "bytes", "KB", "MB", "GB" };
        int i = 0;
        double doubleValue = value;
        while (doubleValue >= 1024 && i < suffixes.Length - 1)
        {
            doubleValue /= 1024;
            i++;
        }
        return $"{doubleValue:F2} {suffixes[i]}";
    }
}
