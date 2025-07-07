using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace UIScripts.UIOverlay
{
    public class ButtonConfirm : MonoBehaviour
    {
        public Button button;
        public RectTransform rectTransform;
        public TextMeshProUGUI _des;
        private void OnDestroy()
        {
            button.onClick.RemoveAllListeners();
        }
    }
}

