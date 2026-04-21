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

    // ===== WRAPPER ENTRY =====
    [Serializable]
    public class EnemyEntry
    {
        public GameObject enemyObject;
        public int enemyId;
    }

    // ===== DATA =====
    private int currentMapId;
    private List<EnemyEntry> enemyEntries = new List<EnemyEntry>();
    private MapDatabase database = new MapDatabase();

    private Vector2 scroll;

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
        GUILayout.Label("🏴‍☠️ Map Enemy Editor", EditorStyles.boldLabel);

        currentMapId = EditorGUILayout.IntField("Map ID", currentMapId);

        GUILayout.Space(10);

        GUILayout.Label("🎯 Enemy List", EditorStyles.boldLabel);

        // ===== SIZE CONTROL =====
        int newCount = Mathf.Max(0, EditorGUILayout.IntField("Size", enemyEntries.Count));

        while (newCount > enemyEntries.Count)
            enemyEntries.Add(new EnemyEntry());

        while (newCount < enemyEntries.Count)
            enemyEntries.RemoveAt(enemyEntries.Count - 1);

        GUILayout.Space(5);

        // ===== SCROLL VIEW =====
        scroll = EditorGUILayout.BeginScrollView(scroll, GUILayout.Height(250));

        for (int i = 0; i < enemyEntries.Count; i++)
        {
            EditorGUILayout.BeginHorizontal("box");

            // kéo object
            enemyEntries[i].enemyObject = (GameObject)EditorGUILayout.ObjectField(
                enemyEntries[i].enemyObject, typeof(GameObject), true);

            // nhập ID
            enemyEntries[i].enemyId = EditorGUILayout.IntField(
                enemyEntries[i].enemyId, GUILayout.Width(60));

            // auto fill nhẹ nếu chưa có ID
            if (enemyEntries[i].enemyObject != null && enemyEntries[i].enemyId == 0)
            {
                enemyEntries[i].enemyId = i + 1;
            }

            // remove
            if (GUILayout.Button("❌", GUILayout.Width(30)))
            {
                enemyEntries.RemoveAt(i);
                break;
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();

        GUILayout.Space(10);

        // ===== SAVE BUTTON =====
        if (GUILayout.Button("💾 Save ALL Enemy", GUILayout.Height(35)))
        {
            SaveFromScene();
        }

        GUILayout.Space(15);

        // ===== DEBUG INFO =====
        GUILayout.Label("📦 Saved Maps:", EditorStyles.boldLabel);

        if (database != null && database.maps != null)
        {
            foreach (var map in database.maps)
            {
                EditorGUILayout.LabelField($"Map {map.idMap} - {map.enemies.Count} enemies");
            }
        }
    }

    private void SaveFromScene()
    {
        List<EnemyData> newList = new List<EnemyData>();

        foreach (var entry in enemyEntries)
        {
            if (entry.enemyObject == null) continue;

            Vector3 pos = entry.enemyObject.transform.position;

            newList.Add(new EnemyData
            {
                idEnemy = entry.enemyId,
                x = pos.x,
                y = pos.y
            });
        }

        database.maps.RemoveAll(m => m.idMap == currentMapId);

        database.maps.Add(new MapData
        {
            idMap = currentMapId,
            enemies = newList
        });

        string json = JsonUtility.ToJson(database, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);

        Debug.Log($"✅ Saved {newList.Count} enemies to: {savePath}");

        AssetDatabase.Refresh();
    }

    private void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            database = JsonUtility.FromJson<MapDatabase>(json);

            if (database == null)
                database = new MapDatabase();
        }
        else
        {
            database = new MapDatabase();
        }
    }
}