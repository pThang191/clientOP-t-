using NUnit.Framework;
using UnityEngine;
using System;
using System.Collections.Generic;
public class PartyMember
{
    public int _partyMemberId=-1;
    public string _partyMemberName;
    public int _partyMemberGender;
    public int _partyMemberHair;
    public int _partyMemberFace;
    public int _partyMemberLevel;
    public string _partyLeaderName;
    public byte _partyMemberNumber;
    public byte _partyMaxMember;
    public sbyte _partyMemberRole;
    public List<int> _itemUse;
    public string GetRole()
    {
        switch (_partyMemberRole)
        {
            case 0:
                return "Đội Trưởng";
            case 1:
                return "Thành Viên";
        }
        return "";
    }
}
