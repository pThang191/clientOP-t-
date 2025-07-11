using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UIScripts.SystemUI;
[System.Serializable]
public class ColliderData
{
    public Vector2 offset;
    public Vector2 size;
}

[System.Serializable]
public class MapData
{
    public int idMap;
    public ColliderData colliders;
}

[System.Serializable]
public class AllBox
{
    public List<MapData> mapDatas = new List<MapData>();
}

public class ReadBoxMap2 : MonoBehaviour
{
    public int idMap;
    public List<MapData> mapData;
    public BoxCollider2D boxcollider;
    public bool iscomplete;
    private void Awake()
    {
        iscomplete = false;
    }
    private async void Start()
    {

       
    }
    public async void Init()
    {
        var sprite = await AddressablesManager.Instance.LoadAssetAsync<TextAsset>($"ColliderData");
        if (sprite == null)
        {
            return;
        }
        string json = sprite.text;
        AllBox mapDatam = JsonUtility.FromJson<AllBox>(json);
        foreach (var data in mapDatam.mapDatas)
        {
            mapData.Add(data);
        }
        iscomplete=true;
        MainLog.Log($"✅ Đã load collider của {mapData.Count} map thành công :", $"từ ColliderData.json", ReadColor.Pink);
    }
    [ContextMenu("Save Collider Info to JSON")]
    public void SaveColliderInfoToJson()
    {
        string folderName = "Address/DataBoxMap";
        string fileName = $"ColliderData.json";
        string folderPath = Path.Combine(Application.dataPath, folderName);

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, fileName);

        AllBox allMapData;

        if (File.Exists(filePath))
        {
            string existingJson = File.ReadAllText(filePath);
            allMapData = JsonUtility.FromJson<AllBox>(existingJson) ?? new AllBox();
        }
        else
        {
            allMapData = new AllBox();
        }

      
        BoxCollider2D collider = GetComponent<BoxCollider2D>();

       
        MapData mapData = new MapData
        {
            idMap = idMap,
            colliders = new ColliderData
            {
                offset = collider.offset,
                size = collider.size
            }
        };

        
        int existingIndex = allMapData.mapDatas.FindIndex(map => map.idMap == idMap);
        if (existingIndex != -1)
        {
            allMapData.mapDatas[existingIndex] = mapData;
        }
        else
        {
            allMapData.mapDatas.Add(mapData);
        }

        // Ghi vào file
        string json = JsonUtility.ToJson(allMapData, true);
        File.WriteAllText(filePath, json);

        MainLog.Log($"✅ Đã lưu collider của map {idMap} vào:", $"{filePath}",ReadColor.Pink);
    }
    [ContextMenu("Load to JSON")]
    public void LoadData()
    {
        MapData mapData1 = mapData.Find(map => map.idMap == GameController.Instance._idMap);
      
        if (mapData1 != null)
        {
            boxcollider.offset = mapData1.colliders.offset;
            boxcollider.size = mapData1.colliders.size;
            Debug.Log("da chay vao day");
        }
    }
}
