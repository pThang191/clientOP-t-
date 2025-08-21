[System.Serializable]
public class Skill
{
  
    public SkillTemplate template;
    public short _Id=-1;
    public short _SkillId;
    public bool _isActive;
    public bool _isDemonSkill;
    public int _Point;
    public int _maxPoint;
    public int _Type;
    public long _PowRequire;
    public long lastTimeUseThisSkill;
    public int _coolDown;
    public float _Damage;
    public float _DamageElement;
    public float _dx;
    public float _dy;
    public int _maxFight;
    public int _manaUse;
    public int _perManaUse;
    public int _perHpUse;
    public SkillOption[] _options;
    public bool _paintCanNotUseSkill;
    public string _DamageInfo;
    public string _Description;
    public string _Name;
    public string _MoreInfo;
    public short _price;
    public short _curExp;
    public int _timeBar = 0;
    public int CoolDownBar()
    {
        if (_Id == 1)
            return _coolDown;
        return _coolDown;
    }
    public string strCurExp()
    {
        if (_curExp / 10 >= 100)
        {
            return "MAX";
        }
        if (_curExp % 10 == 0)
        {
            return _curExp / 10 + "%";
        }
        int num = _curExp % 10;
        return _curExp / 10 + "." + num % 10 + "%";
    }

    public string strTimeReplay()
    {
        if (_coolDown % 1000 == 0)
        {
            return _coolDown / 1000 + string.Empty;
        }
        int num = _coolDown % 1000;
        return _coolDown / 1000 + "." + ((num % 100 != 0) ? (num / 10) : (num / 100));
    }
}
