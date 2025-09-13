using System;
using System.Collections.Generic;
using UnityEngine;
namespace UIScripts.SystemUI
{
    public enum ListEvent
    {
        OnClick,
        LoadMap,
        UpdatePlayer,
        UPdateOther,
        PlayerLive,
        PlayerDie,
        Currency,
        AddItemInventory,
        RemoveItemInventory,
        UpdateItemBody,
        UpdateInfoPlayer,
        UpdateSkill,
        CreateShop,
        AddItemToUpgrade,
        UseItem,
        AddItemToChest,
        Noti,
        UpdatePoint,
        GetInforOther,
        SetItemTIme,
        RemoveItemTime,
        OpenOther,
        UpdatePotential,
        UpdatePointSkill,
        GetFriend,
        GetallSkill,
        UpdateItemBag
    }
    public enum EnemyEvent
    {
        EnemyAttack,
        EnemyDead,
        EnemyTakeDamage,
        EnemyLive,
        EnemyHealth,
        EnemyDontMove
    }
    public enum ListEventGame
    {
        Game_LoadMap,
        Game_PlayerJoinMap,
        Game_PlayerDie,
        Game_PlayerLive,
        Game_PlayerLeaveMap,
        Game_addItem,
        Game_LoadEnemy,
        Game_LoadNPC,
        Game_RemoveItem,      
        Game_ActiveNPC,  
        Game_LoadBox,
        Game_SelectTarget,   
    }

    public enum PlayerEvent
    {
        ActionAttack,
       
    }
    public class GameEvent : MonoBehaviour
    {
        public static GameEvent Instance;
        private  Dictionary<string, Delegate> eventTable = new Dictionary<string, Delegate>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);


        }

        public  bool HasInstance => Instance != null;
        #region  Subscribe
        public void Subscribe(string key, Action callback)
        {
            AddDelegate(key, callback);
        }

        public  void Subscribe<T>(string key, Action<T> callback)
        {
            AddDelegate(key, callback);
        }

        public  void Subscribe<T1, T2>(string key, Action<T1, T2> callback)
        {
            AddDelegate(key, callback);
        }
        public  void Subscribe<T1, T2, T3>(string key, Action<T1, T2, T3> callback)
        {
            AddDelegate(key, callback);
        }

        private  void AddDelegate(string key, Delegate callback)
        {
            if (eventTable.ContainsKey(key))
            {
                if (eventTable[key].GetType() != callback.GetType())
                {
                    MainLog.LogError("[GameEvent]", $"{key}. Expected: {eventTable[key].GetType()}, got: {callback.GetType()}", ReadColor.Red);
                    return;
                }
                eventTable[key] = Delegate.Combine(eventTable[key], callback);
            }
            else
            {
                eventTable.Add(key, callback);
            }

            MainLog.Log($"Đăng Ký '{key}' Thành Công", $"Type: {callback.GetType()}", ReadColor.Green);
        }
        #endregion


        private void UnsubscribeInternal(string key, Delegate callback)
        {
            if (!eventTable.ContainsKey(key)) return;

            if (eventTable[key].GetType() != callback.GetType())
            {
                MainLog.LogError("[GameEvent] khi hủy", $"{key}. Expected: {eventTable[key].GetType()}, got: {callback.GetType()}", ReadColor.Red);
                return;
            }

            eventTable[key] = Delegate.Remove(eventTable[key], callback);

            if (eventTable[key] == null)
                eventTable.Remove(key);

            MainLog.Log($"Hủy Đăng Ký Thành Công", $"{key}", ReadColor.Orange);
        }
        #region Unsubscribe
        public void Unsubscribe(string key, Action callback)
        {
            UnsubscribeInternal(key, callback);
        }

        public void Unsubscribe<T>(string key, Action<T> callback)
        {
            UnsubscribeInternal(key, callback);
        }

        public void Unsubscribe<T1, T2>(string key, Action<T1, T2> callback)
        {
            UnsubscribeInternal(key, callback);
        }

        public void Unsubscribe<T1, T2, T3>(string key, Action<T1, T2, T3> callback)
        {
            UnsubscribeInternal(key, callback);
        }
        #endregion
        #region  Trigger
        public void Trigger(string key)
        {
            if (eventTable.TryGetValue(key, out var del) && del is Action action)
            {
                action.Invoke();
            }
        }

        public void Trigger<T>(string key, T param)
        {
            if (eventTable.TryGetValue(key, out var del) && del is Action<T> action)
            {
                action.Invoke(param);
            }
        }

        public void Trigger<T1, T2>(string key, T1 param1, T2 param2)
        {
            if (eventTable.TryGetValue(key, out var del) && del is Action<T1, T2> action)
            {
                action.Invoke(param1, param2);
            }
        }
        public void Trigger<T1, T2, T3>(string key, T1 param1, T2 param2, T3 param3)
        {
            if (eventTable.TryGetValue(key, out var del) && del is Action<T1, T2, T3> action)
            {
                action.Invoke(param1, param2, param3);
            }
        }
        #endregion

        public void RemoveEvent(string key)
        {
            if (eventTable.ContainsKey(key))
                eventTable.Remove(key);
        }


        public void Clear()
        {
            eventTable.Clear();
        }
    }
}


