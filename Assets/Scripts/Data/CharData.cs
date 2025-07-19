using System;
using System.Collections.Generic;
namespace Data
{
    [System.Serializable]
    public class CharData
    {
        public int _potentialPoint;
        public int _TotalPoint;
        public int _pointDamage;
        public int _pointHP;
        public int _pointMP;
        public int _pointGiap;
        public int _pointXuyenGiap;      
        public int _skillPoint;
        public bool _isBoss;
        public bool _isDie;
        public int _gender;//nam nu
        public int _hair;//1-6
        public int _face;//1-6
        public int _bag;        
        public int _level;
        public int _class;
        public int _pk;
        public int _playerId;
        public string _namePlayer;
        public int _status;
        public int _typePK=-1;
        public string textPK=string.Empty;
        public long _exp;
        public long _expCurent;
        public long _expToUp;
        public long _hp;
        public long _mp;
        public long _hpFull;
        public long _mpFull;
        public long _damageFull;
        public long _defFull;
        public int _critFull;
        public int _DamagecritFull;
        public long _originHP;
        public long _originMP;
        public long _hpPerS;
        public long _mpPerS;
        public int _penetration;
        public int _CounterRate;
        public int _CritDamageReduction;
        public int _SkillDamageReduction;
        public int _DamageToMonsters;
        public long _originDamage;
        public int _originDef;
        public int _originCrit;
        public long _dodge;
        public long _Precision;
        public float _Speed;       
        public int _mounthid;
        public int _teleport;
        public long _luongKhoa;
        public long _luong;
        public long _yen;
        public float _x;
        public float _y;
        public float _z;
        public float _key;
        public int _roleInParty = -1;
        public int _roleInClan = -1;
        public int _bagLenght = -1;
        public int _boxLenght = -1;
        public Task _taskMaint;
        public List<Skill> _Skills = new List<Skill>();
        public List<Skill> _SkillsAll = new List<Skill>();
        public List<sbyte> _skillbar;
        public Clan _clan = new Clan();
        public Skill _myskill;
        public Party _parrty = new Party();
        public List<int> _listFriend = new List<int>();
        public List<Item> _listItemBag = new List<Item>();
        public List<Item> _listItemBox = new List<Item>();
        public List<Item> _ListItemBody = new List<Item>();
        //pointHokage
        public int _pointHokageVukhi;
        public int _pointHokageNon;
        public int _pointHokageAo;
        public int _pointHokageQuan;
        public int _pointHokageGiay;
        public int _pointHokageGang;
        public int _pointHokageLien;
        public int _pointHokageNhan;
        public int _pointHokageNgocBoi;
        public int _pointHokagePhu;
        public CharData()
        {

        }
        public Item FindItembyIndexUI(int indexUI)
        {
            foreach (Item item in _listItemBag)
            {
                if (item._indexUI == indexUI)
                {
                    return item;
                }
            }
            return null;
        }

        public int Findweapon()
        {
            foreach (var data in _ListItemBody)
            {
                if (data._template._typeBody == 0)
                {
                    return data._template._level;
                }
            }
            return 0;
        }

    }
}

