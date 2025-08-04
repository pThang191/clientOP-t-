using CharacterScript.Enemy;
using System;
using UnityEngine;
namespace Data
{
    [System.Serializable]
    public class MobData
    {
        public int _idEnemy;
        public int _indexEnemy;
        public string _nameEnemy;
        public float _xEnemy;
        public float _yEnemy;
        public long _hpEnemy;
        public long _maxHp;     
        public int _lever;     
        public int _status;
        public int _levelBoss;
        public bool _isBoss;
        public bool _isDontMove;
        public int _level;
        public bool _isDie;
        public int _type;
        public float _distanceMove;
        public int _speed;

    }
}

