using UnityEditor;

[System.Serializable]
public class ItemOption
{
    public int _param;
    public sbyte _active;
    public sbyte _activeCard;
    public int _optionColor;
    public long _min;
    public long _max;
    public int _type;
    public ItemOptionTemplate _optionTemplate;
    public ItemOption(){}
    public ItemOption(int optionTemplateId, string name, int param,long min=0, long max = 0, int color=0, int type=0, int active=0)
    {
        _optionTemplate = new ItemOptionTemplate();
        if (optionTemplateId == 22)
        {
            optionTemplateId = 6;
            param *= 1000;
        }
        if (optionTemplateId == 23)
        {
            optionTemplateId = 7;
            param *= 1000;
        }
        _optionTemplate.id = optionTemplateId;
        _optionTemplate.name = name;
        this._param = param;
        this._optionColor = color;
        this._min = min;
        this._max = max;
        this._type = type;
        this._active = (sbyte)active;
        //optionTemplate = GameScr.gI().iOptionTemplates[optionTemplateId];
    }  
}
