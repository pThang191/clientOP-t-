using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;

public class MapBoxEditor : EditorWindow
{
    [Serializable]
    public class BoxData
    {
        public int index;
        public float x;
        public float y;
        public float mapNext;
        public string namemapNext;
    }

    [Serializable]
    public class MapData
    {
        public int idMap;
        public List<BoxData> boxes = new List<BoxData>();
    }

    [Serializable]
    public class MapDatabase
    {
        public List<MapData> maps = new List<MapData>();
    }

    private int currentMapId;
    private List<BoxData> currentBoxList = new List<BoxData>();

    private int tempIndex;
    private float tempX;
    private float tempY;
    private float MapNext;
    public string nameMap;

    private MapDatabase database = new MapDatabase();

    private string savePath => Path.Combine(Application.dataPath, "Exported/MapBoxData.json");

    [MenuItem("Pirate/Tools/Map Box Editor")]
    public static void ShowWindow()
    {
        GetWindow<MapBoxEditor>("Map Box Editor");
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
        GUILayout.Label("➕ Add Box to Map", EditorStyles.boldLabel);

        tempIndex = EditorGUILayout.IntField("Box Index", tempIndex);
        tempX = EditorGUILayout.FloatField("Position X", tempX);
        tempY = EditorGUILayout.FloatField("Position Y", tempY);
        MapNext = EditorGUILayout.FloatField("IdMapNext", MapNext);
        nameMap = EditorGUILayout.TextField("NameMap", nameMap);

        if (GUILayout.Button("Add Box"))
        {
            currentBoxList.Add(new BoxData
            {
                index = tempIndex,
                x = tempX,
                y = tempY,
                mapNext= MapNext,
                namemapNext= nameMap
            });
        }

        GUILayout.Space(10);
        GUILayout.Label("📋 Current Boxes", EditorStyles.boldLabel);
        for (int i = 0; i < currentBoxList.Count; i++)
        {
            var box = currentBoxList[i];
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Box {box.index} at ({box.x}, {box.y}) indexMapNext:{box.mapNext}  NameMap:{box.namemapNext}");
            if (GUILayout.Button("❌", GUILayout.Width(30)))
            {
                currentBoxList.RemoveAt(i);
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
        database.maps.RemoveAll(m => m.idMap == currentMapId);

        database.maps.Add(new MapData
        {
            idMap = currentMapId,
            boxes = new List<BoxData>(currentBoxList)
        });

        string json = JsonUtility.ToJson(database, true);

        string dir = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(savePath, json);
        Debug.Log("✅ Box map data saved to: " + savePath);

        currentBoxList.Clear();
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
