using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

public class NpcPositionEditor : EditorWindow
{
    [Serializable]
    public class NpcData
    {
        public int idNpc;      // ID NPC
        public Vector2 position; // Vị trí
    }

    [Serializable]
    public class NpcDataList
    {
        public List<NpcData> data = new List<NpcData>();
    }

    private int currentNpcId;
    private Vector2 currentPosition;

    private NpcDataList npcDataList = new NpcDataList();

    private string savePath => Path.Combine(Application.dataPath, "Exported/NpcPositions.json");

    [MenuItem("Pirate/Tools/NPC Position Editor")]
    public static void ShowWindow()
    {
        GetWindow<NpcPositionEditor>("NPC Position Editor");
    }

    private void OnEnable()
    {
        LoadData();
    }

    private void OnGUI()
    {
        GUILayout.Label("NPC Position Configuration", EditorStyles.boldLabel);

        currentNpcId = EditorGUILayout.IntField("NPC ID", currentNpcId);
        currentPosition = EditorGUILayout.Vector2Field("Position", currentPosition);

        if (GUILayout.Button("Save / Overwrite"))
        {
            SaveCurrentEntry();
        }

        GUILayout.Space(10);
        GUILayout.Label("Current Data:", EditorStyles.boldLabel);

        foreach (var entry in npcDataList.data)
        {
            EditorGUILayout.LabelField($"NPC ID: {entry.idNpc}, Position: {entry.position}");
        }
    }

    private void SaveCurrentEntry()
    {
        var existing = npcDataList.data.Find(d => d.idNpc == currentNpcId);
        if (existing != null)
        {
            existing.position = currentPosition;
        }
        else
        {
            npcDataList.data.Add(new NpcData
            {
                idNpc = currentNpcId,
                position = currentPosition
            });
        }

        string json = JsonUtility.ToJson(npcDataList, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);
        Debug.Log("✅ NPC data saved to: " + savePath);
    }

    private void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            npcDataList = JsonUtility.FromJson<NpcDataList>(json);
        }
    }
}
