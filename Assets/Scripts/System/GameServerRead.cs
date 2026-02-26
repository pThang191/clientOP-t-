using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UIScripts.SystemUI;
using UIScripts.UIHUD;
using UIScripts.UIOverlay;
using UnityEngine;

using Sirenix.OdinInspector;
using UIScripts.UIWindow;

using System.Linq;
using Cysharp.Threading.Tasks;
using Data;
using CharacterScript.Player;
using TMPro;
using NUnit.Framework.Interfaces;




public partial class GameServer
{
    UIManager _Uimanager => UIManager.Instance;
    GameEvent _gameEvent => GameEvent.Instance;
    GameData _gameData => GameData.Instance;
    private GameObject _player;
    private CharData _charData;
    private MobData _mobData;
    #region HandleMes
    private void HandleMessage(Message message)
    {
        if (message.Command != 9 && message.Command !=23)
            MainLog.Log("Mess Nhận", message.Command.ToString(), ReadColor.Gold);
        switch (message.Command)
        {
            case 0://login
                {
                    if (!LoginSceneManager.HasInstance) return;
                    LoginSceneManager.Instance.LoginSuccess();
                }
                break;
            case 1://Create char
                {
                    if (!LoginSceneManager.HasInstance) return;
                    LoginSceneManager.Instance.ActiveCreateCharacter();
                }
                break;
            case 2://Charinfo
                {
                    LoadCharInfo(message);
                }
                break;
            case 3://infoBody
                {
                    LoadInfoBody(message);
                }
                break;
            case 4://infoBag
                {
                    LoadInfoBag(message);

                }
                break;
            case 5://LoadMiss
                {
                    LoadMission(message);
                }
                break;
            case 6://UpdateMissison
                {
                    try
                    {
                        _gameData._DataMain._yen = message.readInt();
                        _gameData._DataMain._luong = message.readInt();
                        _gameData._DataMain._luongKhoa = message.readInt();
                        _gameEvent.Trigger(ListEvent.Currency.ToString());
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 7://updatemap
                {

                    UpdateMap(message);
                    if (UIManager.HasInstance)
                    {
                        _Uimanager.CloseAllWindow();
                        _Uimanager.CloseAllOverlay();
                        _Uimanager.Get<UILoading>(WindowType.UI_Loading).OpenMe();
                        GameEvent.Instance.Trigger(ListEventGame.Game_LoadMap.ToString());
                    }
                }
                break;
            case 8://MessSUb
                {
                    MessageSubCommand(message);
                }
                break;
            case 9://CharMove
                {
                    MoveChar(message);
                }
                break;
            case 10://playerdie
                {
                    PlayerDie(message);
                }
                break;
            case 11://playerLive
                {
                    PlayerLive(message);
                }
                break;
            case 12://Add PlayerInmap
                {
                    PlayerJoinMap(message);
                }
                break;
            case 13://setpos
                {
                    SetPos(message.readInt(), message.readFloat(), message.readFloat());
                }
                break;
            case 14://updatehpcharinmap
                {
                    UpdateHPCharInMap(message);
                }
                break;
            case 15://activenpc
                {
                    ActiveNPC(message);
                }
                break;
            case 16://congyen
                {
                    try
                    {
                        long yen = message.readInt();//yen

                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 17:
                //int iditemdelete= message.readShort();//index
                break;
            case 18://updatehpQuaiMain
                {
                    UpdateHpQuai(message);
                }
                break;
            case 19://quai hoi sinh
                {
                    MonsterRespawn(message);
                }
                break;
            case 20://quaidie
                {
                    MonsterDie(message);
                }
                break;
            case 21://thachdau
                {
                    try
                    {
                        message.readInt();//id thachdau
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 22://tudongluyentap
                bool value = message.readBool();
                break;
            case 23://quaidanh
                {
                    EnemyAttack(message);
                }
                break;
            case 24://updatekinhnghiem
                {
                    try
                    {
                        long exp = message.readLong();//exp                      
                        _gameData._DataMain._expCurent += exp;
                        if (_gameData._DataMain._expCurent > _gameData._DataMain._expToUp)
                        {
                            _gameData._DataMain._expCurent -= _gameData._DataMain._expToUp;
                        }
                        if (!GameController.HasInstance) return;
                        _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                        _gameEvent.Trigger(ListEvent.UpdateInfoPlayer.ToString());
                        CharacterPlayer characterPlayer = GameController.Instance._mainCharacter;
                        if (characterPlayer != null)
                        {
                            characterPlayer.PlusExp(exp);
                        }
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 25://Quaihoimau
                {
                    EnemyHealth(message);
                }
               
                break;
            case 26://itemmap
                {
                    AddItemMap(message);
                }
                break;
            case 27://cleanmap
                try
                {
                    GameController.Instance.CleanMap();
                }
                catch (Exception ex)
                {
                    MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                }
                break;
            case 28://Chatzone
                {
                    ChatZone(message);

                }
                break;
            case 29://CharleaveMap
                {
                    CharLeaveMap(message);

                }
                break;
            case 30://Chattodung
                {
                    ServerNoti(message);
                }
                break;
            case 31://Chatkhi lam gi do
                {
                    ChatNoting(message);
                }
                break;
            case 32://thanh chat chay duoi
                {
                    ServerChat(message);
                }
                break;
            case 33://npc chat
                {
                    NPCChat(message);
                }
                break;
            case 34://world
                {
                    WorldChat(message);
                }
                break;
            case 35://privateChat
                {
                    PrivateChat(message);
                }
                break;
            case 36://itemtime
                {
                    ItemTime(message);
                }
                break;
            case 37:
                {
                    BuyItem(message);
                }

                break;
            case 38://sellitem
                {
                    SellItem(message);
                }
                break;
            case 39://moshop
                {
                    OpenShop(message);
                }
                break;
            case 40:
                {
                    DeleteItemInventory(message);
                }
                break;
            case 41:
                break;
            case 42://deleteItem
                {
                    DeleteItem(message);
                }
                break;
            case 43:
                break;
            case 44://openUIZone
                {
                    OpenUIZone(message);
                }
                break;
            case 45:
                break;
            case 46://ConfirmMenu
                {
                    ConfirmMenu(message);
                }
                break;
            case 47://npcchat pop
                {
                    try
                    {
                        short npcid = message.readShort();
                        message.readUTF();
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 48://closeUI
                {
                    try
                    {
                        sbyte close = message.readSByte();
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 49://Showinput;
                {
                    ShowInput(message);
                }
                break;
            case 50:
                break;
            case 51:
                break;
            case 52://OpenChest
                {
                    OpenChest(message);
                }
                break;
            case 53:
                break;
            case 54://die mainpk
                {
                    MainDie(message);
                }
                break;
            case 55:
                {
                    TradeItem(message);
                }
                break;
            case 56:
                {
                    AttackEnemy(message);

                }

                break;
            case 57:
                {
                    GetEffectMe(message);
                }
                break;
            case 58:
                {
                    GetEffect(message);
                }
                break;
            case 60://❤❤uplevel
                {
                    try
                    {
                        int level = message.readByte();//idplayer
                        long expcurrent = message.readLong();//expCurrent
                        long expToUP = message.readLong();//expToUp
                        Debug.Log("60:" + expcurrent);
                        int Potential = message.readInt();
                        int TotalPotential = message.readInt();
                        _gameData._DataMain._expCurent = expcurrent;
                        _gameData._DataMain._expToUp = expToUP;
                        _gameData._DataMain._level = level;
                        _gameData._DataMain._potentialPoint = Potential;
                        _gameData._DataMain._TotalPoint = TotalPotential;
                        _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                        _gameEvent.Trigger(ListEvent.UpdateInfoPlayer.ToString());
                        _gameEvent.Trigger(ListEvent.UpdatePotential.ToString());
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError("Xảy ra lỗi", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 61:
                {
                    Party(message);
                }
                break;
            case 62:
                {

                    Combine(message);
                }
                break;
            case 65://UPDATEiTEMbAG
                {
                    if (GameController.HasInstance)
                    {
                        //AddItemInventory(message);

                    }
                }
                break;
            case 66://UpdateItemBody
                {
                    //UpdateItemBody(message);
                }
                break;
            case 67://skillbar
                {
                    SetSkillbar(message);
                }
                break;
            case 68://cooldowskill
                {
                    SetcoolDownSkill(message);
                }
                break;
            case 70://CheckItemUpgrade
                {
                    CheckItemUpgrade(message);
                }
                break;
            case 71:
                {
                    NotiUpgrade(message);
                }
                break;
            case 72:
                {
                    GetInfoOther(message);
                }
                break;
            case 73:
                {
                    PartyInfo(message);
                }
                break;

            case -19:
                {
                    int index = message.readSByte();//index                     
                }
                break;
                ;
            case 74:
                {
                    GetInfoFriend(message);
                }
                break;
            case 75:
                {
                    GetPointHokage(message);
                }
                break;
            case 78:
                {
                    GetEffectSkill(message);
                }
                break;
            case 81:
                {
                    ChangeTypePK(message);
                }
                break;
            case 82:
                {
                    EnemyEff(message);
                }
                break;
            case 83:
                {

                    GetItemUpgrade(message);
                }
                break;
            case 84:
                { 
                    UpdateItemBodyOther(message);
                }
                break;

        }
    }
    #region UPdateItemBodyOther
    private void UpdateItemBodyOther(Message message)
    {
        int idplayer=message.readInt();
        int count=message.readByte();
        for(int i = 0; i < count; i++)
        {
            int itemid=message.readShort();
        }
    }
    #endregion
    #region EnemyEff
    private void EnemyEff(Message message)
    {
        try
        {
            message.readByte();
            byte index = message.readByte();
            bool isdontmove = message.readBool();
            byte status = message.readByte();
            MainLog.Log("EnemyEff: ", $"{index}___{isdontmove}____{status}", ReadColor.Blue);
            EnemyDontMove enemyDontMove = new EnemyDontMove()
            {
                _indexEnemy = index,
                _isDontMove = isdontmove,
                _status = status,
            };
            _gameEvent.Trigger<EnemyDontMove>(EnemyEvent.EnemyDontMove.ToString(), enemyDontMove);
        } catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }
      

    }
    #endregion
    #region
    private void GetItemUpgrade(Message message)
    {
        try
        {
            int type= message.readByte();
            switch (type)
            {
                case 0:
                    {
                        int beri = message.readInt();
                        float rate12 = message.readFloat();
                        int idStone = message.readShort();
                        string namestone = message.readUTF();
                        int quantity = message.readInt();
                        Debug.Log("70:" + idStone);
                        UIUpgarde UIM = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                        UIM.SetRateUpgradeItem(rate12, beri, idStone, quantity, namestone);
                    }
                   
                    break;
                case 1:
                    {
                        int gold = message.readInt();
                        float rate = message.readFloat();
                        UIUpgarde UIM = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                        UIM.SetInfoPuching(gold, rate);
                        
                    }
                    
                    break;
                case 2:
                    {
                        int gold = message.readInt();
                        float rate = message.readFloat();
                        int soluong=message.readInt();
                        UIUpgarde UIM = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                        UIM.SetInfoStone2(gold, rate, soluong);
                        
                    }
                   
                    break;
            }
        }catch(Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }
    }
    #endregion
    #endregion
    private void ChangeTypePK(Message message)
    {
        try
        {
            _charData = null;
            byte action = message.readByte();
            int idplayer = message.readInt();
            sbyte typePK = message.readSByte();
            string texttype = message.readUTF();
            _charData = _gameData.FindPlayerInMap(idplayer);
            if (_charData != null)
            {
                _charData._typePK = typePK;
                if (idplayer == GameData.Instance._DataMain._playerId)
                {
                    if (GameController.HasInstance)
                    {
                        //UIManager.Instance._UIPlayerHUD._buttonPK.GetComponentInChildren<TextMeshProUGUI>().text = texttype;
                    }
                    else
                    {
                        _charData.textPK = texttype;
                    }
                }
                else
                {
                    CharacterPlayer characterPlayer = GameController.Instance.FindPlayerInMap(idplayer);
                    if (characterPlayer != null)
                    {
                        if (typePK is 0)
                        {
                            characterPlayer.SetNameColor(ReadColor.Black);


                        }
                        else
                        {
                            characterPlayer.SetNameColor(ReadColor.Red);
                        }
                    }

                }
            }

        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);

        }
    }
    #region PointHokage
    public void GetPointHokage(Message message)
    {
        try
        {


        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);

        }

    }
    #endregion
    #region GetFriend
    public void GetInfoFriend(Message message)
    {
        try
        {
            int type = message.readSByte();//type

            switch (type)
            {
                case 0:
                    _gameData._DataMain._listFriend.Clear();
                    int count = message.readSByte();//count               
                    List<Friend> friends = new List<Friend>();
                    for (int i = 0; i < count; i++)
                    {
                        Friend friend = new Friend();
                        friend._id = message.readInt();
                        friend._head = message.readByte();
                        friend._name = message.readUTF();
                        friend._isOnline = message.readBool();
                        friend._gender = message.readByte();
                        friend._level = message.readByte();
                        friends.Add(friend);
                        _gameData._DataMain._listFriend.Add(friend._id);
                    }
                    _gameEvent.Trigger<List<Friend>>(ListEvent.GetFriend.ToString(), friends);
                    break;
                case 3:
                    int chaid = message.readInt();//chaid
                    bool isonline = message.readBool();//isonline
                    UIMessage uIMessage = _Uimanager.Get<UIMessage>(WindowType.UI_Message);
                    UIChatHUD uIChatHUD = _Uimanager.Get<UIChatHUD>(WindowType.UI_ChatHUD);
                    if (chaid == uIMessage._idPlayerSend || uIChatHUD.idfriend == chaid)
                    {
                        if (isonline)
                        {

                            var data = uIMessage.dataMessages.FirstOrDefault(x => x.id == uIMessage._idPlayerSend);
                            if (data != null)
                            {
                                data._message.Add(uIMessage._messcurrent);
                                uIMessage.CreatePanelChat(uIMessage._messcurrent);

                            }
                        }
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);

        }
    }
    #endregion
    #region Party
    public void PartyInfo(Message message)
    {
        List<PartyMember> partyMembers = new List<PartyMember>();
        int partyid = message.readInt();
        Debug.Log("idparty" + partyid);
        if (partyid == -1)
        {
            _Uimanager.Get<UIParty>(WindowType.UI_Party).CloseMe();
            _gameData._DataMain._roleInParty = -1;
            _Uimanager.Get<UIMessage>(WindowType.UI_Message)._ListMessPartyChat.Clear();
            return;
        }
        int partyMemberCount = message.readInt();
        for (int i = 0; i < partyMemberCount; i++)
        {
            PartyMember partyMember = new PartyMember();
            partyMember._partyMemberId = message.readInt();//memberid
            partyMember._partyMemberName = message.readUTF();//memberName
            partyMember._partyMemberRole = message.readSByte();//chucvu
            partyMember._partyMemberGender = message.readByte();//Gender
            partyMember._partyMemberLevel = message.readByte();//level
            partyMember._partyMemberHair = message.readByte();//hair
            partyMember._partyMemberHair = message.readByte();//face
            int count=message.readByte();
            List<int> ints = new List<int>();
            for(int j = 0; j < count; j++)
            {
                int c=message.readShort();
                ints.Add(c);
            }
            partyMember._itemUse = ints;
            if (partyMember._partyMemberId == _gameData._DataMain._playerId)
            {
                _gameData._DataMain._roleInParty = partyMember._partyMemberRole;
                _gameData._DataMain._parrty._partyID = partyid;
            }
            partyMembers.Add(partyMember);
        }
        _Uimanager.Get<UIParty>(WindowType.UI_Party).SetMember(partyMembers);
    }
    public void Party(Message message)
    {
        int type = message.readSByte();
        Debug.Log("61" + type);
        switch (type)
        {
            case 0:
                {
                    List<Party> players = new List<Party>();
                    int countParty = message.readSByte();
                    Debug.Log("61___" + countParty);
                    for (int i = 0; i < countParty; i++)
                    {
                        Party p = new Party();
                        p._partyID = message.readInt();//idparty
                        p._partyName = message.readUTF();//namepaty
                        p._partyLeaderName = message.readUTF();//namedoitruong
                        p._partyMemCount = message.readByte();//số thành viên
                        p._partyMaxMemCount = message.readByte();//maxthanhvien
                        p._partyLeaderID = message.readInt();//iddoitruong                                           
                       /* p._partyLeaderHair = message.readByte();//hair
                        p._partyLeaderFace = message.readByte();//hair*/
                        players.Add(p);
                    }
                    _Uimanager.Get<UIParty>(WindowType.UI_Party).Set(players);
                }
                break;

            case 7 or 2:
                {
                    MessageChat messageChat = new MessageChat();
                    message.readInt();//id
                    messageChat.id = message.readInt();//idplayer
                    messageChat.name = message.readUTF();//name
                    messageChat.role = message.readSByte();//role
                    messageChat.time = message.readLong();//time
                    messageChat.text = message.readUTF();//text                  
                    if (type == 7)
                    {
                        messageChat.IsInviteParty = false;
                        _Uimanager.Get<UIMessage>(WindowType.UI_Message).SetMessagePartyChat(messageChat);

                    }
                    if (type == 2 && _gameData._DataMain._roleInParty == 0)
                    {
                        messageChat.IsInviteParty = true;
                        _Uimanager.Get<UIMessage>(WindowType.UI_Message).SetMessagePartyChat(messageChat);
                        _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm).SetConfirm2(messageChat.text, 0, messageChat.id);

                    }
                }

                break;
            case 8:
                {
                    int idparty = message.readInt();//idparty
                    string text = message.readUTF();//text
                    int code = message.readInt();//code
                    Debug.Log("618" + idparty + "___" + code);
                    _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm).SetConfirm2(text, 1, idparty, code);
                }

                break;

        }
    }
    #endregion
    #region  InfoOther
    public void GetInfoOther(Message message)
    {
        CharData charData = new CharData();
        charData._namePlayer=message.readUTF();
        charData._hpFull= message.readInt();
        charData._mpFull= message.readInt();
        charData._damageFull= message.readInt();
        charData._defFull= message.readInt();
        charData._critFull= message.readShort();
        charData._DamagecritFull= message.readInt();
        charData._dodge= message.readShort();
        charData._penetration= message.readShort();
        charData._hpPerS= message.readInt();
        charData._mpPerS= message.readInt();
        charData._penetration= message.readShort();
        charData._CounterRate= message.readShort();
        charData._CritDamageReduction= message.readShort();
        charData._SkillDamageReduction= message.readShort();
        charData._DamageToMonsters= message.readShort();     
        charData._hp= message.readInt();
        charData._mp= message.readInt();
        charData._level= message.readByte();
        charData._expCurent= message.readLong();
        charData._expToUp= message.readLong();
        charData._exp= message.readLong();
        charData._mounthid = message.readShort();
        sbyte countAll = message.readSByte();//so do          
        for (int i = 0; i < countAll; i++)
        {
            int x = message.readShort();
            if (x == -1)
            {
                continue;
            }
            else
            {
                Item items = new Item();
                items._itemId = x;//id
                items._quantity = message.readInt();//qualiti
                items._template._name = message.readUTF();//name
                items._template._description = message.readUTF();//des
                items._template._type = message.readByte();//type
                items._template.ConvertTypeBody(items._template._type);
                items._template._gender = message.readByte();
                sbyte count1 = message.readSByte();//count
                items._itemOption = new ItemOption[count1];
                for (int j = 0; j < count1; j++)
                {
                    ItemOption itemOption = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readSByte());
                    items._itemOption[j] = itemOption;
                }
                items._template._level = message.readByte();//level              
                charData._ListItemBody.Add(items);

            }


        }
        _Uimanager.Get<UIInfoOther>(WindowType.UI_InfoOther).LoadInfoPlayer(charData);
        try
        {

        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }

    }
    #endregion
    #region NotiUpgrage
    public void NotiUpgrade(Message message)
    {
        int type = message.readSByte();//0 thatbai 1 thanhcong
        string info = message.readUTF();
        MainLog.Log($"case 71 nhận: {type}", info, ReadColor.Blue);
        switch (type)
        {
            case 0:
                if (GameController.HasInstance)
                {
                    _gameEvent.Trigger(ListEvent.Noti.ToString(), info);
                    UIUpgarde uIUpgarde = _Uimanager.Get<UIUpgarde>(WindowType.UI_Upgrade);

                }
                break;
            case 1:
                if (GameController.HasInstance)
                {

                    _gameEvent.Trigger(ListEvent.Noti.ToString(), info);
                    UIUpgarde uIUpgarde = _Uimanager.Get<UIUpgarde>(WindowType.UI_Upgrade);

                }
                break;
            case 2:
                if (GameController.HasInstance)
                {
                    UIUpgarde uIUpgarde = _Uimanager.Get<UIUpgarde>(WindowType.UI_Upgrade);
                    _gameEvent.Trigger(ListEvent.Noti.ToString(), info);
                }
                break;
        }

    }
    #endregion
    #region CombineUpgrage
    public void Combine(Message message)
    {
        int type = message.readSByte(); //0 nâng cấp đá khảm//1 ép da kham//2 Rèn đá Khảm
        string title = message.readUTF();
        //string info = message.readUTF();
        MainLog.Log("62 nang cap", type.ToString(), ReadColor.Gold);
        UIUpgarde uIUpgarde = _Uimanager.Get<UIUpgarde>(WindowType.UI_Upgrade);
        if (uIUpgarde == null) return;
        switch (type)
        {
            case 0:
                uIUpgarde.Set(TypeUpgarade.FrameUpgrageItem, title, type);
                uIUpgarde.OpenMe();
                break;
            case 1:
                uIUpgarde.Set(TypeUpgarade.FramePunchingEquipment, title, type);
                uIUpgarde.OpenMe();
                break;
            case 2:
                uIUpgarde.Set(TypeUpgarade.FrameUpgrageStone, title, type);
                uIUpgarde.OpenMe();
                break;
            case 3:
                uIUpgarde.Set(TypeUpgarade.FrameGemStone, title, type);
                uIUpgarde.OpenMe();
                break;
            case 4:
                uIUpgarde.Set(TypeUpgarade.FrameUpgrageDevilFruit, title, type);
                uIUpgarde.OpenMe();
                break;


        }
        uIUpgarde.OpenMe();
    }
    #endregion
    public void CheckItemUpgrade(Message message)
    {
        try
        {
            int type1 = message.readSByte();
            Debug.Log("dddd" + type1);
            switch (type1)
            {
                case 0 or 2:
                    {
                        Item item = new Item();
                        item._itemId = message.readShort();//id item
                        item._indexUI = message.readInt();//index UI
                        item._quantity = message.readInt();//qulity                     
                        item._template._name = message.readUTF();//name
                        item._template._description = message.readUTF();//des
                        byte type = message.readByte();//type
                        item._template._type = type;
                        item._template.ConvertTypeBody(item._template._type);
                        item._template._strRequire = message.readLong();//require
                        Debug.Log("70:" + item._itemId);
                        sbyte count2 = message.readSByte();//countop
                        item._itemOption = new ItemOption[count2];
                        for (int k = 0; k < count2; k++)
                        {
                            ItemOption option = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readByte());
                            item._itemOption[k] = option;
                        }
                        item._template._level = message.readShort();//level
                        UIUpgarde UIM = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                        UIM.SetInfoUpgradeItem(item);
                        UIM.SetInfoStone(item);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }
    }
    #region Skill + CooldownSkill
    public void GetEffectSkill(Message message)
    {
        try
        {
            short idskill = (short)message.readInt();
            short skillid = (short)message.readInt();
            int target=message.readByte();
            int countp=message.readByte();
            int charidDung = message.readInt();//id sử dụng           
            int action = message.readByte();//id sử dụng           
            byte countMob = message.readByte();
            CharacterPlayer characterPlayer1 = GameController.Instance.FindPlayerInMap(charidDung);
            characterPlayer1._Animation._isSkill = true;
            Debug.Log("78:mob" + idskill + "___" + skillid + "___" + charidDung+"___"+ countp+"___"+action);         
            if (countMob > 0)
            {
                List<byte> bytes = new List<byte>();
                List<MobData> _ListMob = new List<MobData>();
                for (int i = 0; i < countMob; i++)
                {
                    byte indexMob = message.readByte();
                    MainLog.Log("Indexquai:", $"{indexMob}", ReadColor.Blue);
                    bytes.Add(indexMob);
                    MobData mobData1 = GameData.Instance.FindMobInMap(indexMob);
                    if (mobData1 != null)
                    {
                        _ListMob.Add(mobData1);
                    }
                }
                CharacterTarger characterTarger = new CharacterTarger()
                {
                    _idSkill = idskill,
                    _charid = charidDung,
                    _skillid = skillid,
                    _mobDatas = _ListMob,
                    _charDatas = null,
                    countp = countp,
                    action = action,
                    
                };
               
                _gameEvent.Trigger<CharacterTarger>(PlayerEvent.ActionAttack.ToString(), characterTarger);

            }
           
            byte countPlayer = message.readByte();
            Debug.Log("78:player" + countPlayer);
            if (countPlayer > 0)
            {
                CharacterPlayer characterPlayer = GameController.Instance.FindPlayerInMap(charidDung);
                characterPlayer._Animation.SetPlaySkill(idskill, countp);
                List<int> ints = new List<int>();
                for (int i = 0; i < countPlayer; i++)
                {
                    int idchartrung = message.readInt();
                    if (idskill is 13)
                    {

                        AttackPlayer(idskill, idchartrung);
                    }
                }
               

            }
            byte countBoss = message.readByte();
            Debug.Log("78:Boss" + countBoss);
            if (countBoss > 0)
            {
                for (int i = 0; i < countBoss; i++)
                {
                    int idchartrung = message.readInt();
                }
            }
            
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }
        finally
        {
            message.cleanup();
        }

    }
    public void GetEffectMe(Message message)
    {
        sbyte type = (sbyte)message.readByte();
        int charidDung = message.readInt();//id sử dụng
        short b8 = (sbyte)message.readShort();
        byte action = message.readByte();
        MainLog.Log($"Nhan Eff {b8}", $"   {type}   {charidDung}", ReadColor.Yellow);
        CharacterTarger characterTarger = new CharacterTarger()
        {
            _idSkill = b8,
            _charid = charidDung,
            _skillid = b8,
            _type=type,
            _mobDatas = null,
            _charDatas = null,
            countp = b8
        };
        _gameEvent.Trigger<CharacterTarger>(PlayerEvent.ActionAttack.ToString(), characterTarger);
    }
    public void GetEffect(Message message)
    {
        sbyte type = (sbyte)message.readByte();
        sbyte b8 = (sbyte)message.readByte();
        if (b8 == 0)
        {
            int ideff = message.readShort();
            int charidTrung = message.readInt();//id trung
            int charidDung = message.readInt();//id sử dụng
        }
        else
        {

        }

    }

    public void SetcoolDownSkill(Message message)
    {
        try
        {
            byte countskill = message.readByte();
           
            for (int i = 0; i < countskill; i++)
            {
                int num45 = message.readShort();
                int num46 = message.readInt();
                Debug.Log("timebar" + num45 +"___"+num46);

                foreach (Skill skill in _gameData._DataMain._Skills)
                {
                    if (skill._SkillId == num45)
                    {
                        if (num46 < skill._coolDown)
                        {
                            skill.lastTimeUseThisSkill = MSystem.currentTimeMillis() /*+ num46*/;
                            skill._timeBar = num46;
                            if(UIManager.HasInstance)
                            foreach (var data in UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD)._skillSlots)
                            {
                              
                                data.SetCoolDown(skill._timeBar);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }

    }
    public void SetSkillbar(Message message)
    {
        try
        {
            int Count = message.readByte();
            Debug.Log("SKillBar:" + Count);
            _gameData._DataMain._skillbar.Clear();
            for (int l = 0; l < Count; l++)
            {
                _gameData._DataMain._skillbar.Add(message.readSByte());
                Debug.Log("SKillBar:" + _gameData._DataMain._skillbar[l]);
            }

        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command}", ex.ToString(), ReadColor.Yellow);
        }

    }
    private void useSkill(Skill skill)
    {
        try
        {
            if (skill == null) return;
            if (_gameData._DataMain._myskill == null)
            {
                _gameData._DataMain._myskill = skill;
            }
            _gameData._DataMain._Skills.Add(skill);
            _gameEvent.Trigger(ListEvent.UpdateSkill.ToString());
        }
        catch (Exception e) { }

    }
    #endregion
    #region  MessSub
    public void MessageSubCommand(Message message)
    {
        sbyte b = message.readSByte();
        MainLog.Log($"Mess Nhận {message.Command} SubCommand:", b.ToString(), ReadColor.LightGray);
        switch (b)
        {
            case 0:
                {
                    try
                    {

                        _gameData._DataMain._playerId = message.readInt();//character.Id                      
                        _gameData._DataMain._taskMaint._taskId = message.readSByte();//character.InfoTask.Id
                        _gameData._DataMain._gender = message.readSByte();//character.InfoChar.Gender
                        _gameData._DataMain._hair = message.readByte();//character.InfoChar.Hair
                        _gameData._DataMain._face = message.readByte();//character.InfoChar.Hair
                        _gameData._DataMain._level = message.readByte();//character.InfoChar.Level
                        _gameData._DataMain._eyes = message.readByte();//character.InfoChar.Level
                        _gameData._DataMain._class = message.readSByte();
                        _gameData._DataMain._namePlayer = message.readUTF();//character.Name
                        _gameData._DataMain._typePK = message.readByte();//character.InfoChar.TypePk                    
                        int count0s = message.readByte();//countSkill                      
                        for (int i = 0; i < count0s; i++)
                        {
                            Skill skillchar = new Skill();
                            skillchar._Id = (short)message.readInt();
                            skillchar._SkillId = (short)message.readInt();
                            skillchar._Point = message.readByte();
                            skillchar._Type = message.readSByte();
                            skillchar._DamageInfo = message.readUTF();
                            skillchar._Description = message.readUTF();                          
                            skillchar._Name = message.readUTF();
                            skillchar._manaUse = message.readShort();
                            skillchar._perHpUse = message.readShort();
                            skillchar._perManaUse = message.readShort();
                            skillchar._coolDown = message.readInt();
                            skillchar._Damage = message.readInt();
                            skillchar._MoreInfo = message.readUTF();
                            skillchar._dx = message.readFloat();
                            skillchar._dy = message.readFloat();
                            skillchar._maxPoint = message.readByte();
                            skillchar._isActive = true;
                            _gameData._DataMain._Skills.Add(skillchar);
                        }

                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }


                break;
            case 1:
                {
                    try
                    {
                        _gameData._DataMain._yen = message.readLong();//yen
                        _gameData._DataMain._luongKhoa = message.readLong();//xu
                        _gameData._DataMain._luong = message.readLong();//luong
                        _gameEvent.Trigger(ListEvent.Currency.ToString());
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }

                }
                break;
            case 2:
                {
                    try
                    {
                        int idplayer = message.readInt();
                        int chp = message.readInt();
                        int shield = message.readInt();
                        if (idplayer == _gameData._DataMain._playerId)
                        {
                            _gameData._DataMain._hp = chp;
                            _gameData._DataMain._shield = shield;
                            _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                        }
                        Debug.Log("GiapAOo:" + shield);
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 3:
                {
                    try
                    {
                        int idplayer = message.readInt();
                        long cmp = message.readInt();
                        Debug.Log("mp:" + cmp);
                        if (idplayer == _gameData._DataMain._playerId)
                        {
                            _gameData._DataMain._mp = cmp;
                            _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                        }

                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 4:
                {
                    try
                    {
                        int speed = message.readInt();

                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);

                    }
                }
                break;
            case 5:
                {
                    try
                    {
                        int idplayer = message.readInt();
                        long hp = message.readInt();
                        long cHPFull = message.readInt();
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }
                break;
            case 6:
                {
                    try
                    {
                        int id = message.readInt();
                        int typePk = message.readSByte();
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }

                break;
            case 8:
                {
                    try
                    {
                        Skill skillAdd = new Skill();
                        skillAdd._Id = message.readShort();
                        skillAdd._SkillId = message.readShort();
                        skillAdd._Point = message.readByte();
                        skillAdd._Type = message.readSByte();
                        skillAdd._DamageInfo = message.readUTF();
                        skillAdd._Description = message.readUTF();
                        skillAdd._Name = message.readUTF();
                        skillAdd._manaUse = message.readShort();
                        skillAdd._perHpUse = message.readShort();
                        skillAdd._perManaUse = message.readShort();
                        skillAdd._coolDown = message.readInt();
                        skillAdd._Damage = message.readInt();                     
                        skillAdd._MoreInfo = message.readUTF();
                        skillAdd._dx = message.readFloat();
                        skillAdd._dy = message.readFloat();
                        skillAdd._isActive = true;
                        useSkill(skillAdd);
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }

                break;
            case 7:
                {
                    try
                    {
                        short id8 = message.readShort();
                        short SkillId = message.readShort();
                        short point = message.readByte();
                        int type = message.readSByte();
                        string damageInfo = message.readUTF();
                        string description = message.readUTF();
                        string name = message.readUTF();
                        int manaUse = message.readShort();
                        int perManaUse = message.readShort();
                        int PerHPUse = message.readShort();
                        int coolDown = message.readInt();
                        float damage = message.readInt();
                        float damageElement = message.readInt();
                        string moreInfo = message.readUTF();
                        float dx = message.readFloat();
                        float dy = message.readFloat();

                        for (int i = 0; i < _gameData._DataMain._Skills.Count; i++)
                        {
                            Skill skill = _gameData._DataMain._Skills[i];
                            if (skill._Id == id8)
                            {
                                skill._SkillId = SkillId;
                                skill._Point = point;
                                skill._Type = type;
                                skill._DamageInfo = damageInfo;
                                skill._Description = description;
                                skill._Name = name;
                                skill._manaUse = manaUse;
                                skill._coolDown = coolDown;
                                skill._Damage = damage;
                                skill._DamageElement = damageElement;
                                skill._MoreInfo = moreInfo;
                                skill._dx = dx;
                                skill._dy = dy;
                                skill._isActive = true;
                                break;

                            }
                        }
                        _gameEvent.Trigger(ListEvent.UpdateSkill.ToString());
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }

                break;
            case 13:
                {
                    try
                    {
                        message.readInt();
                        message.readLong();
                        message.readLong();
                    }

                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }
                }

                break;
            case 14:
                {
                    _gameData._DataMain._potentialPoint = message.readInt();
                    _gameData._DataMain._TotalPoint = message.readInt();
                    _gameData._DataMain._pointDamage = message.readInt();
                    _gameData._DataMain._pointHP = message.readInt();
                    _gameData._DataMain._pointMP = message.readInt();
                    _gameData._DataMain._pointGiap = message.readInt();
                    _gameData._DataMain._pointXuyenGiap = message.readInt();
                    if (GameController.HasInstance)
                    {
                        _gameEvent.Trigger(ListEvent.UpdatePotential.ToString());
                    }
                }
                break;
            case 15:
                {
                    try
                    {
                        byte count = message.readByte();
                        Debug.Log("cccccc" + count);
                        _gameData._DataMain._SkillsAll.Clear();
                        for (int i = 0; i < count; i++)
                        {
                            Skill skillAdd = new Skill();
                            skillAdd._Id = message.readShort();
                            skillAdd._isDemonSkill = message.readBool();
                            skillAdd._Type = message.readByte();
                            skillAdd._DamageInfo = message.readUTF();
                            skillAdd._Description = message.readUTF();
                            skillAdd._Name = message.readUTF();
                            skillAdd._SkillId = message.readShort();
                            skillAdd._Point = message.readByte();
                            skillAdd._manaUse = message.readShort();
                            skillAdd._perManaUse = message.readShort();
                            skillAdd._perHpUse = message.readShort();
                            skillAdd._perManaUse = message.readShort();
                            skillAdd._coolDown = message.readInt();
                            skillAdd._MoreInfo = message.readUTF();
                            skillAdd._Damage = message.readInt();                         
                            skillAdd._dx = message.readFloat();
                            skillAdd._dy = message.readFloat();
                            skillAdd._maxPoint = message.readByte();
                            skillAdd._isActive = false;
                            _gameData._DataMain._SkillsAll.Add(skillAdd);
                        }
                        if (GameController.HasInstance)
                            GameEvent.Instance.Trigger<List<Skill>>(ListEvent.GetallSkill.ToString(), _gameData._DataMain._SkillsAll);
                    }
                    catch (Exception ex)
                    {
                        MainLog.LogError($"Xuất Hiện lỗi {message.Command}{b}", ex.ToString(), ReadColor.Yellow);
                    }

                }
                break;
        }
    }
    #endregion

    #region LoadInfoCharMain
    private void LoadCharInfo(Message message)//2
    {
        try
        {
            _gameData._DataMain._hpFull = message.readInt();//HpFull  
            _gameData._DataMain._mpFull = message.readInt(); // MpFull            
            _gameData._DataMain._damageFull = message.readInt();//DamageFull 
            _gameData._DataMain._defFull = message.readInt();//DefenceFull            
            _gameData._DataMain._critFull = message.readShort();//CritFull    
            _gameData._DataMain._DamagecritFull = message.readInt();//CritFull    
            _gameData._DataMain._dodge = message.readShort();//DefenceFull        
            _gameData._DataMain._Precision = message.readShort();//Precision    
            _gameData._DataMain._hpPerS = message.readInt();
            _gameData._DataMain._mpPerS = message.readInt();
            _gameData._DataMain._penetration = message.readShort();
            _gameData._DataMain._CounterRate = message.readShort();
            _gameData._DataMain._CritDamageReduction = message.readShort();
            _gameData._DataMain._SkillDamageReduction = message.readShort();
            _gameData._DataMain._DamageToMonsters = message.readShort();
            _gameData._DataMain._hp = message.readInt();//Hp  
            _gameData._DataMain._mp = message.readInt();//Mp
            _gameData._DataMain._level = message.readByte();
            _gameData._DataMain._expCurent = message.readLong();
            _gameData._DataMain._expToUp = message.readLong();
            _gameData._DataMain._exp = message.readLong();
            _gameData._DataMain._mounthid = message.readShort();
            _gameData._DataMain._parrty._partyID = message.readInt();
            _gameData._DataMain._Speed = message.readByte();
            if (GameController.HasInstance)
            {
                _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                _gameEvent.Trigger(ListEvent.UpdateInfoPlayer.ToString());
                _gameEvent.Trigger(ListEvent.UpdatePotential.ToString());
                _gameEvent.Trigger(ListEvent.UpdatePointSkill.ToString());
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow);
        }

    }
    #endregion
    #region LoadInfoBody
    private void LoadInfoBody(Message message)
    {
        try
        {
            byte countAll = message.readByte();//so do          
            Debug.Log("Sodo:" + countAll);
            _gameData._DataMain._ListItemBody.Clear();
            for (int i = 0; i < countAll; i++)
            {
                Debug.Log("dothu:" + i);
                int x = message.readShort();   //byte
                if (x == -1)
                {
                    continue;
                }
                else
                {
                    Item items = new Item();
                    items._itemId = x;//id
                    items._quantity = message.readInt();//qualiti   byte
                    items._template._name = message.readUTF();//name
                    items._template._description = message.readUTF();//des
                    items._template._type = message.readByte();//type
                    items._template.ConvertTypeBody(items._template._type);
                    items._template._gender= message.readByte();
                    sbyte count1 = message.readSByte();//count
                    items._itemOption = new ItemOption[count1];
                    for (int j = 0; j < count1; j++)
                    {//                                         byte                                       byte                   byte            byte
                        ItemOption itemOption = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readSByte());
                        items._itemOption[j] = itemOption;
                    }
                    items._template._level = message.readSByte();//level    byte          
                    _gameData._DataMain._ListItemBody.Add(items);

                }


            }
            if (UIManager.HasInstance)
            {
                _gameEvent.Trigger(ListEvent.UpdateItemBody.ToString());
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow);

        }

    }
    #endregion
    void AttackEnemy(Message message)
    {
        try
        {
            int charid = message.readInt();   //int
            short id = message.readShort();   //byte
            short skillid = message.readShort();  //byte
            short mobCount = message.readShort(); //byte

            if (charid == _gameData._DataMain._playerId)
            {

                _Uimanager._UIPlayerHUD.SetCoolDownSkill(id);
                return;
            }
            List<MobData> mobData = new List<MobData>();
            for (int i = 0; i < mobCount; i++)
            {
                int mobindex = message.readByte();
                MobData mobData1 = GameData.Instance.FindMobInMap(mobindex);
                if (mobData1 != null)
                {
                    mobData.Add(mobData1);
                }
            }
           
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow);
        }


    }
    #region LoadInfoBag
    private void LoadInfoBag(Message message)
    {
        try
        {
            _gameData._DataMain._listItemBag.Clear();
            _gameData._DataMain._bagLenght = message.readShort();//độ dài hành trang   byte
            Debug.Log("soOOhanhtrang:" + _gameData._DataMain._bagLenght);
            short count4 = message.readShort();// số đồ trong hành trang   byte
            Debug.Log("sodohanhtrang:" + count4);
            for (short i = 0; i < count4; i++)
            {
                Item item = new Item();
                item._itemId = message.readShort();//id item  byte
                item._indexUI = message.readShort();//index UI  byte
                item._quantity = message.readInt();//quantity   byte
                item._template._name = message.readUTF();//name
                item._template._description = message.readUTF();//des                
                item._template._type = message.readByte();//type ;
                item._template.ConvertTypeBody(item._template._type);
                item._template._gender = message.readByte();
                byte count2 = message.readByte();//countop
                item._itemOption = new ItemOption[count2];
                for (int k = 0; k < count2; k++)
                {//                                       byte                                     byte              byte                    byte
                    ItemOption option = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readByte());
                    item._itemOption[k] = option;
                }
                item._template._level = message.readShort();//level   byte           
                _gameData._DataMain._listItemBag.Add(item);
            }
            if (UIManager.HasInstance)
            {
                GameEvent.Instance.Trigger(ListEvent.UpdateItemBag.ToString());
                var data = _Uimanager.Get<UIUpgarde>(WindowType.UI_Upgrade);
                if (data.isOpen)
                {
                    data.UpdateItemShow();
                    data.UpdateItem();
                }

            }


        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    #region LoadMission
    private void LoadMission(Message message)//5
    {
        try
        {
            short taskId = message.readByte(); //byte
            byte index3 = message.readByte();
            string str3 = message.readUTF();
            string str4 = message.readUTF();
            string[] array12 = new string[message.readByte()];
            string[] array13 = new string[array12.Length];
            short[] array14 = new short[array12.Length];
            int[] array15 = new int[array12.Length];
            int[] array16 = new int[array12.Length];
            short count = -1;
            for (int num159 = 0; num159 < array12.Length; num159++)
            {
                string str5 = message.readUTF();
                int idnpc = message.readByte();
                int idmap = message.readByte();//byte
                string str6 = message.readUTF();
                array14[num159] = -1;
                array12[num159] = str5;
                array15[num159] = idnpc;
                array16[num159] = idmap;
                if (!str6.Equals(string.Empty))
                {
                    array13[num159] = str6;
                }
            }
            try
            {
                count = message.readShort();//byte
                for (int num160 = 0; num160 < array12.Length; num160++)
                {
                    array14[num160] = message.readShort();
                }
            }

            catch (Exception)
            {

            }
            _gameData._DataMain._taskMaint = new Task((sbyte)taskId, (sbyte)index3, str3, str4, array12, array14, count, array13, array15, array16);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    #endregion
    #region UpdateMap
    private void UpdateMap(Message message)//7
    {
        try
        {
            _gameData._titleMapData._mapID = message.readByte();//mapid
            _gameData._titleMapData._mapName = message.readUTF();//namemap
            _gameData._titleMapData._zoneID = message.readByte();//zone
            _gameData._DataMain._x = message.readFloat();//x
            _gameData._DataMain._y = message.readFloat();//y         

            int count1 = message.readByte();//số cổng
            for (int i = 0; i < count1; i++)
            {
                Waypoint waypoint = new Waypoint(message.readFloat(), message.readFloat(), message.readByte(), message.readBool(), message.readUTF());
                _gameData._titleMapData._lstWayPoint.Add(waypoint);
                CreateBox(waypoint).Forget();
            }
            int count2 = message.readByte();// so quai
            for (int j = 0; j < count2; j++)
            {
                MobData mobData = new MobData();
                mobData._idEnemy = message.readShort();
                mobData._indexEnemy = message.readByte();//idquai
                mobData._isDie = message.readBool();//die
                mobData._isDontMove = message.readBool();//dontmove             
                mobData._level = message.readByte();//level   
                mobData._maxHp = message.readInt();//maxhp    int  
                mobData._hpEnemy = message.readInt();//hp     int
                mobData._xEnemy = message.readFloat();//x
                mobData._yEnemy = message.readFloat();//y             
                mobData._nameEnemy = message.readUTF();//name
                mobData._isBoss = message.readBool();////boss
                mobData._levelBoss = message.readByte();
                mobData._type = message.readByte();//type              byte                             //byte
                mobData._speed = message.readByte();//speed      byte
                mobData._distanceMove = message.readByte();//dítancemove   byte
                _gameData._mobDatas.Add(mobData);
                CreateEnemy(mobData).Forget();
            }
            Debug.Log("Data Enemy :" + count2);
            int count3 = message.readByte();// so npc
            for (int k = 0; k < count3; k++)
            {
                NpcData nPCData = new NpcData();
                //nPCData._status = message.readByte();
                nPCData._npcId = message.readByte();
                Debug.Log("NPCID:" + nPCData._npcId);
                nPCData._x = message.readFloat();
                nPCData._y = message.readFloat();
                nPCData._nameNpc = message.readUTF();
                _gameData._npcDatas.Add(nPCData);
                CreateNPC(nPCData).Forget();
            }
            Debug.Log("Data Npc :" + count3);
            int count4 = message.readByte();
            for (int l = 0; l < count4; l++)
            {
                ItemMapData itemMapData = new ItemMapData();
                itemMapData._itemMapID = message.readShort();
                itemMapData._idTemplateID = message.readShort();
                itemMapData._x = message.readFloat();
                itemMapData._y = message.readFloat();
                itemMapData._playerId = message.readInt();
                _gameData._itemMapDatas.Add(itemMapData);

            }
            message.readSByte();


        }

        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow);
        }
    }
    private async UniTaskVoid CreateBox(Waypoint waypoint)
    {
        while (GameController.Instance == null|| !PoolingContronller.HasInstance|| PrefabManager.Instance==null)
        {
            await UniTask.Yield();
        }      
        _gameEvent.Trigger<Waypoint>(ListEventGame.Game_LoadBox.ToString(), waypoint);
    }
    private async UniTaskVoid CreateEnemy(MobData mobData)
    {
        while (GameController.Instance == null)
        {
            await UniTask.Yield();
        }
        _gameEvent.Trigger<MobData>(ListEventGame.Game_LoadEnemy.ToString(), mobData);
    }
    private async UniTaskVoid CreateNPC(NpcData mobData)
    {
        while (GameController.Instance == null)
        {
            await UniTask.Yield();
        }
        _gameEvent.Trigger<NpcData>(ListEventGame.Game_LoadNPC.ToString(), mobData);

    }
    #endregion
    #region MoveChar
    private void MoveChar(Message message)
    {
        try
        {
            int anotherCharID = message.readInt();
            sbyte key = message.readSByte();
            float xPos = message.readFloat();
            float yPos = message.readFloat();
            short direction = message.readSByte();
            _charData = null;
            _charData = GameData.Instance.FindPlayerInMap(anotherCharID);
            if (_charData != null)
            {
                _charData._x = xPos;
                _charData._y = yPos;
                _charData._z = direction;
                _charData._key = key;
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    #region PlayerDie
    private void PlayerDie(Message message)
    {
        try
        {

            int idplayerdie = message.readInt();
            int typk = message.readSByte();//typk
            float x = message.readFloat();//x
            float y = message.readFloat();//y
            if (!GameController.HasInstance || !UIManager.HasInstance) { return; }
            _charData = _gameData.FindPlayerInMap(idplayerdie);
            if (idplayerdie == _gameData._DataMain._playerId)
            {
                _charData._x = x;
                _charData._y = y;
                _charData._isDie = true;
                _gameEvent.Trigger(ListEvent.PlayerDie.ToString());
                _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());

            }
            UIPlayerDie uIPlayerDie = _Uimanager.Get<UIPlayerDie>(WindowType.UI_PlayerDie);
            _gameEvent.Trigger<int>(ListEventGame.Game_PlayerDie.ToString(), idplayerdie);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    #region PlayerLive
    private void PlayerLive(Message message)//11
    {
        try
        {

            int idplayeLive = message.readInt();
            long hp = message.readInt();//hp   int
            long hpfull = message.readInt();//hpfull   int
            long mp = message.readInt();//mp     int
            long mpfull = message.readInt();//mpfull  int
            float x = message.readFloat();//x
            float y = message.readFloat();//y
            _charData = _gameData.FindPlayerInMap(idplayeLive);
            if (!GameController.HasInstance || !UIManager.HasInstance) return;
            if (idplayeLive == _gameData._DataMain._playerId)
            {
                _charData._hp = hp;
                _charData._hpFull = hpfull;
                _charData._mp = mp;
                _charData._mpFull = mpfull;
                _charData._isDie = false;
                _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
                _gameEvent.Trigger(ListEvent.PlayerLive.ToString());
            }
            UIPlayerDie uIPlayerDie = _Uimanager.Get<UIPlayerDie>(WindowType.UI_PlayerDie);
            _gameEvent.Trigger<int>(ListEventGame.Game_PlayerLive.ToString(), idplayeLive);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    #region PlayerJoinMap
    private async void PlayerJoinMap(Message message)//12
    {
        CharData charData = new CharData();
        message.readByte(); // Bỏ qua byte đầu

        charData._playerId = message.readInt();        // id player
        charData._hair = message.readByte(); // face 
        charData._face = message.readByte(); // hair 
        charData._clan = new Clan();
        charData._clan._ID = message.readShort();      // clanId

        charData._level = message.readByte();
        charData._eyes = message.readByte();
        charData._class = message.readSByte();
        charData._typePK = message.readByte();
        charData._gender = message.readByte();

        if (charData._clan._ID != -1 && charData._clan._ID != -100)
        {
            charData._namePlayer = message.readUTF();  // name
            charData._clan._name = message.readUTF();  // clan name
        }
        else
        {
            charData._clan._playerRole = message.readSByte(); // role clan (-1)
            charData._namePlayer = message.readUTF();         // name
            charData._clan._name = message.readUTF();         // clan name or text
        }
        charData._hp = message.readInt();
        charData._hpFull = message.readInt();
        charData._mp = message.readInt();
        charData._mpFull = message.readInt();       
        charData._x = message.readFloat();
        charData._y = message.readFloat();
        charData._mounthid = message.readShort(); 
        charData._Speed = message.readByte();
        int count=message.readByte();
        for (int i = 0; i < count; i++)
        {
            int iditem=message.readShort();
            charData._listItemBodyMe.Add(iditem);
        }
        _gameData._CharacterInMap.Add(charData);
        if (GameController.HasInstance)
            _gameEvent.Trigger<CharData>(ListEventGame.Game_PlayerJoinMap.ToString(), charData);
    }
    private async UniTaskVoid WaitForGameControllerThenDoAsync(Message message)
    {
        while (GameController.Instance == null)
        {
            await UniTask.Yield();
        }


    }
    #endregion
    private void SetPos(int playerid, float x, float y)
    {
        try
        {
            _charData = _gameData.FindPlayerInMap(playerid);
            if (!GameController.HasInstance)
                return;

        }
        catch (Exception ex) { MainLog.LogError("Xuất Hiện lỗi", ex.ToString(), ReadColor.Yellow); }
    }

    private void UpdateHPCharInMap(Message message)//14
    {

        try
        {
            int idnhanvat56 = message.readInt();
            long hp1 = message.readInt();    //int
            long hpMinus = message.readInt();  //int           
            bool flag4 = message.readBool();
            _charData = _gameData.FindPlayerInMap(idnhanvat56);
            if (!GameController.HasInstance) return;
            if (idnhanvat56 == _gameData._DataMain._playerId)
            {
                _gameData._DataMain._hp = hp1;
                _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());

            }
            else
            {
                _charData._hp = hp1;
            }
            CharacterPlayer player = GameController.Instance.FindPlayerInMap(idnhanvat56);
            if (player != null)
            {
                player.TakeDamage(hpMinus, flag4);
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow);
        }

    }

    private void ActiveNPC(Message message)
    {
        try
        {
            int idnpc15 = message.readSByte();//id npc
            bool active = message.readBool();

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #region HandleEnemy
    private void UpdateHpQuai(Message message)//18
    {
        try
        {
            int countEnemy = message.readByte();
            for (int i = 0; i < countEnemy; i++)
            {
                int indexquai = message.readSByte();//indexquai
                bool iscrit = message.readBool();//chimang          
                long damage = message.readInt();// damage   int            
                long hp = message.readInt();//hpcon  int
                Debug.Log("ChiMang:" + iscrit);
                EnemyTakeDamage enemyTakeDamage = new EnemyTakeDamage()
                {
                    _index = indexquai,
                    _hp = hp,
                    _damage = damage,
                    _iscrit = iscrit,
                };
                _gameEvent.Trigger<EnemyTakeDamage>(EnemyEvent.EnemyTakeDamage.ToString(), enemyTakeDamage);
            }

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    private void MonsterDie(Message message)//20
    {
        try
        {
            int countEnemy = message.readByte();
            for (int i = 0; i < countEnemy; i++)
            {
                int index = message.readSByte();//index quai
                _gameEvent.Trigger<int>(EnemyEvent.EnemyDead.ToString(), index);
            }

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    private void MonsterRespawn(Message message)//19
    {
        try
        {
            int index = message.readSByte();//index quai
            bool isboss = message.readBool();//isboss
            int level = 0;
            long hp = message.readInt();//hp  int
            EnemyRevive enemyRevive = new EnemyRevive()
            {
                _hp = hp,
                _level = level,
                _isboss = isboss,
                _index = index
            };
            _gameEvent.Trigger<EnemyRevive>(EnemyEvent.EnemyLive.ToString(), enemyRevive);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private void EnemyAttack(Message message)//23
    {
        try
        {
            int index = message.readSByte();//indexquai
            int player = message.readInt();//idnguoichoi
            int dame = message.readInt();//dame    //int
            int hp = message.readInt();//hp        int
            int shield = message.readInt();//hp        int
            if (player == _gameData._DataMain._playerId)
            {
                _gameData._DataMain._hp -= dame;
                if (_gameData._DataMain._hp < 0)
                {
                    _gameData._DataMain._hp = 0;
                }
                _gameEvent.Trigger(ListEvent.UpdatePlayer.ToString());
            }
            EnemyAttack enemyAttack = new EnemyAttack()
            {
                _dame = dame,
                _index = index,
                _idplayer = player,
                _hpPlayer = hp
            };
            _gameEvent.Trigger<EnemyAttack>(EnemyEvent.EnemyAttack.ToString(), enemyAttack);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private void EnemyHealth(Message message)//25
    {
        try
        {
            int index = message.readSByte();//index
            long hp = message.readInt();//hp   int
            _gameEvent.Trigger<int, long>(EnemyEvent.EnemyHealth.ToString(), index, hp);
            //_gameEvent.Trigger(ListEvent.UPdateOther.ToString());
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    #endregion
    private void AddItemMap(Message message)
    {
        try
        {
            ItemMapData data = new ItemMapData();
            data._itemMapID = message.readShort();
            data._idTemplateID = message.readShort();
            data._x = message.readFloat();
            data._y = message.readFloat();
            data._playerId = message.readInt();

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    private void CharLeaveMap(Message message)
    {
        try
        {
            int id = message.readInt();//idplayer
            _gameEvent.Trigger<int>(ListEventGame.Game_PlayerLeaveMap.ToString(), id);

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #region Chat
    private void ChatZone(Message message)
    {
        try
        {
            int playerid = message.readInt();//idplayer
            string textchat = message.readUTF();//         
            _charData = _gameData.FindPlayerInMap(playerid);
            if (!GameController.HasInstance) return;
            MessageChat messageChat = new MessageChat();
            messageChat.name = _charData._namePlayer;
            messageChat.text = textchat;
            messageChat.id = playerid;
            messageChat.gender = _charData._gender;//gender
            messageChat.level = _charData._level;//level
            messageChat.role = -1;
            messageChat.IsInviteParty = false;
            CharacterPlayer player = GameController.Instance.FindPlayerInMap(playerid);
            if (player != null)
            {
                player.ShowText(textchat);
            }


        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }



    private void ServerNoti(Message message)
    {
        try
        {
            string ui = message.readUTF();
            MainLog.Log("Key 30 trả thông báo:", ui, ReadColor.Green);
            if (GameController.HasInstance)
            {
                _Uimanager._UIPlayerHUD.listTextWorld.Add(ui);
            }
            else
            {
                LoginSceneManager.Instance.ActiveThongBao(ui);
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }

    private void ChatNoting(Message message)
    {
        try
        {
            string ui = message.readUTF();
            MainLog.Log("Key 31 trả thông báo:", ui, ReadColor.Green);
            if (GameController.HasInstance)
            {
                _gameEvent.Trigger(ListEvent.Noti.ToString(), ui);
            }
            else
            {
                LoginSceneManager.Instance.ActiveThongBao(ui);
            }

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }

    private void ServerChat(Message message)
    {
        try
        {
            string ui = message.readUTF();
            if (GameController.HasInstance)
            {
                _Uimanager._UIPlayerHUD.listTextWorld.Add(ui);
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    private void NPCChat(Message message)
    {
        try
        {
            message.readShort();//idnpc
            message.readUTF();//
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    private void WorldChat(Message message)//34
    {
        try
        {
            MessageChat messageChat = new MessageChat();
            messageChat.name = message.readUTF();//name
            messageChat.text = message.readUTF();//mess
            messageChat.id = message.readInt();//id
            messageChat.gender = message.readByte();//gender  byte
            messageChat.level = message.readByte();//level    byte
            messageChat.role = -1;
            messageChat.IsInviteParty = false;
            if (!GameController.HasInstance) return;
            _Uimanager.Get<UIMessage>(WindowType.UI_Message).SetMessageWorldChat(messageChat);

            _Uimanager.Get<UIWorldChat>(WindowType.UI_WorldChat).SetMessChat(messageChat);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    private void PrivateChat(Message message)//35
    {
        try
        {
            MessageChat messageChat = new MessageChat();
            messageChat.id = message.readInt();//idbanbe          
            messageChat.name = message.readUTF();//name
            messageChat.text = message.readUTF();//chat
            message.readByte();//gender     byte
            messageChat.level = message.readByte();//level  byte
            messageChat.role = -1;
            messageChat.IsInviteParty = false;
            _Uimanager.Get<UIMessage>(WindowType.UI_Message).SetMessage(messageChat);

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion

    #region HandleItem + ShopNpc
    private void AddItemInventory(Message message)
    {
        Item item = new Item();
        item._itemId = message.readShort();//id item
        item._indexUI = message.readByte();//index UI
        item._quantity = message.readInt();//qulity
        Debug.Log("65:" + item._quantity + "___" + item._itemId);
        item._template._name = message.readUTF();//name
        item._template._description = message.readUTF();//des
        byte type = message.readByte();//type
        item._template._type = type;
        item._template.ConvertTypeBody(item._template._type);
        item._element = message.readByte();//element
        sbyte count2 = message.readSByte();//countop
        item._itemOption = new ItemOption[count2];
        for (int k = 0; k < count2; k++)
        {
            ItemOption option = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readSByte(), message.readSByte());
            item._itemOption[k] = option;
        }
        item._template._level = message.readByte();//level
        if (!GameController.HasInstance) return;
        if (item._quantity > 0)
        {
            _gameEvent.Trigger<Item>(ListEvent.AddItemInventory.ToString(), item);

        }
        else
        {
            _gameEvent.Trigger<Item>(ListEvent.RemoveItemInventory.ToString(), item);

        }

    }

    private void UpdateItemBody(Message message)
    {
        Item items = new Item();
        int type = message.readByte();
        items._template._typeBody = (sbyte)type;
        int x = message.readShort();
        Debug.Log("mess66:" + x + "___" + type);
        if (x != -1)
        {

            items._itemId = x;//id
            items._quantity = message.readInt();//qualiti
            items._template._name = message.readUTF();//name
            items._template._description = message.readUTF();//des                        
            items._element = message.readByte(); //0 là không có hệ, 1 là Phong, 2 là hỏa, 3 là thủy              
            sbyte count1 = message.readSByte();//count
            items._itemOption = new ItemOption[count1];
            for (int j = 0; j < count1; j++)
            {
                ItemOption itemOption = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readSByte(), message.readSByte());
                items._itemOption[j] = itemOption;
            }
            items._template._level = message.readByte();//level \
        }



    }
    private void ItemTime(Message message)
    {
        try
        {
            short num32 = message.readShort();//id
            int num33 = message.readInt();//time          
            _gameEvent.Trigger<int, int>(ListEvent.SetItemTIme.ToString(), num32, num33);
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private void SellItem(Message message)
    {
        try
        {
            int itemSaleIndex = message.readShort();
            string itemSaleInfo = message.readUTF();
            UIConfirm uIConfirm = _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm);
            if (uIConfirm != null)
            {
                uIConfirm.SetConfirm(itemSaleInfo, TypeConfirm.SellItem, itemSaleIndex);
                uIConfirm.OpenMe();
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    private void BuyItem(Message message)
    {
        try
        {
            int itemSaleIndex = message.readShort();
            string itemSaleInfo = message.readUTF();
            UIConfirm uIConfirm = _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm);
            if (uIConfirm != null)
            {
                uIConfirm.SetConfirm(itemSaleInfo, TypeConfirm.BuyItem, itemSaleIndex);
                uIConfirm.OpenMe();
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    private void DeleteItemInventory(Message message)
    {
        try
        {
            int type2 = message.readSByte();
            int type1 = message.readSByte();
            int itemSaleIndex = message.readShort();           
            string itemSaleInfo = message.readUTF();
            UIConfirm uIConfirm = _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm);
            if (uIConfirm != null)
            {
                uIConfirm.SetConfirm(itemSaleInfo, TypeConfirm.DeleteItem, itemSaleIndex);
                uIConfirm.OpenMe();
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    private void OpenShop(Message message)//39
    {
        try
        {
            List<Shop> shops = new List<Shop>();
          
            int type = message.readByte();//type shop
            int cout39 = message.readByte();// số shop con
            Debug.Log("id" + cout39);
            Debug.Log("typeShop" + type);
            for (int i = 0; i < cout39; i++)
            {
                int x= message.readByte();
                string nameshop = message.readUTF();
                int countItemInShop = message.readByte();
                Debug.Log("nameShop" + nameshop);
                Debug.Log("countItemInShop" + countItemInShop);
                Shop shop = new Shop
                {
                    Type = type,
                    Name = nameshop,
                    Items = new List<Item>()
                };
                for (int j = 0; j < countItemInShop; j++)
                {
                    Item item = new Item();
                    item._itemId = message.readShort();//iditem
                    Debug.Log("id" + item._itemId);
                    item._template._type = message.readByte();//idtemplate
                    item._template._name = message.readUTF();//name
                    item._template._description = message.readUTF();//des                  
                    item._template._level = message.readByte();//level    byte
                    switch (type)
                    {
                        case 0:
                            item._buyYen = message.readInt();//yen             
                            //item._buyLuongKhoa = message.readInt();//Luongkhoa
                            item._buyLuong = message.readInt();//luong
                            break;
                        case 1:
                            item._idItemTrade = message.readInt();
                            item._nameItemTrade = message.readUTF();
                            item._quantityItemTrade = message.readInt();
                            break;
                    }

                    item._isMuaNhieu = message.readBool();//muanhieu
                    item._template._gender = message.readByte();
                    int countItemOp = message.readByte();//countitemop

                    item._itemOption = new ItemOption[countItemOp];
                    for (int k = 0; k < countItemOp; k++)
                    {//                                                                             
                        ItemOption option = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readByte(), message.readByte()/*, message.readByte()*/);
                        item._itemOption[k] = option;
                    }
                    shop.Items.Add(item);
                }
                shops.Add(shop);

            }
            if (GameController.HasInstance)
            {

                _gameEvent.Trigger(ListEvent.CreateShop.ToString(), shops,type);
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private void DeleteItem(Message message)
    {
        try
        {

            int index = message.readShort();//indexitem

        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private void OpenUIZone(Message message)
    {
        try
        {
            List<ZoneArea> zoneAreas = new List<ZoneArea>();
            int countZone = message.readSByte();//zonecount        
            for (int i = 0; i < countZone; i++)
            {
                ZoneArea area = new ZoneArea();
                area._numberCha = message.readSByte();//numCharZOne
                area._charmax = message.readSByte();//Charmax
                zoneAreas.Add(area);
            }
            if (GameController.HasInstance)
            {
                UIArea uIArea = _Uimanager.Get<UIArea>(WindowType.UI_Area);
                if (uIArea != null)
                {
                    uIArea.Set(zoneAreas);
                }
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }

    private async void ConfirmMenu(Message message)
    {
        try
        {
            short npcIDDialog = message.readShort();
            string mainDescription = message.readUTF();
            string[] subDialogOption = new string[message.readSByte()];
            Dictionary<int, string> keyValuePairs = new Dictionary<int, string>();
            for (int j = 0; j < subDialogOption.Length; j++)
            {
                subDialogOption[j] = message.readUTF();
                keyValuePairs.Add(j, subDialogOption[j]);
            }
            if (!GameController.HasInstance || !UIManager.HasInstance) return;
            var popUpDialogNPC = _Uimanager.Get<PopUpDialogNPC>(WindowType.UI_PopupNPC);

            if (popUpDialogNPC == null)
            {
                await UIDelaySystem.Delay(2, this);
                popUpDialogNPC = _Uimanager.Get<PopUpDialogNPC>(WindowType.UI_PopupNPC);
            }
            if (popUpDialogNPC != null)
            {
                popUpDialogNPC?.Set(keyValuePairs, npcIDDialog, _Uimanager.SplitByNewline(mainDescription));
                popUpDialogNPC?.OpenMe();
            }


        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    private void ShowInput(Message message)
    {
        try
        {
            string textTitle = message.readUTF();
            var textIpCount = message.readSByte();
            for (int i = 0; i < textIpCount; i++)
            {
                var ipPlaceHolder = message.readUTF();
                var contentType = message.readSByte();
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }
    }
    #region Chest
    private void OpenChest(Message message)
    {
        try
        {
            message.readByte();//boxLenght
            int countBox = message.readByte();//So itembox
            for (int i = 0; i < countBox; i++)
            {
                message.readShort();//idtem
                message.readByte();//indexUI  
                message.readShort();//quaility 
                message.readUTF();//name
                message.readUTF();//des
                int type52 = message.readSByte();//type              
                int countop52 = message.readSByte();//countop
                for (int ie = 0; ie < countop52; ie++)
                {
                    message.readShort();//idop
                    message.readUTF();//nameop
                    message.readShort();//paramop
                    message.readSByte();//colorOP
                }
                int level52 = message.readByte();//level
                if (type52 <= 10)
                {

                    int countlevel = message.readSByte();//count
                    for (int ia = 0; ia < countlevel; i++)
                    {
                        message.readUTF();//info
                    }

                }
            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion
    private void MainDie(Message message)
    {
        try
        {
            message.readSByte();
            message.readFloat();
            message.readFloat();
            message.readInt();
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #region TradeItem
    private void TradeItem(Message message)
    {
        try
        {
            int action = message.readSByte();
            Debug.Log("55:" + action);
            switch (action)
            {
                case 0:// loi moi
                    {
                        int charid = message.readInt();
                        UIConfirm uIConfirm = _Uimanager.Get<UIConfirm>(WindowType.UI_Confirm);
                        if (uIConfirm != null)
                        {
                            uIConfirm.SetConfirm3(charid);
                        }
                    }
                   
                    break;
                case 1:// hien UI giao dich 2 nguoi
                    {
                        int charid1 = message.readInt();
                        CharData chardata1 = GameData.Instance.FindPlayerInMap(charid1);
                        if (chardata1 != null)
                        {
                            _Uimanager.Get<UITradeIitem>(WindowType.UI_TradeItem).SetInfoOther(chardata1);
                        }
                    }
                   
                  
                    break;
                case 2://vatj pham ko giao dich
                    {
                        int type = message.readByte(); // 
                        int indexUI = message.readShort();// index ui
                        int quantity = message.readInt();// Quantity
                        Debug.Log("55:2:" + type+"___"+quantity);
                        if(type is 1)
                        {
                            _Uimanager.Get<UITradeIitem>(WindowType.UI_TradeItem).AddItemToTrade(indexUI, quantity);
                        }
                    }
                   
                    break;
                case 3://hien all vat pham
                    {
                        int gold= message.readInt();//gold
                        int count55 = message.readSByte();//so vat pham
                        List<Item> listtrade = new List<Item>();
                        for (int i = 0; i < count55; i++)
                        {
                            Item items = new Item();
                            items._itemId= message.readShort();//id
                            items._template._name= message.readUTF();//name
                            items._template._description= message.readUTF();//des
                            items._quantity= message.readInt();//quantity
                            int countop = message.readSByte();//countOP
                            items._itemOption = new ItemOption[countop];
                            for (int j = 0; j < countop; j++)
                            {
                                ItemOption itemOption = new ItemOption(message.readShort(), message.readUTF(), message.readShort(), message.readSByte(), message.readSByte());
                                items._itemOption[j] = itemOption;
                            }
                            listtrade.Add(items);

                        }
                        _Uimanager.Get<UITradeIitem>(WindowType.UI_TradeItem).ShowAllItemOther(listtrade, gold);
                        
                    }
                   
                    break;
                case 7:
                    if (_Uimanager.Get<UITradeIitem>(WindowType.UI_TradeItem).isOpen)
                    {
                        _Uimanager.Get<UITradeIitem>(WindowType.UI_TradeItem).CloseMe();
                    }
                    break;
                default:
                    break;


            }
        }
        catch (Exception ex) { MainLog.LogError($"Xuất Hiện lỗi {message.Command} ", ex.ToString(), ReadColor.Yellow); }

    }
    #endregion

}