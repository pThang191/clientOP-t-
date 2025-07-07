
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class TitleMapData {
    public int _mapID;
    public sbyte _planetID;
    public int _tileID;
    public int _bgID;
    public int _typeMap;
    public string _mapName = string.Empty;
    public int _zoneID;
    public int _bgType;
    public List<Waypoint> _lstWayPoint = new List<Waypoint>();


}

[System.Serializable]
public class Waypoint   {
    public float _x;
    public float _y;
    public bool _isEnter;
    public bool _isOffline;
    public string _name;
    public int _type;

    public event Action OnClean;

    public Waypoint(float minX, float minY, int isEnter, bool isOffline, string name) {
        this._x = minX;
        this._y = minY;
        this._type = isEnter;
        this._isOffline = isOffline;
        this._name = name;
    }

  
    internal void Clean() {
        OnClean?.Invoke();
    }
}





