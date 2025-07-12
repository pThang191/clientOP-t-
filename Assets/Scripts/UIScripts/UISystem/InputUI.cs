using System.Collections.Generic;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;

using UnityEngine;
namespace UIScripts.SystemUI
{
    public class InputUI : MonoBehaviour
    {
        public static InputUI Instance { get; private set; }
        public Canvas Canvas;
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        public static bool HasInstance => Instance != null;
        public Vector2 GetMouseCanvasPosition(Canvas canvas)
        {
            Vector2 localPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                Input.mousePosition,
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                out localPos
            );
            return localPos;
        }
        private void Update()
        {
            if (UIManager.Instance._popUpCurrent == null && UIManager.Instance._UiWindowCurrent == null)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    UIInput uIInput = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                    if (uIInput != null)
                    {
                        uIInput.SetTypeInput(TypeInput.ChatZone);
                        uIInput.OpenMe();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.T) )
            {
                var gh = UIManager.Instance.Get<UIUpgarde>(WindowType.UI_Upgrade);
                gh.Set(TypeUpgarade.FramePunchingEquipment, "Đục Lỗ");
                gh.OpenMe();

            }
            if (Input.GetKeyDown(KeyCode.X))
            {
                UIManager.Instance._UIPlayerHUD.OpenMenuOther(GameData.Instance._CharacterInMap[1]._playerId, GameData.Instance._CharacterInMap[1]);
            }
           

        }
    }

}

