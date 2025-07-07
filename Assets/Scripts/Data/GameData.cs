
using Data;
using System.Collections.Generic;
using System.Linq;

public class GameData : Singleton<GameData> {
    public TitleMapData _titleMapData = new();
    public CharData _DataMain = new();
    public List<CharData> _CharacterInMap = new();
    public List<MobData> _mobDatas = new();
    public List<NpcData> _npcDatas = new();
    public List<ItemMapData> _itemMapDatas = new();

    public CharData FindPlayerInMap(int id) {
        return (_DataMain != null && _DataMain._playerId == id) ? _DataMain : _CharacterInMap.FirstOrDefault(x => x._playerId == id);
    }
    public MobData FindMobInMap(int id)
    {
        return _mobDatas.FirstOrDefault(x => x._indexEnemy == id);
    }

    public NpcData FindNpcInMap(int id) { return _npcDatas.FirstOrDefault(x => x._npcId == id); }
    
}


