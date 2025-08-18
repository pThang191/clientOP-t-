using UnityEngine;
using UnityEditor;
using System.IO;
using UIScripts.SystemUI;

public class SpriteImporterTool : EditorWindow
{
    private const int JPG_QUALITY = 98; // chất lượng khi ghi đè JPG
    private string _folderAssetPath = "Assets"; // thư mục mặc định

    [MenuItem("Pirate/Tools/Auto Cut Sprites")]
    public static void ShowWindow()
    {
        GetWindow<SpriteImporterTool>("Auto Sprite Import (Folder)");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Thư mục nguồn (trong Project):", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Chọn một thư mục trong Project (Assets/...). Tool sẽ quét toàn bộ PNG/JPG, crop về bội số của 4 (nếu cần), ghi đè file, rồi áp dụng import settings.", MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.SelectableLabel(_folderAssetPath, GUILayout.Height(18));
            if (GUILayout.Button("Chọn thư mục...", GUILayout.Width(140)))
            {
                // mở hộp thoại pick thư mục (absolute), sau đó chuyển về asset path
                var abs = EditorUtility.OpenFolderPanel("Chọn thư mục trong Project", Application.dataPath, "");
                if (!string.IsNullOrEmpty(abs))
                {
                    if (!abs.Replace('\\', '/').StartsWith(Application.dataPath.Replace('\\', '/')))
                    {
                        EditorUtility.DisplayDialog("Sai thư mục", "Vui lòng chọn thư mục nằm trong Assets của Project.", "OK");
                    }
                    else
                    {
                        _folderAssetPath = "Assets" + abs.Replace('\\', '/').Substring(Application.dataPath.Replace('\\', '/').Length);
                    }
                }
            }
        }

        GUILayout.Space(8);
        if (GUILayout.Button("Run"))
        {
            ProcessFolder(_folderAssetPath);
        }
    }

    private static bool IsImagePath(string path)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return ext == ".png" || ext == ".jpg" || ext == ".jpeg";
    }

    private static void ProcessFolder(string folderAssetPath)
    {
        if (string.IsNullOrEmpty(folderAssetPath) || !AssetDatabase.IsValidFolder(folderAssetPath))
        {
            EditorUtility.DisplayDialog("Lỗi", "Thư mục không hợp lệ: " + folderAssetPath, "OK");
            return;
        }

        // Lấy tất cả file dưới dạng absolute path để ghi đè dễ dàng
        string absFolder = Application.dataPath.Substring(0, Application.dataPath.Length - "Assets".Length) + folderAssetPath;
        absFolder = absFolder.Replace('\\', '/');

        var files = Directory.GetFiles(absFolder, "*.*", SearchOption.AllDirectories);
        int totalImages = 0;
        foreach (var f in files)
        {
            if (IsImagePath(f)) totalImages++;
        }

        if (totalImages == 0)
        {
            EditorUtility.DisplayDialog("Lỗi", $"⚠️ Không tìm thấy ảnh PNG/JPG trong thư mục: {folderAssetPath}","OK" );
            return;
        }

        int processed = 0;
        try
        {
            foreach (var absPath in files)
            {
                if (!IsImagePath(absPath)) continue;

                processed++;
                string display = $"Xử lý ({processed}/{totalImages})\n{absPath}";
                float progress = (float)processed / totalImages;
                EditorUtility.DisplayProgressBar("Auto Sprite Import", display, progress);

                string relAssetPath = AbsToAssetPath(absPath);
                if (string.IsNullOrEmpty(relAssetPath)) continue;

                // 1) Đọc bytes -> Texture2D
                byte[] bytes = File.ReadAllBytes(absPath);
                if (bytes == null || bytes.Length == 0) { Debug.LogError("Không đọc được file: " + absPath); continue; }

                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!tex.LoadImage(bytes, markNonReadable: false))
                {
                    Debug.LogError("LoadImage thất bại: " + absPath);
                    Object.DestroyImmediate(tex);
                    continue;
                }

                // 2) Crop về bội số của 4 (nếu cần)
                int newW = tex.width - (tex.width % 4);
                int newH = tex.height - (tex.height % 4);
                bool cropped = false;

                Texture2D outTex = tex;
                if (newW <= 0 || newH <= 0)
                {
                    Debug.LogWarning($"Bỏ qua (kích thước quá nhỏ sau khi chia 4): {relAssetPath} ({tex.width}x{tex.height})");
                }
                else if (newW != tex.width || newH != tex.height)
                {
                    outTex = new Texture2D(newW, newH, TextureFormat.RGBA32, false);
                    var pixels = tex.GetPixels(0, 0, newW, newH);
                    outTex.SetPixels(pixels);
                    outTex.Apply(false, false);
                    cropped = true;
                }

                // 3) Ghi đè lên file gốc (PNG/JPG theo phần mở rộng)
                string ext = Path.GetExtension(absPath).ToLowerInvariant();
                byte[] outBytes = null;
                if (ext == ".png")
                {
                    outBytes = outTex.EncodeToPNG();
                }
                else // .jpg / .jpeg
                {
                    outBytes = outTex.EncodeToJPG(JPG_QUALITY);
                }

                if (outBytes != null && outBytes.Length > 0)
                {
                    File.WriteAllBytes(absPath, outBytes);
                }
                else
                {
                    Debug.LogError("Mã hóa ảnh thất bại (Encode) cho: " + relAssetPath);
                }

                // Giải phóng texture tạm
                if (outTex != tex) Object.DestroyImmediate(outTex);
                Object.DestroyImmediate(tex);

                // 4) Áp dụng import settings & nén DXT5Crunched cho Standalone
                ApplyImporterSettings(relAssetPath);

                if (cropped)
                {
                    Debug.Log($"✂️ Đã crop về bội số của 4 và áp dụng import: {relAssetPath}");
                }
                else
                {
                    Debug.Log($"✅ Kích thước đã hợp lệ (bội số 4). Đã áp dụng import: {relAssetPath}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
        }

        Debug.Log($"🎉 Hoàn tất. Đã xử lý {processed}/{totalImages} ảnh trong: {folderAssetPath}");
    }

    private static string AbsToAssetPath(string absPath)
    {
        absPath = absPath.Replace('\\', '/');
        string dataPath = Application.dataPath.Replace('\\', '/');
        if (!absPath.StartsWith(dataPath)) return null;
        return "Assets" + absPath.Substring(dataPath.Length);
    }

    private static void ApplyImporterSettings(string assetPath)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;

        // Loại Sprite
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 100;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePivot = new Vector2(0.5f, 0.5f);
        importer.alphaIsTransparency = true;

        // Advanced
        importer.sRGBTexture = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;

        // Tính max size theo ảnh thực tế (đọc lại từ file)
        try
        {
            byte[] bytes = File.ReadAllBytes(Application.dataPath.Substring(0, Application.dataPath.Length - "Assets".Length) + assetPath);
            var tmp = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (tmp.LoadImage(bytes, markNonReadable: true))
            {
                int maxSize = Mathf.NextPowerOfTwo(Mathf.Max(tmp.width, tmp.height));
                importer.maxTextureSize = Mathf.Clamp(maxSize, 32, 16384);
            }
            Object.DestroyImmediate(tmp);
        }
        catch { /* ignore */ }

        // Nền tảng Standalone: DXT5Crunched chất lượng 100
        var standalone = new TextureImporterPlatformSettings
        {
            name = "Standalone",
            overridden = true,
            maxTextureSize = importer.maxTextureSize,
            format = TextureImporterFormat.DXT5Crunched,
            compressionQuality = 100,
            allowsAlphaSplitting = false,
            crunchedCompression = true
        };
        importer.SetPlatformTextureSettings(standalone);

        EditorUtility.SetDirty(importer);
        importer.SaveAndReimport();
    }
}
