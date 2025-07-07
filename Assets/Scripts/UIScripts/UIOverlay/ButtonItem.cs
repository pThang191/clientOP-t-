using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonItem : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Button button;
    private void OnDestroy()
    {
        button.onClick.RemoveAllListeners();
    }
}
