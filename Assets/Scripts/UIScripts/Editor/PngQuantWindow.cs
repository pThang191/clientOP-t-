// Assets/Editor/PngQuantWindow.cs
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;

public class PngQuantWindow : EditorWindow
{
    [MenuItem("Pirate/Tools/Compress PNG (pngquant)")]
    public static void ShowWindow()
    {
        var w = GetWindow<PngQuantWindow>("PNG Compress (pngquant)");
        w.minSize = new Vector2(560, 260);
    }

    [Header("Paths")]
    [SerializeField] private string pngquantPath = "Assets/pngquant/pngquant.exe"; // mac: .../pngquant
    [SerializeField] private string sourceFolder = "";
    [SerializeField] private string outputFolder = "";
    [SerializeField] private bool overwriteOriginals = false;

    [Header("Options")]
    [SerializeField] private int quality = 90;  // 1..100 (min quality)
    [SerializeField] private bool stripMetadata = true;
    [SerializeField] private int speed = 1;     // 1 (tốt nhất) .. 11 (nhanh nhất)
    [SerializeField] private int colors = 256;  // 2..256 (giữ mặc định 256 như Save for Web PNG-8)
    [SerializeField] private bool skipIfLarger = true;

    [SerializeField] private bool includeHidden = false;

    private void OnGUI()
    {
        EditorGUILayout.HelpBox("Giảm kích thước PNG theo kiểu Save for Web: giảm bảng màu (PNG-8) + tối ưu nén. Giữ alpha, vẫn là PNG.", MessageType.Info);

        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("pngquant Binary", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            pngquantPath = EditorGUILayout.TextField("Path", pngquantPath);
            if (GUILayout.Button("Browse...", GUILayout.MaxWidth(90)))
            {
                var picked = EditorUtility.OpenFilePanel("Chọn pngquant", Application.dataPath, "");
                if (!string.IsNullOrEmpty(picked)) pngquantPath = picked.Replace('\\', '/');
            }
            EditorGUILayout.EndHorizontal();
        }

        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("Folders", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            sourceFolder = EditorGUILayout.TextField("Source Folder", sourceFolder);
            if (GUILayout.Button("Browse...", GUILayout.MaxWidth(90)))
            {
                var picked = EditorUtility.OpenFolderPanel("Chọn thư mục PNG nguồn", Application.dataPath, "");
                if (!string.IsNullOrEmpty(picked)) sourceFolder = picked.Replace('\\', '/');
            }
            EditorGUILayout.EndHorizontal();

            overwriteOriginals = EditorGUILayout.ToggleLeft("Overwrite originals (ghi đè file gốc)", overwriteOriginals);

            using (new EditorGUI.DisabledScope(overwriteOriginals))
            {
                EditorGUILayout.BeginHorizontal();
                outputFolder = EditorGUILayout.TextField("Output Folder", outputFolder);
                if (GUILayout.Button("Browse...", GUILayout.MaxWidth(90)))
                {
                    var picked = EditorUtility.OpenFolderPanel("Chọn thư mục xuất", string.IsNullOrEmpty(sourceFolder) ? Application.dataPath : sourceFolder, "");
                    if (!string.IsNullOrEmpty(picked)) outputFolder = picked.Replace('\\', '/');
                }
                EditorGUILayout.EndHorizontal();
            }
        }

        using (new EditorGUILayout.VerticalScope("box"))
        {
            EditorGUILayout.LabelField("Options", EditorStyles.boldLabel);
            quality = EditorGUILayout.IntSlider(new GUIContent("Quality (min)", "Chất lượng tối thiểu (pngquant sẽ cố giữ ≥ giá trị này). 90–100 = rất tốt."), quality, 1, 100);
            colors = EditorGUILayout.IntSlider(new GUIContent("Max Colors", "Số màu tối đa (PNG-8). 256 là mặc định an toàn."), colors, 2, 256);
            speed = EditorGUILayout.IntSlider(new GUIContent("Speed", "1 = chậm nhưng tốt; 11 = nhanh nhưng kém hơn"), speed, 1, 11);
            stripMetadata = EditorGUILayout.Toggle(new GUIContent("Strip Metadata", "Xoá metadata để giảm dung lượng"), stripMetadata);
            skipIfLarger = EditorGUILayout.Toggle(new GUIContent("Skip If Larger", "Bỏ qua nếu file sau nén lớn hơn"), skipIfLarger);
            includeHidden = EditorGUILayout.Toggle(new GUIContent("Include Hidden Files", "Bao gồm file ẩn"), includeHidden);
        }

        GUILayout.FlexibleSpace();
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Run", GUILayout.Height(32))) Run();
            if (GUILayout.Button("Close", GUILayout.Height(32))) Close();
        }
    }

    private void Run()
    {
        if (string.IsNullOrEmpty(pngquantPath) || !File.Exists(pngquantPath))
        {
            EditorUtility.DisplayDialog("Lỗi", "Không tìm thấy pngquant. Hãy trỏ đúng đường dẫn binary.", "OK");
            return;
        }
        if (string.IsNullOrEmpty(sourceFolder) || !Directory.Exists(sourceFolder))
        {
            EditorUtility.DisplayDialog("Lỗi", "Source Folder không hợp lệ.", "OK");
            return;
        }
        if (!overwriteOriginals)
        {
            if (string.IsNullOrEmpty(outputFolder))
            {
                EditorUtility.DisplayDialog("Thiếu Output", "Bạn đang tắt Overwrite. Hãy chọn Output Folder.", "OK");
                return;
            }
            if (!Directory.Exists(outputFolder)) Directory.CreateDirectory(outputFolder);
        }

        var files = Directory.GetFiles(sourceFolder, "*.png", SearchOption.AllDirectories)
                             .Where(p => includeHidden || !IsHidden(p))
                             .ToList();

        if (files.Count == 0)
        {
            EditorUtility.DisplayDialog("Không có PNG", "Không tìm thấy file .png nào.", "OK");
            return;
        }

        int ok = 0, skip = 0, err = 0;

        try
        {
            for (int i = 0; i < files.Count; i++)
            {
                string src = files[i];
                float progress = (float)i / files.Count;
                if (EditorUtility.DisplayCancelableProgressBar("pngquant", $"{i + 1}/{files.Count}\n{src}", progress)) break;

                try
                {
                    string dest = overwriteOriginals ? src : GetMirrorOutPath(src, sourceFolder, outputFolder);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));

                    // pngquant viết đè bằng cách output ra stdout, hoặc --output dest
                    // Ta dùng --output để ghi thẳng.
                    // --quality=min-max: dùng min = quality, max = 100 để giữ chất lượng cao.
                    var minQ = Mathf.Clamp(quality, 1, 100);
                    var spd = Mathf.Clamp(speed, 1, 11);
                    var cols = Mathf.Clamp(colors, 2, 256);

                    // chỉ thêm --colors nếu < 256 (256 là mặc định)
                    var colorsArg = cols < 256 ? $"--colors {cols} " : "";

                    var args =
                        $"--quality={minQ}-100 " +
                        $"--speed={spd} " +
                        colorsArg +
                        $"{(stripMetadata ? "--strip " : "")}" +
                        $"{(skipIfLarger ? "--skip-if-larger " : "")}" +
                        $"--verbose --force --output \"{dest}\" -- \"{src}\"";

                    var psi = new ProcessStartInfo
                    {
                        FileName = pngquantPath,
                        Arguments = args,
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        RedirectStandardOutput = true
                    };

                    using (var p = Process.Start(psi))
                    {
                        p.WaitForExit();
                        if (p.ExitCode == 0)
                            ok++;
                        else
                        {
                            // pngquant trả 99 khi skip-if-larger, xem stderr để biết lý do
                            string errText = p.StandardError.ReadToEnd();
                            if (skipIfLarger && p.ExitCode == 99) skip++;
                            else
                            {
                                UnityEngine.Debug.LogError($"pngquant lỗi ({p.ExitCode}) cho file:\n{src}\n{errText}");
                                err++;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"Lỗi xử lý: {src}\n{ex}");
                    err++;
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
        }

        EditorUtility.DisplayDialog("Xong",
            $"Tổng: {files.Count}\nThành công: {ok}\nBỏ qua: {skip}\nLỗi: {err}",
            "OK");
    }

    private static bool IsHidden(string path)
    {
        try
        {
            var a = File.GetAttributes(path);
            return (a & FileAttributes.Hidden) != 0 || (a & FileAttributes.System) != 0;
        }
        catch { return false; }
    }

    private static string GetMirrorOutPath(string src, string srcRoot, string outRoot)
    {
        srcRoot = srcRoot.Replace('\\', '/').TrimEnd('/');
        outRoot = outRoot.Replace('\\', '/').TrimEnd('/');

        var rel = src.Replace('\\', '/');
        if (rel.StartsWith(srcRoot, StringComparison.OrdinalIgnoreCase))
            rel = rel.Substring(srcRoot.Length).TrimStart('/');

        var dest = Path.Combine(outRoot, rel);
        return dest;
    }
}
