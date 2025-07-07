using System;
using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIWindow;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class PanelChat : MonoBehaviour
{
    public Image _icon;
    public TextMeshProUGUI _Name;
    public TextMeshProUGUI _Description;
    public GameObject iconPanel;
    public GameObject _desPanel;
    public GameObject _ConfirmPanel;
    public Button _confirm;
    public Button _Close;
    public int _id;
    public MessageChat _m=new MessageChat();

    public void OnSet()
    {
        _id= _m.id;
        if (!_m.IsInviteParty)
        {
            iconPanel.SetActive(true);
            if (_ConfirmPanel != null) { _ConfirmPanel.SetActive(false); }
          
            if (_m.role != -1)
            {
                _Name.text = $"{_m.name}  {(_m.level > 0 ? $"({_m.level})" : "")}{GetRole(_m.role)}  {DateTime.UtcNow.AddHours(7):HH:mm dd/MM/yyyy}";

            }
            else
            {
                _Name.text = $"{_m.name}({_m.level})";

            }
        }
        else
        {
            iconPanel.SetActive(false);
            _ConfirmPanel.SetActive(true);
            _confirm.onClick.AddListener(() =>
            {
                GameServer.gI().ConfirmParty(_id, 0);
                _confirm.gameObject.SetActive(false);
                UIManager.Instance.Get<UIMessage>(WindowType.UI_Message)._ListMessPartyChat.Remove(_m);
            });
            _Close.onClick.AddListener(() =>
            {
                GameServer.gI().ConfirmParty(_id, 1);
               _Close.gameObject.SetActive(false);
                UIManager.Instance.Get<UIMessage>(WindowType.UI_Message)._ListMessPartyChat.Remove(_m);
            });
        }
      
        _Description.text = _m.text;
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
