using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

public class MapNpcEditor : EditorWindow
{
    [Serializable]
    public class NpcData
    {
        public int idNpc;
        public float x;
        public float y;
    }

    [Serializable]
    public class MapData
    {
        public int idMap;
        public List<NpcData> npcs = new List<NpcData>();
    }

    [Serializable]
    public class MapDatabase
    {
        public List<MapData> maps = new List<MapData>();
    }

    private int currentMapId;
    private List<NpcData> currentNpcList = new List<NpcData>();

    private int tempNpcId;
    private float tempX;
    private float tempY;

    private MapDatabase database = new MapDatabase();

    private string savePath => Path.Combine(Application.dataPath, "Exported/MapNpcData.json");

    [MenuItem("Pirate/Tools/Map NPC Editor")]
    public static void ShowWindow()
    {
        GetWindow<MapNpcEditor>("Map NPC Editor");
    }

    private void OnEnable()
    {
        LoadData();
    }

    private void OnGUI()
    {
        GUILayout.Label("Map Configuration", EditorStyles.boldLabel);

        currentMapId = EditorGUILayout.IntField("Map ID", currentMapId);

        GUILayout.Space(10);
        GUILayout.Label("➕ Add NPC to current map", EditorStyles.boldLabel);

        tempNpcId = EditorGUILayout.IntField("NPC ID", tempNpcId);
        tempX = EditorGUILayout.FloatField("Position X", tempX);
        tempY = EditorGUILayout.FloatField("Position Y", tempY);

        if (GUILayout.Button("Add NPC Entry"))
        {
            currentNpcList.Add(new NpcData
            {
                idNpc = tempNpcId,
                x = tempX,
                y = tempY
            });
        }

        GUILayout.Space(10);
        GUILayout.Label("📋 Current NPCs for Map", EditorStyles.boldLabel);
        for (int i = 0; i < currentNpcList.Count; i++)
        {
            var npc = currentNpcList[i];
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"NPC {npc.idNpc} at ({npc.x}, {npc.y})");
            if (GUILayout.Button("❌", GUILayout.Width(30)))
            {
                currentNpcList.RemoveAt(i);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }

        GUILayout.Space(10);
        if (GUILayout.Button("💾 Save to JSON"))
        {
            SaveCurrentMap();
        }
    }

    private void SaveCurrentMap()
    {
        // Xoá map cũ nếu đã tồn tại
        database.maps.RemoveAll(m => m.idMap == currentMapId);

        database.maps.Add(new MapData
        {
            idMap = currentMapId,
            npcs = new List<NpcData>(currentNpcList)
        });

        string json = JsonUtility.ToJson(database, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);
        Debug.Log("✅ Map data saved to: " + savePath);

        // Clear NPC list sau khi lưu
        currentNpcList.Clear();
    }

    private void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            database = JsonUtility.FromJson<MapDatabase>(json);
        }
    }
}
