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
            case <= 4:
                _typeBody = 0;
                break;
            case 5:
                _typeBody = 1;
                break;
            case 6:
                _typeBody = 2;
            break;
                case 7:
                _typeBody = 3;
                break;
            case 8:
                _typeBody = 4;
                break;
            case 9:
                _typeBody = 5;
            break;
                case 10:
                _typeBody = 6;
                break;
            case 11:
                _typeBody = 7;
            break;
                case 12:
                _typeBody = 8;
                break;
            case 13:
                _typeBody = 9;
                break;
            case 14:
                _typeBody = 10;
                break;
            case 15:
                _typeBody = 11;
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
