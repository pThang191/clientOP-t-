using System.Diagnostics;
using System;
[System.Serializable]
public class ItemTemplate
{
    public short _id;

    public byte _type;
    public sbyte _typeBody;

    public sbyte _gender;

    public string _name;

    public string[] _subName;

    public string _description;

    public int _level;

    public short _iconID;

    public short _part;

    public bool _isUpToUp;

    public int _w;

    public int _h;

    public long _strRequire;

    public void ConvertTypeBody(byte i)
    {
        switch (i)
        {
            case 3:
                _typeBody = 0;
                break;
            case 1:
                _typeBody = 1;
                break;
            case 2:
                _typeBody = 2;
            break;
                case 4:
                _typeBody = 3;
                break;
            case 5:
                _typeBody = 4;
                break;
            case 6:
                _typeBody = 5;
            break;
                
            default:
                _typeBody = -1;
                break;
        }
    }
    public ItemTemplate()
    {
       
    }

    public ItemTemplate(short templateID, byte type, sbyte gender, string name, string description, sbyte level, int strRequire, short iconID, short part, bool isUpToUp)
    {
        _id = templateID;
        this._type = type;
        this._gender = gender;
        this._name = name;
        this._description = description;
        this._level = level;
        this._strRequire = strRequire;
        this._iconID = iconID;
        this._part = part;
        this._isUpToUp = isUpToUp;
    }
}
