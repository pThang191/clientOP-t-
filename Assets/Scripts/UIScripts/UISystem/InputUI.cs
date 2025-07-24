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

        public KeyCode keyDown = KeyCode.None;   
        public KeyCode keyHeld = KeyCode.None;   
        public KeyCode keyUp = KeyCode.None;     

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

           
            if (Input.GetKeyDown(KeyCode.X))
            {
                UIManager.Instance._UIPlayerHUD.OpenMenuOther(GameData.Instance._CharacterInMap[1]._playerId, GameData.Instance._CharacterInMap[1]);
            }
            keyDown = KeyCode.None;
            keyHeld = KeyCode.None;
            keyUp = KeyCode.None;

            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    keyDown = key;
                }

                if (Input.GetKey(key))
                {
                    keyHeld = key;
                }

                if (Input.GetKeyUp(key))
                {
                    keyUp = key;
                }
            }

        }
    }

}

