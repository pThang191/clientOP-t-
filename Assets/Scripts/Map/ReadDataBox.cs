using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
public class ReadDataBox : MonoBehaviour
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
    public List<BoxCollider2D> boxCollider2Ds = new List<BoxCollider2D>();
    public List<GameObject> boxEff=new List<GameObject>();
    public GameObject boxPrefab;   
    public MapData mapData;

    protected async void Start()
    {
        var sprite = await AddressablesManager.Instance.LoadAssetAsync<GameObject>($"BoxPre");
        if (sprite == null)
        {
            return;
        }
        for (int i = 0; i < 20; i++)
        {
            BoxCollider2D newCollider = gameObject.AddComponent<BoxCollider2D>();
            newCollider.enabled = false;
            boxCollider2Ds.Add(newCollider);

            GameObject newo = Instantiate(boxPrefab, transform);
            boxEff.Add(newo);
            newo.SetActive(false);
        }

    }
    public void RemoveBox()
    {

        foreach (var boxCollider in boxCollider2Ds)
        {
            boxCollider.enabled = false;
        }
        foreach (var boxEff in boxEff)
        {
            boxEff.SetActive(false);
        }
    }
    
    [ContextMenu("Read Data")]
    public async void ReadDataBoxHere()
    {
        mapData = null;
        var sprite = await AddressablesManager.Instance.LoadAssetAsync<TextAsset>($"ColliderData{GameController.Instance._idMap}");
        if (sprite == null)
        {
            return;
        }
        string json = sprite.text;
        mapData = JsonUtility.FromJson<MapData>(json);
        for (int i = 0; i < mapData.colliders.Count; i++)
        {
            if (i >= boxCollider2Ds.Count)
            {
                BoxCollider2D newCollider = gameObject.AddComponent<BoxCollider2D>();
                newCollider.enabled = false;
                boxCollider2Ds.Add(newCollider);
            }
            boxCollider2Ds[i].enabled = true;
            boxCollider2Ds[i].offset = mapData.colliders[i].offset;
            boxCollider2Ds[i].size = mapData.colliders[i].size;
        }
        for (int j = 0; j < mapData.childObs.Count; j++)
        {
            if (j >= boxEff.Count)
            {
                GameObject newo = Instantiate(boxPrefab, transform);
                boxEff.Add(newo);

            }
            boxEff[j].SetActive(true);
            boxEff[j].transform.position = mapData.childObs[j].position;
            boxEff[j].transform.localScale = mapData.childObs[j].scale;
        }



    }

}
