using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UIScripts.SystemUI;
using DG.Tweening;
using System.Drawing;
using Sirenix.OdinInspector;
using TMPro;
using Cysharp.Threading.Tasks;
namespace UIScripts.UIOverlay
{
    public class PopUpDialogNPC : UIBase
    {
        [ShowInInspector]
        public Dictionary<int, string> _popupSelect = new Dictionary<int, string>();
        public int _idNpcPop;
        public int _idSelect;
        public List<string> _DesNpC = new List<string>();
        public List<DialogButton> buttons = new List<DialogButton>();
        public DialogButton _pre;
        public Vector2 size;
        private readonly float delayBetween = 0.05f;
        private readonly float moveDuration = 0.1f;
        public Ease easeType;
        public GameObject _mainbutton;
        public RectTransform _mainPanel;
        public RectTransform _content;
        public Image _image;
        public TextMeshProUGUI _TextDes;
        public Button _confirmPanel;
        public bool _isShowAll;
        private Vector2 _position= new Vector2(0,-207);
        private Vector2 _Scale= new Vector2(900,300);
        public RectTransform _endpos;
        public RectTransform _endpos1;
        public override void Init()
        {
            base.Init();
            _idNpcPop = -1;
            _idSelect = -1;
            /* Vector2 screenSize = new Vector2(Screen.width, Screen.height);          
             float uniformRatio = Mathf.Min(screenSize.x / 1920f, screenSize.y / 1080f);          
             _Scale = new Vector2(_Scale.x * uniformRatio, _Scale.y * uniformRatio);
             _position = new Vector2(_position.x * uniformRatio, _position.y * uniformRatio);        
             size = new Vector2(150 * uniformRatio, 150 * uniformRatio);          
             _mainPanel.localPosition = _position;
             _mainPanel.sizeDelta = _Scale;*/
          
            size = new Vector2(150f, 150f);
        }
        public override void Open()
        {
            if (isOpen) return;
            _idSelect = -1;
            gameObject.SetActive(true);
            /* GameController.Instance.LoadGameObject<Sprite>("Assets/Address/IconNpc/"+_idNpcPop).ContinueWith(sprite => {
                 _image.sprite = sprite;
                 if (_image.sprite != null)
                 {
                     foreach (var data in _popupSelect)
                     {
                         var button = Instantiate(_pre, _mainbutton.transform);
                         buttons.Add(button);
                         button.gameObject.SetActive(true);
                     }
                     OnShowButton(buttons);
                     OnshowPanel();
                 }

             }).Forget();*/
            foreach (var data in _popupSelect)
            {
                var button = Instantiate(_pre, _mainbutton.transform);
                buttons.Add(button);
                button.gameObject.SetActive(true);
            }
            OnShowButton(buttons);
            OnshowPanel();
        }
        public override void Close()
        {
            _popupSelect.Clear();
            _DesNpC.Clear();
            _confirmPanel.gameObject.SetActive(false);
            _image.gameObject.SetActive(false);
            if (buttons.Count == 0) { gameObject.SetActive(false); }
            OnHide();

        }
        public override void CloseMe()
        {
            base.CloseMe();
        }
        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
        }
        public void DeleteButton()
        {
            foreach (DialogButton button in buttons)
            {
                Destroy(button.gameObject);
            }
            buttons.Clear();
        }
        public void Set(Dictionary<int, string> pairs, int idnpc, List<string> des,bool isShowAll=false)
        {
            if(isOpen)return;
            DeleteButton();
            _DesNpC.Clear();
            _idNpcPop = -1;
            _popupSelect.Clear();
            _popupSelect = pairs;
            _idNpcPop = idnpc;
            _DesNpC = des;
            _isShowAll=isShowAll;
        }
        public void OnshowPanel()
        {
            if (_DesNpC.Count > 0)
            {
                _image.gameObject.SetActive(true);
                if (_isShowAll)
                {
                    
                    _TextDes.text = _DesNpC[0];
                    _DesNpC.RemoveAt(0);
                }
                else
                {
                    _TextDes.text = string.Join("\n", _DesNpC);
                    _DesNpC.Clear();
                }
              
            }
            else
            {
                if (buttons.Count == 0)
                    CloseMe();
            }

        }
        public void OnShowButton(List<DialogButton> buttons)
        {
            if (buttons == null||isOpen==true) return;
            isOpen = true;
            UIManager.Instance.SetSelectUICurrent(null);
            if (buttons.Count == 0)
            {
                _confirmPanel.gameObject.SetActive(true);
                _confirmPanel.onClick.AddListener(OnshowPanel);
                UIManager.Instance.SetSelectUICurrent(_confirmPanel.gameObject);
                return;
            }
            else
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    buttons[i]._RectTransform.sizeDelta = size;
                    string tc = _popupSelect[i];
                    buttons[i].Onset(_popupSelect[i], _idNpcPop, i);
                    var navigation = buttons[i].button.navigation;
                    navigation.mode = Navigation.Mode.Explicit;
                    navigation.selectOnLeft = buttons[(i - 1 + buttons.Count) % buttons.Count].button;
                    navigation.selectOnRight = buttons[(i + 1) % buttons.Count].button;
                    buttons[i].button.navigation = navigation;
                }
                int count = buttons.Count;
                float totalWidth = count * size.x + (count - 1) * 10;
                float startX = -totalWidth / 2 + size.x / 2;
                for (int i = 0; i < count; i++)
                {
                    float xPos = startX + i * (size.x + 10);
                    buttons[i]._RectTransform.anchoredPosition = new Vector2(xPos, /*-Screen.height / 2 - (size.y / 2)*/_endpos1.localPosition.y);
                }
                for (int i = 0; i < buttons.Count; i++)
                {
                    var btn = buttons[i];
                    Vector2 originalPos = btn._RectTransform.anchoredPosition;
                    Vector2 end = new Vector2(originalPos.x, _endpos.localPosition.y);
                    //Vector2 end = new Vector2(originalPos.x, -420);
                    Tween tween = btn._RectTransform.DOAnchorPos(end, moveDuration)
                        .SetEase(easeType)
                        .SetDelay(i * delayBetween);
                    if (i == buttons.Count - 1)
                    {
                        tween.OnComplete(() =>
                        {

                            UIManager.Instance.SetSelectUICurrent(buttons[0].gameObject);

                        });
                    }
                }
            }



        }


        public void OnHide()
        {
            if (buttons == null || buttons.Count == 0) return;
            for (int i = 0; i < buttons.Count; i++)
            {
                var btn = buttons[i];
                Vector2 originalPos = btn._RectTransform.anchoredPosition;
                Vector2 end = new Vector2(originalPos.x, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y));
                Tween tween = btn._RectTransform.DOAnchorPos(end, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);
                if (i == buttons.Count - 1)
                {
                    tween.OnComplete(() =>
                    {
                        UIManager.Instance.SetSelectUICurrent(null);
                        DeleteButton();
                        if (_idSelect != -1)
                        {
                            GameServer.gI().ConfirmMenu((short)_idNpcPop, (sbyte)_idSelect);
                        }
                        isOpen = false;                     
                        _idNpcPop = -1;
                       CloseMe();
                    });
                }
            }

        }

        public override void OpenMe()
        {
            base.OpenMe();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }
    }
}

