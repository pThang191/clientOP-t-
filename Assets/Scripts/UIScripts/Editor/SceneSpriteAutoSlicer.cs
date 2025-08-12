// Assets/Editor/SceneSpriteAutoSlicer.cs
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SceneSpriteAutoSlicer : EditorWindow
{
    // ====== Export options ======
    private enum ExportFormat { PNG32, JPG } // PNG8 cần tool ngoài

    // ====== Import state to restore ======
    [Serializable]
    private class ImportState
    {
        public bool wasReadable;
        public TextureImporterType textureType;
        public TextureImporterCompression compression;
        public bool sRGBTexture;
        public bool alphaIsTransparency;
        public TextureImporterNPOTScale npotScale;
        public SpriteImportMode spriteImportMode;
        public float spritePixelsPerUnit;
        public List<PlatformState> platforms = new List<PlatformState>();
    }

    [Serializable]
    private class PlatformState
    {
        public string name;
        public bool overridden;
        public int maxTextureSize;
        public int compressionQuality;
        public TextureImporterFormat format;
        public bool crunchedCompression;
        public TextureResizeAlgorithm resizeAlgorithm;
        public bool allowsAlphaSplitting;
    }

    // “Phủ sóng” các platform phổ biến
    private static readonly string[] PLATFORM_NAMES = {
        "Default", "DefaultTexturePlatform",
        "Standalone", "Server",
        "Android", "iPhone", "tvOS",
        "WebGL", "Windows Store Apps",
        "PS4", "PS5",
        "XboxOne", "GameCoreXboxOne", "GameCoreScarlett",
        "Switch",
        "Lumin", "Stadia", "VisionOS"
    };

    // ====== UI fields ======
    private GameObject root;
    private int minSliceSize = 2048;     // nếu sprite.width/height > ngưỡng -> cắt
    private int alignMultiple = 4;       // kích thước tile căn bội số này
    private string outputFolder = "Assets/SlicedScene";
    private bool keepHierarchyNames = true;
    private bool overwriteOutput = true;
    private ExportFormat exportFormat = ExportFormat.PNG32;
    private int jpgQuality = 85;         // nếu dùng JPG

    private Vector2 scroll;
    private List<SpriteRenderer> targets = new List<SpriteRenderer>();
    private string log = "";

    [MenuItem("Pirate/Tools/Scene Sprite Auto Slicer")]
    public static void Open()
    {
        var w = GetWindow<SceneSpriteAutoSlicer>();
        w.titleContent = new GUIContent("Scene Sprite Auto Slicer");
        w.minSize = new Vector2(560, 480);
        w.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("🎯 Gốc cần quét", EditorStyles.boldLabel);
        root = (GameObject)EditorGUILayout.ObjectField("Root Object", root, typeof(GameObject), true);
        if (root == null && Selection.activeGameObject != null)
            if (GUILayout.Button("Dùng Selection hiện tại")) root = Selection.activeGameObject;

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("⚙️ Tuỳ chọn", EditorStyles.boldLabel);
        minSliceSize = Mathf.Max(4, EditorGUILayout.IntField("Min Slice Size (ngưỡng cắt)", minSliceSize));
        alignMultiple = Mathf.Max(1, EditorGUILayout.IntField("Căn bội số", alignMultiple));
        outputFolder = EditorGUILayout.TextField("Thư mục xuất (Assets/...)", outputFolder);
        keepHierarchyNames = EditorGUILayout.ToggleLeft("Giữ đường dẫn theo tên node", keepHierarchyNames);
        overwriteOutput = EditorGUILayout.ToggleLeft("Ghi đè file nếu đã tồn tại", overwriteOutput);

        EditorGUILayout.Space(2);
        exportFormat = (ExportFormat)EditorGUILayout.EnumPopup("Định dạng xuất", exportFormat);
        if (exportFormat == ExportFormat.JPG)
            jpgQuality = Mathf.Clamp(EditorGUILayout.IntSlider("JPG Quality", jpgQuality, 40, 100), 40, 100);

      
        EditorGUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();
        GUI.enabled = root != null;
        if (GUILayout.Button("🔍 Quét SpriteRenderer")) ScanRenderers();
        GUI.enabled = targets.Count > 0;
        if (GUILayout.Button("✂️ Cắt & Thay thế trên Scene")) SliceAndReplaceAll();
        GUI.enabled = true;
        if (GUILayout.Button("📂 Mở thư mục xuất"))
        {
            var sysPath = AssetPathToFullPath(outputFolder);
            if (Directory.Exists(sysPath)) EditorUtility.RevealInFinder(sysPath);
            else EditorUtility.DisplayDialog("Chưa có thư mục", "Hãy chạy cắt trước để tạo thư mục xuất.", "OK");
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField($"Danh sách SpriteRenderer ({targets.Count}):", EditorStyles.boldLabel);
        using (var sv = new EditorGUILayout.ScrollViewScope(scroll, GUILayout.Height(180)))
        {
            scroll = sv.scrollPosition;
            if (targets.Count == 0) EditorGUILayout.HelpBox("Chưa có SpriteRenderer nào để xử lý.", MessageType.Info);
            else foreach (var r in targets)
                {
                    if (!r) continue;
                    var s = r.sprite;
                    string info = s ? $"{(int)s.rect.width}x{(int)s.rect.height}" : "(no sprite)";
                    EditorGUILayout.LabelField($"• {GetHierarchyPath(r.transform)}   [{info}]");
                }
        }

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Log:", EditorStyles.boldLabel);
        var style = new GUIStyle(EditorStyles.textArea) { wordWrap = true };
        log = EditorGUILayout.TextArea(log, style, GUILayout.MinHeight(110));
    }

    // ====== Scan ======
    private void ScanRenderers()
    {
        targets.Clear();
        if (!root) return;
        var rds = root.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var r in rds) if (r && r.sprite) targets.Add(r);
        AppendLog($"Đã quét: {targets.Count} SpriteRenderer.");
    }

    // ====== Main pipeline ======
    private void SliceAndReplaceAll()
    {
        if (!outputFolder.StartsWith("Assets"))
        {
            EditorUtility.DisplayDialog("Lỗi đường dẫn", "Thư mục xuất phải nằm trong 'Assets/'.", "OK");
            return;
        }
        if (!AssetDatabase.IsValidFolder(outputFolder)) CreateFoldersRecursively(outputFolder);

        int ok = 0, total = targets.Count, skipped = 0, cut = 0;
        try
        {
            for (int i = 0; i < total; i++)
            {
                if (EditorUtility.DisplayCancelableProgressBar("Đang cắt sprite trong scene", $"{i + 1}/{total}", (float)i / total))
                    break;

                var rend = targets[i];
                if (!rend || !rend.sprite) { skipped++; continue; }

                var sp = rend.sprite;
                int w = (int)sp.rect.width;
                int h = (int)sp.rect.height;

                if (w <= minSliceSize && h <= minSliceSize) { skipped++; continue; }

                try
                {
                    ProcessOneRenderer(rend);
                    ok++; cut++;
                }
                catch (Exception ex)
                {
                    AppendLog($"❌ Lỗi xử lý '{GetHierarchyPath(rend.transform)}': {ex.Message}");
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
        }

        AppendLog($"✅ Hoàn tất. OK: {ok}/{total}. Bỏ qua: {skipped}. Đã cắt: {cut}.");
    }

    private void ProcessOneRenderer(SpriteRenderer rend)
    {
        var sprite = rend.sprite;
        if (!sprite) return;

        // Nếu muốn bảo vệ thêm: chỉ cắt khi một trong 2 chiều > ngưỡng
        int w = (int)sprite.rect.width;
        int h = (int)sprite.rect.height;
        if (!(w > minSliceSize || h > minSliceSize)) return;

        string texPath = AssetDatabase.GetAssetPath(sprite.texture);
        var importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (!importer) { AppendLog($"⚠️ Không tìm thấy importer cho {texPath}"); return; }

        var state = RememberAndMakeReadable(importer); // tắt nén/crunch + bật readable
        try
        {
            // Tính tile: pivot center + localPosition bù offset
            var tiles = ComputeTiles_WithCenteredPivotAndLocalPos(sprite, minSliceSize, alignMultiple);
            if (tiles.Count == 0)
            {
                AppendLog($"⚠️ Không có tile hợp lệ: {GetHierarchyPath(rend.transform)}");
                return;
            }

            // ✅ Xuất vào đúng thư mục chứa ảnh gốc
            string baseOut = Path.GetDirectoryName(texPath).Replace("\\", "/");
            CreateFoldersRecursively(baseOut);

            // Sao chép cài đặt renderer
            int goLayer = rend.gameObject.layer;
            int sortingLayerID = rend.sortingLayerID;
            int sortingOrder = rend.sortingOrder;
            var color = rend.color;
            var material = rend.sharedMaterial;
            bool flipX = rend.flipX, flipY = rend.flipY;
            var drawMode = rend.drawMode;

            rend.enabled = false;
            float ppu = sprite.pixelsPerUnit;

            var tex = sprite.texture;
            int index = 0;

            foreach (var t in tiles)
            {
                // Cắt pixel
                var colors = tex.GetPixels(t.texX, t.texY, t.w, t.h);
                var newTex = new Texture2D(t.w, t.h, TextureFormat.RGBA32, false);
                newTex.SetPixels(colors);
                newTex.Apply();

                // Ghi file
                string baseNameNoExt = $"{sprite.name}_tile_{index:D3}_{t.w}x{t.h}_x{t.texX}_y{t.texY}";
                string ext = (exportFormat == ExportFormat.JPG) ? ".jpg" : ".png"; // PNG32 hoặc PNG8 đều .png
                string outAssetPath = PathCombine(baseOut, baseNameNoExt + ext);
                string fullPath = AssetPathToFullPath(outAssetPath);

                if (!overwriteOutput && File.Exists(fullPath))
                {
                    AppendLog($"⚠️ Tồn tại, bỏ qua file: {outAssetPath}");
                }
                else
                {
                    byte[] bytes =
                        (exportFormat == ExportFormat.JPG)
                            ? ImageConversion.EncodeToJPG(newTex, jpgQuality)   // 24-bit lossy
                            : ImageConversion.EncodeToPNG(newTex);              // PNG RGBA32 tạm

                    File.WriteAllBytes(fullPath, bytes);                   
                }

                UnityEngine.Object.DestroyImmediate(newTex);

                // Import slice: pivot = Center (để dùng localPosition bù offset)
                SetSingleSpriteImport(outAssetPath, (int)ppu);

                // Load sprite đã import
                var sliceSprite = AssetDatabase.LoadAssetAtPath<Sprite>(outAssetPath);
                if (!sliceSprite)
                {
                    AppendLog($"⚠️ Không load được slice sprite: {outAssetPath}");
                    index++;
                    continue;
                }

                // Tạo child và gán sprite
                var child = new GameObject($"{rend.gameObject.name}_slice_{index:D3}");
                Undo.RegisterCreatedObjectUndo(child, "Create Slice Child");
                child.transform.SetParent(rend.transform, false);
                child.layer = goLayer;

                var childRenderer = child.AddComponent<SpriteRenderer>();
                childRenderer.sprite = sliceSprite;
                childRenderer.color = color;
                childRenderer.sharedMaterial = material;
                childRenderer.sortingLayerID = sortingLayerID;
                childRenderer.sortingOrder = sortingOrder;
                childRenderer.flipX = flipX;
                childRenderer.flipY = flipY;
                childRenderer.drawMode = drawMode;

                // Đặt vị trí bù offset (px -> units)
                Vector2 localPos = t.localPosPx / ppu;
                child.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);
                child.transform.localRotation = Quaternion.identity;
                child.transform.localScale = Vector3.one;

                index++;
            }

            AppendLog($"✅ Đã cắt & gắn {tiles.Count} tile cho: {GetHierarchyPath(rend.transform)}");
        }
        finally
        {
            // Khôi phục nén/crunch như cũ
            RestoreImporter(importer, state);
        }
    }


    // ====== Tile calc – Pivot tuyệt đối (Cách 1) ======
    private struct Tile
    {
        public int texX, texY;
        public int w, h;
        public Vector2 localPosPx;   // pivot 0..1 trong tile (đã bù offset từ pivot gốc)
    }

    private List<Tile> ComputeTiles_WithCenteredPivotAndLocalPos(Sprite sprite, int minSize, int alignMul)
    {
        var list = new List<Tile>();
        var rect = sprite.rect;

        int sprX = Mathf.FloorToInt(rect.x);
        int sprY = Mathf.FloorToInt(rect.y);
        int sprW = Mathf.FloorToInt(rect.width);
        int sprH = Mathf.FloorToInt(rect.height);

        int alignedMax = Mathf.Max(alignMul, (minSize / alignMul) * alignMul);
        int cols = Mathf.CeilToInt((float)sprW / alignedMax);
        int rows = Mathf.CeilToInt((float)sprH / alignedMax);

        Vector2 pivotPx = sprite.pivot; // pivot gốc trong rect (px)

        for (int r = 0; r < rows; r++)
        {
            int startY = r * alignedMax;
            int rawH = Mathf.Min(alignedMax, sprH - startY);
            int sliceH = Mathf.Max(alignMul, (rawH / alignMul) * alignMul);
            if (sliceH <= 0 || rawH < alignMul) continue;

            for (int c = 0; c < cols; c++)
            {
                int startX = c * alignedMax;
                int rawW = Mathf.Min(alignedMax, sprW - startX);
                int sliceW = Mathf.Max(alignMul, (rawW / alignMul) * alignMul);
                if (sliceW <= 0 || rawW < alignMul) continue;

                int tx = sprX + startX;
                int ty = sprY + startY;

                // Tâm tile tính trong toạ độ rect gốc (px):
                float centerX = startX + sliceW * 0.5f;
                float centerY = startY + sliceH * 0.5f;

                // localPosPx = (tâm tile) - (pivot gốc)
                Vector2 localPosPx = new Vector2(centerX - pivotPx.x, centerY - pivotPx.y);

                list.Add(new Tile
                {
                    texX = tx,
                    texY = ty,
                    w = sliceW,
                    h = sliceH,
                    localPosPx = localPosPx
                });
            }
        }
        return list;
    }

    // ====== Importer helpers (Unity 6 API) ======
    private ImportState RememberAndMakeReadable(TextureImporter ti)
    {
        var st = new ImportState
        {
            wasReadable = ti.isReadable,
            textureType = ti.textureType,
            compression = ti.textureCompression,
            sRGBTexture = ti.sRGBTexture,
            alphaIsTransparency = ti.alphaIsTransparency,
            npotScale = ti.npotScale,
            spriteImportMode = ti.spriteImportMode,
            spritePixelsPerUnit = ti.spritePixelsPerUnit
        };

        // Snapshot platform settings & tắt crunch
        foreach (var name in PLATFORM_NAMES)
        {
            var ps = ti.GetPlatformTextureSettings(name);
            if (string.IsNullOrEmpty(ps.name)) ps.name = name;
            st.platforms.Add(new PlatformState
            {
                name = ps.name,
                overridden = ps.overridden,
                maxTextureSize = ps.maxTextureSize,
                compressionQuality = ps.compressionQuality,
                format = ps.format,
                crunchedCompression = ps.crunchedCompression,
                resizeAlgorithm = ps.resizeAlgorithm,
                allowsAlphaSplitting = ps.allowsAlphaSplitting
            });

            ps.crunchedCompression = false; // tắt để GetPixels hoạt động
            ti.SetPlatformTextureSettings(ps);
        }

        // Bật readable + tắt nén tổng quát
        ti.isReadable = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;

        AssetDatabase.ImportAsset(ti.assetPath, ImportAssetOptions.ForceUpdate);
        return st;
    }

    private void RestoreImporter(TextureImporter ti, ImportState st)
    {
        ti.isReadable = st.wasReadable;
        ti.textureType = st.textureType;
        ti.textureCompression = st.compression;
        ti.sRGBTexture = st.sRGBTexture;
        ti.alphaIsTransparency = st.alphaIsTransparency;
        ti.npotScale = st.npotScale;
        ti.spriteImportMode = st.spriteImportMode;
        ti.spritePixelsPerUnit = st.spritePixelsPerUnit;

        foreach (var saved in st.platforms)
        {
            var ps = ti.GetPlatformTextureSettings(saved.name);
            if (string.IsNullOrEmpty(ps.name)) ps.name = saved.name;

            ps.overridden = saved.overridden;
            ps.maxTextureSize = saved.maxTextureSize;
            ps.compressionQuality = saved.compressionQuality;
            ps.format = saved.format;
            ps.crunchedCompression = saved.crunchedCompression;
            ps.resizeAlgorithm = saved.resizeAlgorithm;
            ps.allowsAlphaSplitting = saved.allowsAlphaSplitting;

            ti.SetPlatformTextureSettings(ps);
        }

        AssetDatabase.ImportAsset(ti.assetPath, ImportAssetOptions.ForceUpdate);
    }

    // Import 1 file thành Single Sprite với pivot normalized đã tính
    private void SetSingleSpriteImport(string assetPath, int pixelsPerUnit)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (!ti) return;

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = pixelsPerUnit;
        ti.alphaIsTransparency = true;
        ti.sRGBTexture = true;
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.maxTextureSize = 8192;
        ti.isReadable = false;

#if UNITY_6000_0_OR_NEWER
        var tis = new TextureImporterSettings();
        ti.ReadTextureSettings(tis);
        tis.spriteAlignment = (int)SpriteAlignment.Center; // pivot = giữa tile
        tis.spritePivot = new Vector2(0.5f, 0.5f);
        ti.SetTextureSettings(tis);
#else
    ti.spriteAlignment = SpriteAlignment.Center;
    ti.spritePivot = new Vector2(0.5f, 0.5f);
#endif
        AssetDatabase.WriteImportSettingsIfDirty(assetPath);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
    }

    // ====== Utils ======
    private static string GetHierarchyPath(Transform t)
    {
        var stack = new List<string>();
        while (t) { stack.Add(t.name); t = t.parent; }
        stack.Reverse();
        return string.Join("/", stack);
    }

    private static string SanitizePathName(string s)
    {
        var invalid = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }).ToHashSet();
        var arr = s.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray();
        return new string(arr);
    }

    private static string PathCombine(params string[] parts)
    {
        var clean = string.Join("/", parts.Where(p => !string.IsNullOrEmpty(p)).Select(p => p.Trim('/')));
        return clean.Replace("\\", "/").StartsWith("Assets") ? clean : "Assets/" + clean;
    }

    private static void CreateFoldersRecursively(string assetFolderPath)
    {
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

    private static string AssetPathToFullPath(string assetPath)
    {
        assetPath = assetPath.Replace("\\", "/");
        if (!assetPath.StartsWith("Assets"))
            throw new Exception($"Asset path không hợp lệ: {assetPath}");
        string projectRoot = Application.dataPath.Replace("\\", "/");
        return projectRoot.Substring(0, projectRoot.Length - "Assets".Length) + assetPath;
    }

    private void AppendLog(string s) { log += (string.IsNullOrEmpty(log) ? "" : "\n") + s; }
}
