using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UIScripts.SystemUI;

public class ToolBox : MonoBehaviour
{
    [System.Serializable]
    public class ColliderData
    {
        public Vector2 offset;
        public Vector2 size;
    }
    [System.Serializable]
    public class ChildOb
    {
        public Vector3 position;
        public Vector3 scale;
    }
   
    [System.Serializable]
    public class MapData
    {       
        public List<ColliderData> colliders = new List<ColliderData>();
        public List<ChildOb> childObs = new List<ChildOb>();
    }

    

    public int mapId;
    [ContextMenu("Save Collider Info to JSON")]
    public void SaveColliderInfoToJson()
    {
        string folderName = "Address/DataBox";
        string fileName = $"ColliderData{mapId}.json";
        string folderPath = Path.Combine(Application.dataPath, folderName);

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, fileName);       
        MapData newMapData = new MapData();       
        BoxCollider2D[] colliders = GetComponents<BoxCollider2D>();
        foreach (var collider in colliders)
        {
            newMapData.colliders.Add(new ColliderData
            {
                offset = collider.offset,
                size = collider.size
            });
        }      
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            newMapData.childObs.Add(new ChildOb
            {
                position = child.position,
                scale = child.localScale
            });
        }      
        string json = JsonUtility.ToJson(newMapData, true);
        File.WriteAllText(filePath, json);

        MainLog.Log($"[ToolBox] Collider data saved to:", $"{filePath}",ReadColor.Gold);
    }



}