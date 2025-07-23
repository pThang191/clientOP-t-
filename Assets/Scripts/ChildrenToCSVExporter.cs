using UnityEngine;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class ChildrenToCSVOverwrite : MonoBehaviour
{
    public int idmap = 0;
    private string fileName = "ChildrenData.csv";

    [ContextMenu("Export Or Overwrite Children Info")]
    void ExportOrOverwrite()
    {
        string folderPath = Application.dataPath + "/Exported";
        string filePath = Path.Combine(folderPath, fileName);

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        // Load dữ liệu cũ nếu có
        Dictionary<string, string> csvData = new Dictionary<string, string>();

        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++) // Bỏ dòng header
            {
                string line = lines[i];
                string[] parts = line.Split(',');
                if (parts.Length >= 4)
                {
                    string key = $"{parts[2]}_{parts[3]}"; // idmap_idnpc
                    csvData[key] = line;
                }
            }
        }

        // Duyệt object con để ghi đè hoặc thêm mới
        Dictionary<string, string> newEntries = new Dictionary<string, string>();
        Traverse(transform, newEntries);

        foreach (var pair in newEntries)
        {
            csvData[pair.Key] = pair.Value; // Ghi đè nếu đã có
        }

        // Ghi lại toàn bộ file
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Name,Parent,IDMap,IDNpc,Local X,Local Y,Local Z");
        foreach (var line in csvData.Values)
        {
            sb.AppendLine(line);
        }

        File.WriteAllText(filePath, sb.ToString());
        Debug.Log($"✅ Xuất dữ liệu hoàn tất tại: {filePath}");
    }

    void Traverse(Transform parent, Dictionary<string, string> output)
    {
        foreach (Transform child in parent)
        {
            if (child == transform) continue;

            string name = child.name;
            string parentName = child.parent != null ? child.parent.name : "None";
            Vector3 localPos = child.localPosition;

            int idnpc = ExtractNumberFromName(name);
            string key = $"{idmap}_{idnpc}";

            string line = $"{name},{parentName},{idmap},{idnpc},{localPos.x},{localPos.y},{localPos.z}";
            output[key] = line;

            Traverse(child, output);
        }
    }

    int ExtractNumberFromName(string name)
    {
        Match match = Regex.Match(name, @"\d+");
        if (match.Success && int.TryParse(match.Value, out int result))
        {
            return result;
        }
        return -1;
    }
}
