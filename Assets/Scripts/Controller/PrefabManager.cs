using UnityEngine;
using System.Collections.Generic;
using UIScripts.SystemUI;
using Sirenix.OdinInspector;
using UnityEngine.Experimental.GlobalIllumination;

[System.Serializable]
public class Prefab
{
    public GameObject prefab;
    public KeyPrefab KeyPrefab;
}

public enum KeyPrefab
{
    Player,
    Enemy,
    NPC,
    Box,
    TextPopUp,
    BulletEnemy,
    BoxRight,
    BoxLeft,
    BoxMiddle,
    BulletSkill7
}

public class PrefabManager : MonoBehaviour
{
    public static PrefabManager Instance { get; private set; }

    // Dictionary lưu prefab
    [ShowInInspector,ReadOnly]
    private Dictionary<string, GameObject> prefabDictionary = new Dictionary<string, GameObject>();
    
    [SerializeField]private List<Prefab> _listPrefab; 
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
        foreach (var prefab in _listPrefab)
        {
            Register(prefab.KeyPrefab.ToString(), prefab.prefab);
        }
    }
   
    /// <summary>
    /// Đăng ký prefab vào manager
    /// </summary>
    public void Register(string key, GameObject prefab)
    {
        if (prefabDictionary.ContainsKey(key))
        {
            MainLog.LogWarning($"PrefabManager: Key '{key}'",$"đã được đăng ký rồi!",ReadColor.Red);
            return;
        }

        prefabDictionary.Add(key, prefab);
    }

    /// <summary>
    /// Lấy prefab từ manager
    /// </summary>
    public GameObject GetPrefab(string key)
    {
        if (!prefabDictionary.TryGetValue(key, out GameObject prefab))
        {
            MainLog.LogError($"PrefabManager: Prefab với key '{key}'",$" chưa được đăng ký!",ReadColor.Red);
            return null;
        }

        return prefab;
    }

    /// <summary>
    /// Kiểm tra prefab đã có trong manager chưa
    /// </summary>
    public bool HasPrefab(string key)
    {
        return prefabDictionary.ContainsKey(key);
    }
}
