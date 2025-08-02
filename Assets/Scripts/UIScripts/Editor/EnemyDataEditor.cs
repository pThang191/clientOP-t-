using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

public class EnemyDataEditor : EditorWindow
{
    [Serializable]
    public class BulletData
    {
        public int id;           // ID quái
        public int bulletId;     // ID đạn
        public Vector2 fireOffset;
        public Vector2 pos;
    }

    [Serializable]
    public class BulletDataList
    {
        public List<BulletData> data = new List<BulletData>();
    }

    private int currentId;
    private int currentBulletId;
    private Vector2 currentOffset;
    private Vector2 posE;

    private BulletDataList bulletDataList = new BulletDataList();

    private string savePath => Path.Combine(Application.dataPath, "Exported/EnemyPositions.json");

    [MenuItem("Pirate/Tools/Enemy Position Editor")]
    public static void ShowWindow()
    {
        GetWindow<EnemyDataEditor>("Enemy Editor");
    }

    private void OnEnable()
    {
        LoadData();
    }

    private void OnGUI()
    {
        GUILayout.Label("Enemy Bullet Configuration", EditorStyles.boldLabel);

        currentId = EditorGUILayout.IntField("Enemy ID", currentId);
        currentBulletId = EditorGUILayout.IntField("Bullet ID", currentBulletId);
        currentOffset = EditorGUILayout.Vector2Field("Bullet Offset", currentOffset);
        posE = EditorGUILayout.Vector2Field("Pos Offset", posE);

        if (GUILayout.Button("Save / Overwrite"))
        {
            SaveCurrentEntry();
        }

        GUILayout.Space(10);
        GUILayout.Label("Current Data:", EditorStyles.boldLabel);

        foreach (var entry in bulletDataList.data)
        {
            EditorGUILayout.LabelField($"Enemy ID: {entry.id}, Bullet ID: {entry.bulletId}, Offset: {entry.fireOffset}, Pos: {entry.pos}");
        }
    }

    private void SaveCurrentEntry()
    {
        var existing = bulletDataList.data.Find(d => d.id == currentId);
        if (existing != null)
        {
            existing.bulletId = currentBulletId;
            existing.fireOffset = currentOffset;
        }
        else
        {
            bulletDataList.data.Add(new BulletData
            {
                id = currentId,
                bulletId = currentBulletId,
                fireOffset = currentOffset,
                pos=posE
                
            });
        }

        string json = JsonUtility.ToJson(bulletDataList, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);
        Debug.Log("✅ Saved to: " + savePath);
    }

    private void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            bulletDataList = JsonUtility.FromJson<BulletDataList>(json);
        }
    }
}
