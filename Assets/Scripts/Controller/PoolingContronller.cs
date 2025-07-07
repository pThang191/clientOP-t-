using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UIScripts.SystemUI;
using UnityEngine;

public class PoolingContronller : Singleton<PoolingContronller>
{
    [ShowInInspector, ReadOnly]
    private Dictionary<GameObject, Queue<GameObject>> poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();
    [ShowInInspector, ReadOnly]
    private Dictionary<GameObject, Transform> poolParentDictionary = new Dictionary<GameObject, Transform>();

    /// <summary>
    /// Spawn object từ pool
    /// </summary>
    public GameObject Spawn(GameObject prefab, Vector2 position)
    {
        if (!poolDictionary.ContainsKey(prefab))
        {
            poolDictionary[prefab] = new Queue<GameObject>();
            CreatePoolParent(prefab);
        }

        GameObject obj;

        if (poolDictionary[prefab].Count > 0)
        {
            obj = poolDictionary[prefab].Dequeue();
        }
        else
        {
            obj = Instantiate(prefab);
            obj.AddComponent<PooledObject>().originalPrefab = prefab;         
            obj.transform.SetParent(poolParentDictionary[prefab]);
        }

        obj.transform.position = position;      
        obj.SetActive(true);

        return obj;
    }

    /// <summary>
    /// Despawn object → trả về pool
    /// </summary>
    public void Despawn(GameObject obj)
    {
        PooledObject pooledObj = obj.GetComponent<PooledObject>();

        if (pooledObj == null || pooledObj.originalPrefab == null)
        {
            MainLog.LogWarning($"Trying to despawn object {obj.name} without PooledObject component!","",ReadColor.Red);
            Destroy(obj);
            return;
        }

        obj.SetActive(false);      
        obj.transform.SetParent(poolParentDictionary[pooledObj.originalPrefab]);
        poolDictionary[pooledObj.originalPrefab].Enqueue(obj);
    }
    /// <summary>
    /// Despawn object sau delay X giây
    /// </summary>
    public void DespawnDelay(GameObject obj, float delay)
    {
        DespawnDelayAsync(obj, delay).Forget();
    }

    private async UniTaskVoid DespawnDelayAsync(GameObject obj, float delay)
    {
        await UniTask.Delay(System.TimeSpan.FromSeconds(delay));
        Despawn(obj);
    }
    /// <summary>
    /// Tạo parent GameObject cho prefab (1 lần duy nhất)
    /// </summary>
    private void CreatePoolParent(GameObject prefab)
    {
        GameObject parentObj = new GameObject($"Pool_{prefab.name}");
        parentObj.transform.SetParent(this.transform);
        poolParentDictionary[prefab] = parentObj.transform;
    }
}
