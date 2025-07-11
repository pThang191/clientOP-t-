using Cysharp.Threading.Tasks;
using System.IO;
using UnityEngine;

public class LoadData : MonoBehaviour
{
    private FileDownloader _downloader;
    public string url;
    private async UniTaskVoid Start()
    {
        
        string fileName = "Windowqq.bundle";

        _downloader = new FileDownloader(url, fileName);

        bool success = await _downloader.StartDownloadAsync(
            progress => Debug.Log($"Tải: {(progress * 100f):0.00}%"),
            path => Debug.Log($"Tải xong: {path}")
        );

        if (success)
        {
            // Có thể dùng path để load AssetBundle nếu cần
            string fullPath = Path.Combine(Application.persistentDataPath, fileName);
            Debug.Log("File nằm ở: " + fullPath);
        }
    }

}
