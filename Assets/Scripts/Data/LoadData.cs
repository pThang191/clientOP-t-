using System.Collections.Generic;
using System;
using UnityEngine;
using Sirenix.OdinInspector;

public class LoadData : MonoBehaviour
{
    [Serializable]
    public class NpcData
    {
        public int idNpc;
        public Vector2 position;
    }

    [Serializable]
    public class NpcDataList
    {
        public List<NpcData> data = new List<NpcData>();
    }

    [Serializable]
    public class BulletData
    {
        public int id;               // ID quái
        public int bulletId;         // ID đạn
        public Vector2 fireOffset;   // Offset bắn
        public Vector2 pos;          // Vị trí gốc enemy
    }

    [Serializable]
    public class BulletDataList
    {
        public List<BulletData> data = new List<BulletData>();
    }

    private static Dictionary<int, Vector2> npcPositionMap = new Dictionary<int, Vector2>();
    [ShowInInspector]
    private static Dictionary<int, BulletData> enemyBulletMap = new Dictionary<int, BulletData>();
    private static bool isInitialized = false;

    /// <summary>
    /// Gọi ở bất kỳ đâu để chắc chắn dữ liệu đã load một lần.
    /// </summary>
    public static void Initialize()
    {
        if (isInitialized) return;

        npcPositionMap.Clear();
        enemyBulletMap.Clear();

        // Load NPC Positions
        TextAsset npcJson = Resources.Load<TextAsset>("NpcPositions");
        if (npcJson != null)
        {
            var npcList = JsonUtility.FromJson<NpcDataList>(npcJson.text);
            foreach (var npc in npcList.data)
            {
                npcPositionMap[npc.idNpc] = npc.position;
            }
            Debug.Log($"✅ Loaded {npcPositionMap.Count} NPC positions.");
        }
        else
        {
            Debug.LogWarning("❌ Không tìm thấy file Resources/NpcPositions.json");
        }

        // Load Enemy Bullet Data
        TextAsset bulletJson = Resources.Load<TextAsset>("EnemyPositions"); // <-- TÊN FILE ĐÚNG
        if (bulletJson != null)
        {
            var bulletList = JsonUtility.FromJson<BulletDataList>(bulletJson.text);
            foreach (var bullet in bulletList.data)
            {
                enemyBulletMap[bullet.id] = bullet;
            }
            Debug.Log($"✅ Loaded {enemyBulletMap.Count} enemy bullet entries.");
        }
        else
        {
            Debug.LogWarning("❌ Không tìm thấy file Resources/EnemyBulletPositions.json");
        }

        isInitialized = true;
    }

    /// <summary>
    /// Trả về vị trí NPC theo ID.
    /// </summary>
    public static bool GetNpcPosition(int idNpc, out Vector2 position)
    {
        if (!isInitialized) Initialize();
        return npcPositionMap.TryGetValue(idNpc, out position);
    }

    /// <summary>
    /// Trả về offset bắn, ID đạn, và vị trí gốc theo enemy ID.
    /// </summary>
    public static bool GetEnemyBulletInfo(int enemyId, out Vector2 fireOffset, out int bulletId, out Vector2 pos)
    {
       ;

        if (enemyBulletMap.TryGetValue(enemyId, out BulletData data))
        {
            fireOffset = data.fireOffset;
            bulletId = data.bulletId;
            pos = data.pos;
            return true;
        }

        fireOffset = Vector2.zero;
        bulletId = -1;
        pos = Vector2.zero;
        return false;
    }
}
