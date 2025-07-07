using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Potential : MonoBehaviour
{
    public TextMeshProUGUI _quantity;
    public Image _icon;
    public Button _button;
    private void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
    }
}
