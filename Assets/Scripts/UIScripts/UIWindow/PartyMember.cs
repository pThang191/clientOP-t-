using UnityEngine;

public class PartyMember
{
    public int _partyMemberId;
    public string _partyMemberName;
    public int _partyMemberGender;
    public int _partyMemberHair;
    public int _partyMemberLevel;
    public string _partyLeaderName;
    public byte _partyMemberNumber;
    public byte _partyMaxMember;
    public sbyte _partyMemberRole;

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
