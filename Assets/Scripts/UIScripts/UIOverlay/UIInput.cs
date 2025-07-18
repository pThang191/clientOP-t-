using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts
{
    public enum TypeInput
    {
        None,
        ChatZone,
        ChatWorld,
        ChatFriend,
        Plus,
        PlusSkill,
        TradeItem,
        Shop
    }
    public class UIInput : UIBase
    {
        public TypeInput typeInput;
        public TMP_InputField field;
        public TextMeshProUGUI textMeshProUGUI;
        public Button _Cancel;
        public Button _Ok;
        public int typePlus;
        public Item Item;
        public override void Init()
        {
            base.Init();
            typePlus = 0;
            _Ok.onClick.AddListener(Confirm); 
            _Cancel.onClick.AddListener(CloseMe);
            field.onEndEdit.AddListener(InputEnter);
            field.onValueChanged.AddListener(OnTextChanged);
            OnTextChanged(null);
        }
        private void OnTextChanged(string text)
        {
            _Ok.interactable = !string.IsNullOrWhiteSpace(text);
            Image image=_Ok.GetComponent<Image>();
            if (image != null)
            {
                Color c = image.color;
                c.a = _Ok.interactable ? 1f : 0.7f;
                image.color = c;
            }
        }

        public void InputEnter(string t)
        {          
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                Confirm();
                CloseMe();
            }
        }
        public void SetTypeInput(TypeInput typeInput,int typlus=0, string namewindowChat="Chat Khu Vực",Item item=null)
        {
            this.Item = item;
            this.typeInput = typeInput;
            this.typePlus = typlus;
            textMeshProUGUI.text = namewindowChat;
        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }
        public void Confirm()
        {
            switch (typeInput)
            {
                case TypeInput.ChatZone:
                    GameServer.gI().ChatZone(field.text);
                    break;
                case TypeInput.ChatWorld:
                    GameServer.gI().WorldChat(field.text);
                    break;
                case TypeInput.ChatFriend:
                    break;
                case TypeInput.Plus:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().SendUp(typePlus, value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                   
                    break;
                case TypeInput.PlusSkill:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().SendUpSkill((short)typePlus, (short)value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }                  
                    break;
                case TypeInput.TradeItem:
                    {
                        long value;
                        if (long.TryParse(field.text, out value))
                        {
                            UIManager.Instance.Get<UITradeIitem>(WindowType.UI_Upgrade).SetYenTrade(value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                    break;
                case TypeInput.Shop:
                    {
                        int value;
                        if (int.TryParse(field.text, out value))
                        {
                            GameServer.gI().BuyItem(0, (short)Item._itemId, value);
                        }
                        else
                        {
                            UIManager.Instance.Get<UINoti>(WindowType.UI_Noti)._listString.Add("Dữ liệu không hợp lệ");
                        }
                    }
                    break;
            }
            CloseMe();
        }
        public override void Open()
        {
            if (typeInput == TypeInput.None) { CloseMe(); return; }
           
            base.Open();
            UIManager.Instance.SetSelectUICurrent(null);
            field.Select();
            field.ActivateInputField();
        }
        public override void Close()
        {
            base.Close();
            typeInput = TypeInput.None;
            field.text = null;
            gameObject.SetActive(false);
            
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }
        protected override void OnDestroy()
        {
            base.OnDestroy();
            _Ok.onClick.RemoveListener(Confirm);
            _Cancel.onClick.RemoveListener(CloseMe);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }

       
    }
}

