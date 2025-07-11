using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public class FileDownloader
{
    public string FileUrl { get; private set; }
    public string SavePath { get; private set; }
    public float DownloadProgress { get; private set; }

    private bool _isCancelled;

    /// <summary>
    /// Tạo một downloader mới với URL và tên file lưu
    /// </summary>
    public FileDownloader(string url, string fileName)
    {
        FileUrl = url;
        SavePath = Path.Combine(Application.persistentDataPath, fileName);
    }

    /// <summary>
    /// Bắt đầu tải file, có callback progress và hoàn tất
    /// </summary>
    public async UniTask<bool> StartDownloadAsync(Action<float> onProgress = null, Action<string> onComplete = null)
    {
        _isCancelled = false;

        using (UnityWebRequest request = UnityWebRequest.Get(FileUrl))
        {
            request.downloadHandler = new DownloadHandlerFile(SavePath);

            var operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                if (_isCancelled)
                {
                    request.Abort();
                    Debug.LogWarning("Download cancelled.");
                    return false;
                }

                DownloadProgress = request.downloadProgress;
                onProgress?.Invoke(DownloadProgress);
                await UniTask.Yield();
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Download failed: {request.error}");
                return false;
            }

            Debug.Log($"Tải thành công: {SavePath}");
            onComplete?.Invoke(SavePath);
            return true;
        }
    }

    /// <summary>
    /// Hủy tiến trình tải (nếu đang chạy)
    /// </summary>
    public void CancelDownload()
    {
        _isCancelled = true;
    }

    /// <summary>
    /// Xóa file đã tải
    /// </summary>
    public void DeleteDownloadedFile()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("Đã xóa file tải về.");
        }
    }
}
