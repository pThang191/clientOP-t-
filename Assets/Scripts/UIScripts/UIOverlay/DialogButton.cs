
using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.UI;

public class DialogButton : MonoBehaviour
{
    public Button button;
    public TextMeshProUGUI textbutton;  
    public int idselect;
    public RectTransform _RectTransform;
    public void Onset(string text, int id, int ids)
    {
        textbutton.text = text;       
        idselect = ids;
        button.onClick.AddListener(Oncomplete);
    }
    public void Oncomplete()
    {
        PopUpDialogNPC popUpDialogNPC = UIManager.Instance.Get<PopUpDialogNPC>(WindowType.UI_PopupNPC);
        if (popUpDialogNPC != null)
        {     
            popUpDialogNPC._idSelect = idselect;
            popUpDialogNPC.Close();            
        }
        //thêm hàm gửi
    }
    private void OnDestroy()
    {
        button.onClick.RemoveListener(Oncomplete);
    }
}
