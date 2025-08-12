// Assets/Editor/ImageFolderAutoSlicer.cs
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ImageFolderAutoSlicer : EditorWindow
{
    [Serializable]
    private class ImportState
    {
        public bool wasReadable;
        public TextureImporterCompression compression;
        public TextureImporterType textureType;
        public TextureImporterNPOTScale npotScale;
        public bool sRGBTexture;
        public bool alphaIsTransparency;
        public TextureImporterShape textureShape;
        public bool isSprite;
        public SpriteImportMode spriteImportMode;
    }

    // -------- UI fields --------
    private string sourceFolder = "Assets";
    private string outputFolder = "Assets/Sliced";
    private bool recursive = true;
    private int maxSize = 2048;        // cạnh tối đa cho từng mảnh
    private int alignMultiple = 4;     // căn bội số 4
    private bool overwriteOutput = true;
    private bool keepFolderStructure = false;

    private Vector2 scroll;
    private string[] foundImages = Array.Empty<string>();
    private string log = "";

    [MenuItem("Pirate/Tools/Folder Auto Slicer")]
    public static void Open()
    {
        var win = GetWindow<ImageFolderAutoSlicer>();
        win.titleContent = new GUIContent("Folder Auto Slicer");
        win.minSize = new Vector2(540, 420);
        win.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("📁 Thư mục & Tuỳ chọn", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        sourceFolder = EditorGUILayout.TextField("Thư mục nguồn (Assets/...)", sourceFolder);
        if (GUILayout.Button("Chọn...", GUILayout.Width(80)))
        {
            var picked = EditorUtility.OpenFolderPanel("Chọn thư mục nguồn", Application.dataPath, "");
            if (!string.IsNullOrEmpty(picked))
            {
                var rel = ToProjectRelativePath(picked);
                if (rel.StartsWith("Assets"))
                    sourceFolder = rel;
                else
                    EditorUtility.DisplayDialog("Thư mục không hợp lệ",
                        "Vui lòng chọn thư mục NẰM TRONG dự án (bắt đầu bằng 'Assets').", "OK");
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        outputFolder = EditorGUILayout.TextField("Thư mục xuất (Assets/...)", outputFolder);
        if (GUILayout.Button("Chọn...", GUILayout.Width(80)))
        {
            var picked = EditorUtility.OpenFolderPanel("Chọn thư mục xuất", Application.dataPath, "");
            if (!string.IsNullOrEmpty(picked))
            {
                var rel = ToProjectRelativePath(picked);
                if (rel.StartsWith("Assets"))
                    outputFolder = rel;
                else
                    EditorUtility.DisplayDialog("Thư mục không hợp lệ",
                        "Vui lòng chọn thư mục NẰM TRONG dự án (bắt đầu bằng 'Assets').", "OK");
            }
        }
        EditorGUILayout.EndHorizontal();

        recursive = EditorGUILayout.ToggleLeft("Quét đệ quy (bao gồm thư mục con)", recursive);
        keepFolderStructure = EditorGUILayout.ToggleLeft("Giữ cấu trúc thư mục khi xuất", keepFolderStructure);
        overwriteOutput = EditorGUILayout.ToggleLeft("Ghi đè nếu file đã tồn tại", overwriteOutput);

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("⚙️ Tham số cắt", EditorStyles.boldLabel);
        maxSize = Mathf.Max(4, EditorGUILayout.IntField("Kích thước tối đa (mỗi mảnh)", maxSize));
        alignMultiple = Mathf.Max(1, EditorGUILayout.IntField("Căn theo bội số", alignMultiple));
        EditorGUILayout.HelpBox("Mỗi mảnh sẽ có cạnh ≤ maxSize và được căn theo bội số (mặc định 4) để tránh lỗi nén/atlas.", MessageType.Info);

        EditorGUILayout.Space(6);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("🔍 Quét ảnh"))
        {
            foundImages = FindImages(sourceFolder, recursive);
            log = $"Đã tìm thấy {foundImages.Length} ảnh.";
        }

        GUI.enabled = foundImages.Length > 0;
        if (GUILayout.Button("✂️ Cắt tất cả"))
        {
            SliceAll();
        }
        GUI.enabled = true;

        if (GUILayout.Button("📂 Mở thư mục xuất"))
        {
            EditorUtility.RevealInFinder(Path.Combine(Application.dataPath, "..", outputFolder));
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Danh sách ảnh:", EditorStyles.boldLabel);

        using (var sv = new EditorGUILayout.ScrollViewScope(scroll, GUILayout.Height(180)))
        {
            scroll = sv.scrollPosition;
            if (foundImages.Length == 0)
            {
                EditorGUILayout.HelpBox("Chưa có ảnh nào. Bấm 'Quét ảnh' để liệt kê.", MessageType.None);
            }
            else
            {
                foreach (var p in foundImages)
                    EditorGUILayout.LabelField("• " + p);
            }
        }

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Log:", EditorStyles.boldLabel);
        var style = new GUIStyle(EditorStyles.textArea) { wordWrap = true };
        log = EditorGUILayout.TextArea(log, style, GUILayout.MinHeight(100));
    }

    // ---------- Core slicing pipeline ----------

    private void SliceAll()
    {
        if (!sourceFolder.StartsWith("Assets") || !outputFolder.StartsWith("Assets"))
        {
            EditorUtility.DisplayDialog("Lỗi đường dẫn", "Cả nguồn và đích phải nằm trong 'Assets/'.", "OK");
            return;
        }

        if (!AssetDatabase.IsValidFolder(outputFolder))
        {
            CreateFoldersRecursively(outputFolder);
        }

        int processed = 0;
        int total = foundImages.Length;
        try
        {
            for (int i = 0; i < total; i++)
            {
                string assetPath = foundImages[i];
                if (EditorUtility.DisplayCancelableProgressBar("Đang cắt ảnh", $"{i + 1}/{total} - {assetPath}", (float)i / total))
                    break;

                try
                {
                    ProcessOneTexture(assetPath);
                    processed++;
                }
                catch (Exception ex)
                {
                    AppendLog($"❌ Lỗi xử lý '{assetPath}': {ex.Message}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
        }

        AppendLog($"✅ Hoàn tất: {processed}/{total} ảnh đã được cắt.");
    }

    private void ProcessOneTexture(string assetPath)
    {
        // Ghi nhớ Importer state & bật readable
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            AppendLog($"⚠️ Bỏ qua: Không phải Texture: {assetPath}");
            return;
        }

        var state = RememberAndMakeReadable(importer);
        try
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (tex == null)
            {
                AppendLog($"⚠️ Không load được Texture: {assetPath}");
                return;
            }

            // Tính các ô cắt (căn bội số)
            var tiles = ComputeTiles(tex.width, tex.height, maxSize, alignMultiple);
            if (tiles.Count == 0)
            {
                AppendLog($"⚠️ Không có ô hợp lệ: {assetPath}");
                return;
            }

            string baseName = Path.GetFileNameWithoutExtension(assetPath);
            string parentRel = keepFolderStructure ? GetSubPathWithin(sourceFolder, Path.GetDirectoryName(assetPath)) : "";
            string outDir = CombineAndCreate(outputFolder, parentRel, baseName);

            int index = 0;
            foreach (var t in tiles)
            {
                // Lấy pixel vùng cắt
                var colors = tex.GetPixels(t.x, t.y, t.w, t.h);

                // Tạo & gán pixels
                var slice = new Texture2D(t.w, t.h, TextureFormat.RGBA32, false);
                slice.SetPixels(colors);
                slice.Apply();

                string fileName = $"{baseName}_x{t.x}_y{t.y}_{t.w}x{t.h}_{index:D3}.png";
                string outAssetPath = Path.Combine(outDir, fileName).Replace("\\", "/");

                // Ghi file
                var bytes = slice.EncodeToPNG();
                File.WriteAllBytes(AssetPathToFullPath(outAssetPath), bytes);
                UnityEngine.Object.DestroyImmediate(slice);

                if (!overwriteOutput && File.Exists(AssetPathToFullPath(outAssetPath)))
                {
                    AppendLog($"⚠️ Tồn tại, bỏ qua: {outAssetPath}");
                }
                else
                {
                    AppendLog($"💾 Saved: {outAssetPath}");
                }
                index++;
            }
        }
        finally
        {
            // Khôi phục import settings
            RestoreImporter(importer, state);
        }
    }

    // ---------- Tile calculator (tương ứng SliceImageAlignedTo4) ----------

    private struct Tile { public int x, y, w, h; }

    /// <summary>
    /// Tính danh sách ô cắt, mỗi cạnh ≤ maxSize và căn theo bội số 'alignMultiple'.
    /// </summary>
    private List<Tile> ComputeTiles(int width, int height, int maxSize, int alignMultiple)
    {
        var tiles = new List<Tile>();
        int alignedMax = (maxSize / alignMultiple) * alignMultiple;
        alignedMax = Mathf.Max(alignMultiple, alignedMax);

        int columns = Mathf.CeilToInt((float)width / alignedMax);
        int rows = Mathf.CeilToInt((float)height / alignedMax);

        for (int row = 0; row < rows; row++)
        {
            int startY = row * alignedMax;
            int rawH = Mathf.Min(alignedMax, height - startY);
            int sliceH = (rawH / alignMultiple) * alignMultiple;

            if (sliceH <= 0 || rawH < alignMultiple) continue;

            for (int col = 0; col < columns; col++)
            {
                int startX = col * alignedMax;
                int rawW = Mathf.Min(alignedMax, width - startX);
                int sliceW = (rawW / alignMultiple) * alignMultiple;

                if (sliceW <= 0 || rawW < alignMultiple) continue;

                tiles.Add(new Tile { x = startX, y = startY, w = sliceW, h = sliceH });
            }
        }
        return tiles;
    }

    // ---------- Importer helpers ----------

    private ImportState RememberAndMakeReadable(TextureImporter ti)
    {
        var st = new ImportState
        {
            wasReadable = ti.isReadable,
            compression = ti.textureCompression,
            textureType = ti.textureType,
            npotScale = ti.npotScale,
            sRGBTexture = ti.sRGBTexture,
            alphaIsTransparency = ti.alphaIsTransparency,
            textureShape = ti.textureShape,
            isSprite = ti.textureType == TextureImporterType.Sprite,
            spriteImportMode = ti.spriteImportMode
        };

        ti.isReadable = true;
        // Giữ nguyên type, chỉ đảm bảo có thể đọc
        AssetDatabase.ImportAsset(ti.assetPath, ImportAssetOptions.ForceUpdate);
        return st;
    }

    private void RestoreImporter(TextureImporter ti, ImportState st)
    {
        ti.isReadable = st.wasReadable;
        ti.textureCompression = st.compression;
        ti.textureType = st.textureType;
        ti.npotScale = st.npotScale;
        ti.sRGBTexture = st.sRGBTexture;
        ti.alphaIsTransparency = st.alphaIsTransparency;
        ti.textureShape = st.textureShape;
        if (st.isSprite)
            ti.spriteImportMode = st.spriteImportMode;

        AssetDatabase.ImportAsset(ti.assetPath, ImportAssetOptions.ForceUpdate);
    }

    // ---------- Path & IO helpers ----------

    private static string[] FindImages(string rootAssetsFolder, bool recursive)
    {
        if (!rootAssetsFolder.StartsWith("Assets"))
            return Array.Empty<string>();

        var exts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".tga", ".psd" };
        var results = new List<string>();

        var absRoot = AssetPathToFullPath(rootAssetsFolder);
        var files = Directory.GetFiles(absRoot, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly)
                             .Where(p => exts.Contains(Path.GetExtension(p)));

        foreach (var f in files)
        {
            var rel = ToProjectRelativePath(f);
            if (rel.StartsWith("Assets"))
                results.Add(rel.Replace("\\", "/"));
        }
        return results.ToArray();
    }

    private static string CombineAndCreate(params string[] segments)
    {
        var assetPath = string.Join("/", segments.Where(s => !string.IsNullOrEmpty(s)).Select(s => s.Trim('/')));
        if (!AssetDatabase.IsValidFolder(assetPath))
        {
            CreateFoldersRecursively(assetPath);
        }
        return assetPath;
    }

    private static void CreateFoldersRecursively(string assetFolderPath)
    {
        // assetFolderPath: "Assets/AAA/BBB"
        var parts = assetFolderPath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts[0] != "Assets") return;

        string current = "Assets";
        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }

    private static string GetSubPathWithin(string root, string fullDirOfAsset)
    {
        if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(fullDirOfAsset))
            return "";
        root = root.Replace("\\", "/").TrimEnd('/');
        fullDirOfAsset = fullDirOfAsset.Replace("\\", "/").TrimEnd('/');
        if (fullDirOfAsset.StartsWith(root))
        {
            var sub = fullDirOfAsset.Substring(root.Length).Trim('/');
            return sub;
        }
        return "";
    }

    private static string ToProjectRelativePath(string anyPath)
    {
        anyPath = anyPath.Replace("\\", "/");
        string projectRoot = Application.dataPath.Replace("\\", "/");
        if (anyPath.StartsWith(projectRoot))
        {
            return "Assets" + anyPath.Substring(projectRoot.Length);
        }
        return anyPath; // có thể là ngoài project
    }

    private static string AssetPathToFullPath(string assetPath)
    {
        assetPath = assetPath.Replace("\\", "/");
        if (!assetPath.StartsWith("Assets"))
            throw new Exception($"Asset path không hợp lệ: {assetPath}");
        string projectRoot = Application.dataPath.Replace("\\", "/");
        return projectRoot.Substring(0, projectRoot.Length - "Assets".Length) + assetPath;
    }

    private void AppendLog(string line)
    {
        log += (string.IsNullOrEmpty(log) ? "" : "\n") + line;
    }
}
