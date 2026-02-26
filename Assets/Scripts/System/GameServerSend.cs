
using System;
using System.Collections.Generic;
using UnityEngine;
using UIScripts.SystemUI;

/// <summary>
/// GameServer handles all client-to-server message requests, encapsulating communication
/// through a unified interface. Each method constructs and sends a Message with a unique key
/// and required payload to request specific server-side functionality, such as logging in,
/// moving characters, using items, managing parties, chatting, trading, and more.
/// </summary>
public partial class GameServer
{
    /// <summary>
    /// Request đăng nhập 
    /// </summary>
    /// <param name="username">Tên đăng nhập</param>
    /// <param name="pass">Mật khẩu đăng nhập</param>
    public void Login(string username, string pass)
    {
        Message message = new Message((short)0);
        try
        {
            message.writeUTF(username);
            message.writeUTF(pass);
            session.SendMessage(message);
        }
        catch (Exception e)
        {
            MainLog.LogError("Lỗi gửi Key 0", e.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }

    }
    /// <summary>Yêu cầu tạo nhân vật mới</summary>
    /// <param name="name">Tên nhân vật</param>
    /// <param name="gender">Giới tính (0: Nam, 1: Nữ)</param>
    /// <param name="hair">Kiểu tóc</param>
    /// <param name="weapon">Vũ khí khởi đầu</param>
    public void CreateChar(string name, int gender, int hair, int weapon)
    {
        Message message = new Message((short)(1));
        try
        {
           
            message.writeShort(2);
            message.writeUTF(name);
            message.writeByte((byte)gender);
            message.writeByte((byte)hair);
            message.writeByte((byte)weapon);
            message.writeByte((byte)weapon);
            session.SendMessage(message);
        }
        catch (Exception e)
        {
            MainLog.LogError("Lỗi gửi Key 1", e.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }

    }
    /// <summary>Thông báo client đã sẵn sàng</summary>
    public void clientOk()
    {
        Message message = null;
        try
        {

            message = new Message((short)-28);
            message.writeShort(2);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key -28", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }

    }
    /// <summary>Dùng hiệu ứng lên chính bản thân</summary>
    /// <param name="idSkill">ID kỹ năng</param>
    public void SendEff(short idSkill, byte action=0)//dùng lên chính bản thân mình
    {
        Message message = null;
        try
        {
            message = new Message(57);
            message.writeShort(idSkill);
            message.writeByte(action);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 57", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }


    }
    /// <summary>Dùng hiệu ứng lên đối tượng khác</summary>
    /// <param name="idSkill">ID kỹ năng</param>
    /// <param name="type">Loại mục tiêu (0: Quái, 1: Người, 2: Boss)</param>
    /// <param name="id">ID đối tượng</param>
    public void SendEffOther(short idSkill, byte type, int id, byte action=0)
    {
        Message message = null;
        try
        {
            MainLog.LogError("", $"{idSkill}   {type}  {id}  {action}",ReadColor.Blue);
            message = new Message(78);
            message.writeShort(idSkill);
            message.writeByte(type);
            message.writeInt(id);          
            message.writeByte(action);          
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 78", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }


    }
   
   

    /// <summary>Mua vật phẩm từ shop</summary>
    /// <param name="buyType">Loại giao dịch</param>
    /// <param name="itemID">ID vật phẩm</param>
    /// <param name="quantity">Số lượng</param>
    public void BuyItem(int buyType, int itemID, int quantity)
    {
        Message message = null;
        try
        {

            message = new Message((short)(37));
            message.writeByte((byte)buyType);
            message.writeShort((short)(itemID));
            message.writeShort((short)quantity);
            MainLog.LogError($"Key 37: gửi Item ID:", itemID.ToString(), ReadColor.Coral);
            if (message != null)
            {
                session.SendMessage(message);
            }
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 37", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Bán vật phẩm trong hành trang</summary>
    /// <param name="saleAction">Hành động (0: hỏi, 1: đồng ý)</param>
    /// <param name="itemType">Loại vật phẩm</param>
    /// <param name="itemIndexUI">Vị trí UI</param>
    public void SellItem(sbyte saleAction, byte itemType, short itemIndexUI)//0 hoi co banko, 1 dong y ban
    {
        Message message = null;
        try
        {
            message = new Message((short)38);
            message.writeByte((byte)saleAction);
            message.writeByte(itemType);
            message.writeShort(itemIndexUI);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 38", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Chat riêng với người chơi khác</summary>
    /// <param name="idplayer">ID người nhận</param>
    /// <param name="text">Nội dung</param>
    public void ChatPrivate(int idplayer, string text)
    {
        Message message = new Message((short)(35));
        try
        {
            message.writeInt(idplayer);
            message.writeUTF(text);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 35", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Nhặt vật phẩm từ bản đồ</summary>
    /// <param name="itemMapId">ID vật phẩm trên bản đồ</param>
    public void PickItem(int itemMapId)
    {
        Message message = new Message((short)(41));
        try
        {
            message.writeShort((byte)itemMapId);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 41", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }

    }
    /// <summary>Vứt vật phẩm ra khỏi hành trang</summary>
    /// <param name="indexUI">Vị trí UI</param>
    /// <param name="type">Loại vật phẩm</param>
    public void ThrowItem(short indexUI, byte type)
    {
        Message message = null;
        try
        {
            message = new Message((short)40);
            message.writeByte(2);
            message.writeShort(indexUI);
            message.writeByte(type);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 40 type 2", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Sử dụng vật phẩm trong hành trang</summary>
    /// <param name="indexUI">Vị trí UI</param>
    public void UseItem(short indexUI)
    {
        Message message = null;
        try
        {
            message = new Message((short)40);
            message.writeByte(1);
            message.writeShort(indexUI);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 40 type 1", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi tọa độ và hướng di chuyển nhân vật</summary>
    /// <param name="key">Mã hành động</param>
    /// <param name="playerPosition">Tọa độ người chơi</param>
    /// <param name="dir">Hướng</param>
    public void OnSendCharMove(byte key, Vector2 playerPosition, short dir)
    {

        Message message = null;
        try
        {
            message = new Message((short)9);
            message.writeByte(key);
            message.WriteFloat(playerPosition.x);
            message.WriteFloat(playerPosition.y);
            message.writeShort(dir);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 9", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }

    /// <summary>
    /// Request server khi nhân vật chuyển map
    /// </summary>
    public void RequestChangeMap()
    {
        Message message = new Message((short)(43));
        try
        {
            session.SendMessage(message);
            message.cleanup();
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 43", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }


    }
    /// <summary>Gửi yêu cầu gọi lấy danh sách khu vực trong map</summary>
    public void CallZone()
    {
        Message message = new Message((short)(44));
        try
        {
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 44", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }

    }
    /// <summary>Yêu cầu chuyển khu vực</summary>
    /// <param name="zoneId">ID khu vực</param>
    public void RequestChangeZone(byte zoneId)
    {
        Message message = new Message((short)(45));
        try
        {
            message.writeByte(zoneId);
            session.SendMessage(message);
            message.cleanup();
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 45", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }


    }
    /// <summary>Mở giao diện menu của NPC</summary>
    /// <param name="npcId">ID NPC</param>
    public void OpenMenu(int npcId)
    {
        Message message = null;
        try
        {
            message = new Message((short)46);
            message.writeShort((byte)npcId);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 46", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Xác nhận tùy chọn trong menu NPC</summary>
    /// <param name="npcID">ID NPC</param>
    /// <param name="select">Lựa chọn</param>
    public void ConfirmMenu(short npcID, sbyte select)
    {
        Message message = null;
        try
        {
            message = new Message((short)51);
            message.writeShort(npcID);
            message.writeByte((byte)select);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 51", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Tấn công mục tiêu với kỹ năng cụ thể</summary>
    /// <param name="idskill">ID kỹ năng</param>
    /// <param name="index">lIst Index quái</param>
    public void AttackEnemy(short idskill, List<byte> index)
    {
        Message message = null;
        try
        {
            message = new Message((short)56);
            message.writeShort(idskill);
            message.writeByte((byte)index.Count);
            if (index.Count > 0)
            {
                for(int i = 0; i < index.Count; i++)
                {
                    message.writeByte((byte)index[i]);                   
                }              

            }
            session.SendMessage(message);
            MainLog.LogError($"danhquai:",index.Count.ToString() , ReadColor.Coral);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 51", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    public void AttackPlayer(short idskill, int index)
    {
        Message message = null;
        try
        {
            message = new Message((short)59);
            message.writeShort(idskill);
            message.writeInt(index);
            MainLog.LogError($"danhPlayer:", index.ToString(), ReadColor.Coral);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 59", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>ChangeTypePL</summary>
    public void ChangeTypePK(int type)
    {
        Debug.Log("PK:" + type);
        Message message = null;
        try
        {
            message = new Message((short)81);
            message.writeByte((byte)0);
            message.writeSByte((sbyte)type);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 81", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    
    /// <summary>Hồi sinh bằng ngọc</summary>
    public void LiveFromDead()//hoi sinh ngoc
    {
        Message message = null;
        try
        {
            message = new Message((short)11);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 11", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Trở về nhà</summary>
    public void BackHome()
    {
        Message message = null;
        try
        {
            message = new Message((short)50);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 50", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi tin nhắn trong khu vực</summary>
    /// <param name="text">Nội dung tin nhắn</param>
    public void ChatZone(string text)
    {
        Message message = null;
        try
        {
            message = new Message((short)28);
            message.writeUTF(text);
            session.SendMessage(message);

        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 28", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Nâng chỉ số tiềm năng</summary>
    /// <param name="typePotential">0: HP, 1: MP, 2: ATK, 3: Né, 4: Giáp, 5: Chính Xác, 6: tấn công lên quái </param>
    /// <param name="num">Số điểm cộng</param>
    public void SendUp(int typePotential, int num)//0 is hp, 1 is mp, 2 is atk, 3 is nhanh nhẹn
    {
        Message message = null;
        try
        {
            message = new Message((short)8);
            message.writeSByte(9);
            message.writeByte((byte)typePotential);
            message.writeShort((byte)num);
            session.SendMessage(message);

        }
        catch (Exception ex) { MainLog.LogError($"Lỗi gửi Key 8", ex.ToString(), ReadColor.Coral); }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Nâng cấp kỹ năng</summary>
    /// <param name="Skillid">ID kỹ năng</param>
    /// <param name="num">Số điểm cộng</param>
    public void SendUpSkill(short Skillid, short num)
    {
        Message message = null;
        try
        {
            message = new Message((short)8);
            message.writeByte(10);
            message.writeShort((short)Skillid);
            message.writeByte((byte)num);
            Debug.Log(num + "___" + Skillid);
            session.SendMessage(message);

        }
        catch (Exception ex) { MainLog.LogError($"Lỗi gửi Key 8", ex.ToString(), ReadColor.Coral); }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Reset điểm tiềm năng</summary>
    public void SendCleanPoint()
    {
        Message message = null;
        try
        {
            message = new Message((short)8);
            message.writeSByte(11);
            session.SendMessage(message);

        }
        catch (Exception ex) { MainLog.LogError($"Lỗi gửi Key 8", ex.ToString(), ReadColor.Coral); }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Reset điểm kỹ năng</summary>
    public void SendCleanPointSKill()
    {
        Message message = null;
        try
        {
            message = new Message((short)8);
            message.writeSByte(12);
            session.SendMessage(message);

        }
        catch (Exception ex) { MainLog.LogError($"Lỗi gửi Key 8", ex.ToString(), ReadColor.Coral); }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Lấy thông tin người chơi khác</summary>
    /// <param name="id">ID người chơi</param>
    public void GetInfoPlayerOther(int id)
    {
        Message message = null;
        try
        {
            message = new Message((short)72);
            message.writeInt(id);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 72", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi yêu cầu liên quan đến bạn bè</summary>
    /// <param name="action">0: Gửi lời mời, 1: Đồng ý, 2: Từ chối</param>
    /// <param name="idplayer">ID người chơi (nếu có)</param>
    public void SendFriend(byte action, int idplayer = 0)
    {
        Message message = null;
        try
        {
            Debug.Log("75" + action);
            message = new Message((short)74);
            message.writeSByte((sbyte)action);
            switch (action)
            {
                case 1 or 2:
                    message.writeInt(idplayer);
                    break;
            }
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 74", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    //party
    /// <summary>Thao tác liên quan đến party</summary>
    /// <param name="type">Loại thao tác</param>
    /// <param name="text">Nội dung đi kèm (nếu có)</param>
    public void SendParty(byte type, string text = null)
    {
        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)type);
            if (type == 7)
            {
                message.writeUTF(text);
            }
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    // <summary>Yêu cầu tham gia party</summary>
    /// <param name="idparty">ID party</param>
    public void JoinParty(int idparty)
    {
        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)2);
            message.writeInt(idparty);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Xác nhận yêu cầu party</summary>
    /// <param name="idplayer">ID người gửi</param>
    /// <param name="action">Hành động xác nhận</param>
    public void ConfirmParty(int idplayer, sbyte action)
    {
        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)3);
            message.writeInt(idplayer);
            message.writeSByte(action);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Mời người chơi khác vào party</summary>
    /// <param name="idplayer">ID người chơi</param>
    public void InviteToParty(int idplayer)
    {
        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)8);
            message.writeInt(idplayer);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Xác nhận lời mời party</summary>
    /// <param name="idparty">ID party</param>
    /// <param name="code">Mã xác nhận</param>
    public void ConfirmInviteParrty(int idparty, int code)
    {

        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)9);
            message.writeInt(idparty);
            message.writeInt(code);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Loại thành viên ra khỏi party</summary>
    /// <param name="idplayer">ID thành viên</param>
    /// <param name="action">Loại hành động</param>
    public void RemoveMemberParty(int idplayer, sbyte action)
    {
        Message message = null;
        try
        {
            message = new Message((short)61);
            message.writeSByte((sbyte)6);
            message.writeInt(idplayer);
            message.writeSByte(action);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Lấy thông tin party của bản thân</summary>
    public void GetInfoPartyMe()
    {
        Message message = null;
        try
        {
            message = new Message((short)73);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 61", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }

    //worldChat
    /// <summary>Gửi tin nhắn kênh thế giới</summary>
    /// <param name="text">Nội dung tin nhắn</param>
    public void WorldChat(string text)
    {
        Message message = null;
        try
        {
            message = new Message((short)34);
            message.writeUTF(text);
            session.SendMessage(message);

        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 34", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Yêu cầu trang bị vật phẩm</summary>
    /// <param name="type">Loại trang bị</param>
    /// <param name="indexUI">Vị trí UI</param>
    public void RequestEquipItem(int type, int indexUI)
    {
        Message message = null;
        try
        {
            message = new Message(51);
            message.writeByte((byte)type);
            message.writeShort((byte)indexUI);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 51", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Di chuyển vật phẩm giữa các kho</summary>
    /// <param name="type">Loại thao tác</param>
    /// <param name="indexUI">Vị trí UI vật phẩm</param>
    public void GetItem(byte type, short indexUI)//0 from chest to bag,1 from bag to chest/ 3 from body to bag/
    {
        Message message = null;
        try
        {
            message = new Message(53);
            message.writeByte(type);
            message.writeShort(indexUI);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 53", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi vật phẩm đến nơi khác</summary>
    /// <param name="type">Loại</param>
    /// <param name="indexUI">Vị trí UI</param>
    public void SendItemTo(byte type, short indexUI)
    {
        Message message = null;
        try
        {
            message = new Message(70);
            message.writeByte(type);
            message.writeShort(indexUI);
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 53", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi yêu cầu giao dịch với người chơi khác</summary>
    /// <param name="action">Loại hành động: 0 - gửi lời mời, 1 - đồng ý, 2 - thêm item, 3 - hủy, 4 - hủy item, 5 - khóa, 6 - hoàn tất</param>
    /// <param name="playerID">ID người chơi liên quan (nếu cần)</param>
    /// <param name="index">Index vật phẩm (nếu cần)</param>
    /// <param name="num">Số lượng vật phẩm (nếu cần)</param>
    public void TradeItem(sbyte action, int playerID, short index=-1, int num=-1)
    {
        Message message = null;
        try
        {
            message = new Message((short)(55));
            message.writeByte((byte)action);
            switch (action)
            {
                case 0 or 1://o gui loi moi, 1 dong y
                    message.writeInt(playerID);
                    break;
                case 2:// them item vao giao dich
                    message.writeShort(index);//indexUI
                    message.writeInt(num);//quality
                    break;
                case 3://huy
                    break;
                case 4:// huy item luc giao dixh
                    message.writeShort(index);//indexui
                    break;
                case 5://khoa giao dich
                    break;
                case 6://hoan thanh giao dich
                    break;
            }

            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 55", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi danh sách kỹ năng đang kích hoạt theo dạng stack</summary>
    /// <param name="data">Danh sách ID kỹ năng (sbyte)</param>
    public void SendSkillStack(List<sbyte> data)
    {
        Message message = null;
        try
        {
            message = new Message(67);
            message.writeInt(data.Count);
            Debug.Log("Skillbaccc:" + data.Count);
            for (int i = 0; i < data.Count; i++)
            {
                message.writeSByte(data[i]);
              
            }
            session.SendMessage(message);

        }
        catch (Exception)
        {

        }
        finally
        {
            message.cleanup();
        }

    }
    public void UpdateBag()
    {
        Message message = null;

        try
        {
            message = new Message(82);           
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 82", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }
    /// <summary>Gửi yêu cầu nâng cấp vật phẩm</summary>
    /// <param name="action">0 - nâng cấp, 1 - chuyển hóa</param>
    /// <param name="items">Danh sách vật phẩm sử dụng</param>
    public void UpGradeItem(byte action, List<Item> items)
    {
        Message message = null;

        try
        {
            message = new Message(62);
            message.writeSByte((sbyte)action);
            switch (action)
            {
                case 0 or 1:
                    message.writeSByte((sbyte)items.Count);
                    foreach (var item in items)
                    {
                        Debug.Log(item._indexUI);
                        message.writeShort((short)item._indexUI);
                    }
                    break;

            }
            session.SendMessage(message);
        }
        catch (Exception ex)
        {
            MainLog.LogError($"Lỗi gửi Key 53", ex.ToString(), ReadColor.Coral);
        }
        finally
        {
            message.cleanup();
        }
    }




}
