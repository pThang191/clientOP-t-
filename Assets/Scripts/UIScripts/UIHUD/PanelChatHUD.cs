using System.Text;
using TMPro;
using UIScripts.SystemUI;
using UnityEngine;

public class PanelChatHUD : MonoBehaviour
{
    public MessageChat _m;
    public int _id;
    public TextMeshProUGUI _text;
    public void OnSet()
    {
        StringBuilder sb = new StringBuilder();
        _id = _m.id;
        if (!_m.IsInviteParty)
        {
          

            if (_m.role != -1)
            {
                sb.AppendLine($"{_m.name}  {(_m.level > 0 ? $"({_m.level})" : "")}{GetRole(_m.role)} ");

            }
            else
            {
                sb.AppendLine($"{_m.name}({_m.level})");

            }
        }
        else
        {
            
        }
        sb.AppendLine(_m.text);
        _text.text = sb.ToString();
    }
    public string GetRole(int x)
    {
        switch (x)
        {
            case 0:
                return $"<color={ReadColor.Gold}>(Đội Trưởng)</color>";
            case 1:
                return "(Thành Viên)";
        }
        return "";
    }
}
