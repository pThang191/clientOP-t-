using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

public class EnemyToolPos : EditorWindow
{
    [Serializable]
    public class EnemyData
    {
        public int idEnemy;
        public float x;
        public float y;
    }

    [Serializable]
    public class MapData
    {
        public int idMap;
        public List<EnemyData> enemies = new List<EnemyData>();
    }

    [Serializable]
    public class MapDatabase
    {
        public List<MapData> maps = new List<MapData>();
    }

    private int currentMapId;
    private List<EnemyData> currentEnemyList = new List<EnemyData>();

    private int tempEnemyId;
    private float tempX;
    private float tempY;

    private MapDatabase database = new MapDatabase();

    private string savePath => Path.Combine(Application.dataPath, "Exported/MapEnemyData.json");

    [MenuItem("Pirate/Tools/Map Enemy Editor")]
    public static void ShowWindow()
    {
        GetWindow<EnemyToolPos>("Map Enemy Editor");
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
        GUILayout.Label("➕ Add Enemy to current map", EditorStyles.boldLabel);

        tempEnemyId = EditorGUILayout.IntField("Enemy ID", tempEnemyId);
        tempX = EditorGUILayout.FloatField("Position X", tempX);
        tempY = EditorGUILayout.FloatField("Position Y", tempY);

        if (GUILayout.Button("Add Enemy Entry"))
        {
            currentEnemyList.Add(new EnemyData
            {
                idEnemy = tempEnemyId,
                x = tempX,
                y = tempY
            });
        }

        GUILayout.Space(10);
        GUILayout.Label("📋 Current Enemies for Map", EditorStyles.boldLabel);
        for (int i = 0; i < currentEnemyList.Count; i++)
        {
            var enemy = currentEnemyList[i];
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Enemy {enemy.idEnemy} at ({enemy.x}, {enemy.y})");
            if (GUILayout.Button("❌", GUILayout.Width(30)))
            {
                currentEnemyList.RemoveAt(i);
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
            enemies = new List<EnemyData>(currentEnemyList)
        });

        string json = JsonUtility.ToJson(database, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);
        Debug.Log("✅ Enemy map data saved to: " + savePath);

        // Clear sau khi lưu
        currentEnemyList.Clear();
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
