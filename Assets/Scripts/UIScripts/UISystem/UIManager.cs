using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UIScripts.Items;
using UIScripts.UIHUD;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.SystemUI
{
    public enum WindowTab
    {
        Inventory,
        InfoPlayer,
        Equipment,
        Skill,
        Potential,
        Mission,
        TailedBeast,
        Pet

    }
    public class UIManager : MonoBehaviour
    {
        #region Singleton

        [Title("Singleton")]
        [ShowInInspector, ReadOnly]
        public static UIManager Instance { get; private set; }

        [ShowInInspector, ReadOnly]
        public static bool HasInstance => Instance != null;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }
            RegisterAllWindows();
            IsOpenUI = false;
            isInitComplete = false;
        }

        #endregion

        #region Inspector Variables

        [TitleGroup("References")]
        [SerializeField, Required] private CanvasScaler _CanvasScaler;
        [SerializeField, Required] private RectTransform _SelectUI;
        [SerializeField, Required] public UIPlayerHUD _UIPlayerHUD;
        [SerializeField, Required] private CanvasGroup _CanvasGroupUIPlayerHUD;
        [SerializeField, Required] public UIInventory _UIInventory;
        [SerializeField, Required] private ItemSlot _pre;
        [SerializeField, Required] private ItemBase _item;
        [SerializeField, Required] public ItemSlot ItemSlottarget;

        [TitleGroup("Window Setup")]
        [InlineEditor]
        [SerializeField] private List<UIBase> _windowsList = new List<UIBase>();

        [TitleGroup("Runtime Window Dictionary")]
        [ShowInInspector, ReadOnly, DictionaryDrawerSettings(KeyLabel = "WindowType", ValueLabel = "Window")]
        private Dictionary<WindowType, UIBase> _windows = new Dictionary<WindowType, UIBase>();

        [ShowInInspector, ReadOnly, DictionaryDrawerSettings(KeyLabel = "WindowType", ValueLabel = "Window")]
        private Dictionary<WindowType, UIBase> _windowTab = new Dictionary<WindowType, UIBase>();

        [TitleGroup("Runtime State")]
        [ShowInInspector, ReadOnly] public UIBase _UiWindowCurrent;
        [ShowInInspector, ReadOnly] public UIBase _popUpCurrent;
        [ShowInInspector, ReadOnly] public bool IsOpenUI;
        public bool isInitComplete;

        #endregion

        private CultureInfo vi = new CultureInfo("vi-VN");
        public GameData gameData => GameData.Instance;
       
       
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                UIShowItem uIShowItem = Get<UIShowItem>(WindowType.UI_ShowItem);

                if (ItemSlottarget != null&& !uIShowItem.isOpen)
                {
                   // ItemSlottarget.SeletecMe();


                }

            }
        }
        // Trả về content inventory
        public GameObject GetInventory()
        {
            return _UIInventory._conten;
        }

        // Chuyển parent cho Inventory
        public void SettranformUIInventory(GameObject newo)
        {
            _UIInventory._ScolInventory.transform.SetParent(newo.transform, false);
        }
        #region Inventory UI Handling

        [Button("Return Inventory View (Dev)")]
        public void ReturnUiInventory()
        {
            _UIInventory._ScolInventory.transform.SetParent(_UIInventory._view.transform);
            _UIInventory._ScolInventory.transform.localScale = Vector3.one;
            _UIInventory._ScolInventory.SetActive(true);
            RectTransform rt = _UIInventory._ScolInventory.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
        }

        [Button("Rebuild Inventory (Dev)")]
        public void CreateItemInventory(GameObject _conten, List<ItemSlot> _itemSlotList)
        {
            if (gameData._DataMain._bagLenght != -1)
            {
                for (int i = 0; i < gameData._DataMain._bagLenght; i++)
                {
                    var newItem = Instantiate(_pre, _conten.transform);
                    newItem.gameObject.SetActive(true);
                    _itemSlotList.Add(newItem);
                }
                SetNavigation(_itemSlotList);
            }

            foreach (var bagItem in _itemSlotList)
            {
                var newItem = Instantiate(_item, bagItem.transform);
                newItem._rectTransform.localPosition = Vector3.zero;
                bagItem.ItemBase = newItem;
            }
        }
        public void CreateSlotList(GameObject _conten, List<ItemSlot> _itemSlotList)
        {
            if (gameData._DataMain._bagLenght != -1)
            {
                for (int i = _itemSlotList.Count; i < gameData._DataMain._bagLenght; i++)
                {
                    var newItem = Instantiate(_pre, _conten.transform);
                    newItem.gameObject.SetActive(true);
                    _itemSlotList.Add(newItem);
                    var newItem1 = Instantiate(_item, newItem.transform);
                    newItem1._rectTransform.localPosition = Vector3.zero;
                    newItem.ItemBase = newItem1;
                }
                SetNavigation(_itemSlotList);
            }
        }
        public void CreateItem(Item item,List<ItemSlot> _itemSlotList, List<ItemBase> items = null)
        {
            var newItem = Instantiate(_item,  _itemSlotList[item._indexUI].transform);
            newItem._rectTransform.localPosition = Vector3.zero;
            newItem.gameObject.SetActive(true);
            newItem._item = item;
            newItem.OnInit();
            items.Add(newItem);
            _itemSlotList[item._indexUI].Item = item;
            _itemSlotList[item._indexUI].ItemBase = newItem;
        }
       
        #endregion

        #region Currency Display Animation

        private void AnimateTextNumber(TextMeshProUGUI textComponent, long newValue, string text)
        {
            long currentValue = 0;
            string rawText = textComponent.text;
            Match match = Regex.Match(rawText, @"[\d,\.]+");
            if (match.Success)
            {
                long.TryParse(match.Value.Replace(",", "").Replace(".", ""), out currentValue);
            }

            DOTween.To(() => currentValue, x =>
            {
                textComponent.text = $"{text}: {x.ToString("N0", vi)}";
            }, newValue, 0.5f);
        }

        [Button("Update Currency (Dev)")]
        public void UpdateCurrency(TextMeshProUGUI _xu, TextMeshProUGUI _yen, TextMeshProUGUI _luong)
        {
            AnimateTextNumber(_xu, gameData._DataMain._luongKhoa, "Locked Berry");
            AnimateTextNumber(_yen, gameData._DataMain._yen, "Gold");
            AnimateTextNumber(_luong, gameData._DataMain._luong, "Berry");         
        }

        #endregion

        #region Show Item Detail

        public void ShowItem(Item item, ItemSlot itemSlot, Skill skill)
        {
            UIShowItem uIShowItem = Get<UIShowItem>(WindowType.UI_ShowItem);
            if (uIShowItem != null)
            {
                if (_UiWindowCurrent != null)
                {
                    _UiWindowCurrent.ShowInfoItem(null, item, skill, itemSlot);
                }
            }
        }

        #endregion

        #region Tab Switching Logic

        [Button("Switch Next Tab")]
        public void SwitchToNextTab()
        {
            if (_UiWindowCurrent == null) return;

            WindowType currentTab = _UiWindowCurrent.WindowType;
            var keys = _windowTab.Keys.ToList();
            int index = keys.IndexOf(currentTab);
            if (index == -1) return;

            int nextIndex = (index + 1) % keys.Count;
            WindowType nextTab = keys[nextIndex];
            _windowTab[currentTab].CloseMe();
            _windowTab[nextTab].OpenMe();
        }

        [Button("Switch Previous Tab")]
        public void SwitchToPreTab()
        {
            if (_UiWindowCurrent == null) return;

            WindowType currentTab = _UiWindowCurrent.WindowType;
            var keys = _windowTab.Keys.ToList();
            int index = keys.IndexOf(currentTab);
            if (index == -1) return;

            int nextIndex = (index == 0) ? keys.Count - 1 : index - 1;
            WindowType nextTab = keys[nextIndex];
            _windowTab[currentTab].CloseMe();
            _windowTab[nextTab].OpenMe();
        }

        #endregion

        #region Selection UI Indicator

        public void SelectUI(RectTransform rectTransform)
        {
            if (rectTransform != null)
            {
                _SelectUI.gameObject.SetActive(true);
                _SelectUI.transform.SetParent(rectTransform);
                _SelectUI.anchoredPosition = Vector3.zero;
                _SelectUI.localScale = Vector3.one;
                _SelectUI.sizeDelta = rectTransform.sizeDelta;
            }
            else
            {
                _SelectUI.gameObject.SetActive(false);
                _SelectUI.transform.SetParent(_UIInventory.transform);
                _SelectUI.anchoredPosition = Vector3.zero;
                _SelectUI.localScale = Vector3.one;
            }
        }

        #endregion

        #region Utility Helpers

        public List<string> SplitByNewline(string input)
        {
            return input.Split(new[] { '\n' }, StringSplitOptions.None).ToList();
        }

        public Vector2 GetResCanvaScale()
        {
            return _CanvasScaler.referenceResolution;
        }

        #endregion

        #region Navigation Setup

        public void SetNavigation(List<ItemSlot> itemSlots)
        {
            for (int k = 0; k < itemSlots.Count; k++)
            {
                var navigation = itemSlots[k].Button.navigation;
                navigation.mode = Navigation.Mode.Explicit;

                navigation.selectOnLeft = itemSlots[(k - 1 + itemSlots.Count) % itemSlots.Count].Button;
                navigation.selectOnRight = itemSlots[(k + 1) % itemSlots.Count].Button;

                int upIndex = k - 5;
                navigation.selectOnUp = upIndex >= 0 ? itemSlots[upIndex].Button : null;

                int downIndex = k + 5;
                navigation.selectOnDown = downIndex < itemSlots.Count ? itemSlots[downIndex].Button : null;

                itemSlots[k].Button.navigation = navigation;
            }
        }

        #endregion

        #region Window Registration

        private void RegisterAllWindows()
        {
            _windows.Clear();
            _windowTab.Clear();

            foreach (var window in _windowsList)
            {
                WindowType key = window.WindowType;
                if (!_windows.ContainsKey(key))
                {
                    _windows.Add(key, window);
                    window.Init();
                }

                if (Enum.TryParse<WindowTab>(key.ToString(), out var tab) && Enum.IsDefined(typeof(WindowTab), tab))
                {
                    _windowTab.Add(key, window);
                }
            }
        }

        #endregion


        #region Window Registration

        public void RegisterWindow(WindowType key, UIBase window)
        {
            if (!_windows.ContainsKey(key))
            {
                _windows.Add(key, window);
            }
        }

        public  T Get<T>(WindowType key) where T : UIBase
        {
            if (_windows.TryGetValue(key, out var win))
            {
                if (win is T typedWindow)
                {
                    return typedWindow;
                }
                else
                {
                    MainLog.LogError("[UIManager] Get Fail - Wrong type", $"{key} is not of type {typeof(T).Name}", ReadColor.Yellow);
                }
            }
          /*  else
            {
                LoadFrame(key);


                MainLog.LogError("[UIManager] Get Fail - Not found", $"{key}", ReadColor.Cyan);
            }*/
            return null;
        }
        private async void LoadFrame(WindowType key)
        {
            Debug.Log("Key:" + key);
            var sprite = await AddressablesManager.Instance.LoadAssetAsync<GameObject>($"{key}");
            if (sprite != null)
            {
                GameObject neo = Instantiate(sprite, transform);
                UIBase uIBase = neo.GetComponent<UIBase>();
                if (!_windows.ContainsKey(key))
                {
                    _windows.Add(key, uIBase);
                    uIBase.Init();
                    uIBase.OpenMe();
                }

                if (Enum.TryParse<WindowTab>(key.ToString(), out var tab) && Enum.IsDefined(typeof(WindowTab), tab))
                {
                    _windowTab.Add(key, uIBase);
                }
            }
        }
        #endregion

        #region Open Window

        [Button("Open Window")]
        public void Open(WindowType key)
        {
            if (_UiWindowCurrent != null && _UiWindowCurrent.WindowType == WindowType.UI_PlayerDie)
            {
                return;
            }

            _CanvasGroupUIPlayerHUD.alpha = 0;

            if (_windows.TryGetValue(key, out var win))
            {
                if (win.Key == UIKey.Window)
                {
                    _UiWindowCurrent?.Close();
                    _UiWindowCurrent = win;
                    win.Open();
                }
                else if (win.Key == UIKey.Popup)
                {
                    _popUpCurrent?.Close();
                    _popUpCurrent = win;
                    win.Open();
                }

                IsOpenUI = true;
            }
            else
            {
               
                MainLog.LogError("[UIManager] Open Fail - Not found", $"{key}", ReadColor.Cyan);
            }
        }

        [Button("Open Current Window")]
        public void OpenWindowCurrent()
        {
            if (_UiWindowCurrent == null) return;

            _UiWindowCurrent.Open();
            IsOpenUI = true;
        }

        #endregion

        #region Close Window

        [Button("Close Window")]
        public void Close(WindowType key)
        {
            if (_windows.TryGetValue(key, out var win))
            {
                if (win.Key == UIKey.Window)
                {
                    _UiWindowCurrent = null;
                    win.Close();
                }
                else if (win.Key == UIKey.Popup)
                {
                    _popUpCurrent = null;
                    win.Close();
                }
                if(_UiWindowCurrent == null && _popUpCurrent == null)
                {
                    IsOpenUI = false;
                }
               
            }
            else
            {
                MainLog.LogError("[UIManager] Close Fail - Not found", $"{key}", ReadColor.Cyan);
            }

            if (_UiWindowCurrent == null&& _popUpCurrent== null)
            {
                _CanvasGroupUIPlayerHUD.alpha = 1;
            }
        }

        #endregion

        #region Toggle Window

        public void Toggle(WindowType key)
        {
            if (_windows.TryGetValue(key, out var win))
            {
                _UiWindowCurrent?.Close();
                win.Open();
                _UiWindowCurrent = win;
            }
            else
            {
                MainLog.LogError("[UIManager] Toggle Fail - Not found", $"{key}", ReadColor.Cyan);
            }
        }

        #endregion

        #region Check IsOpen

        public bool IsOpen(WindowType key)
        {
            return _windows.ContainsKey(key)
                   && _windows[key].isOpen
                   && _UiWindowCurrent?.WindowType == key;
        }

        #endregion

        #region UI Selection Control

        public void SetSelectUICurrent(GameObject gameObject)
        {
            if (EventSystem.current != null && gameObject != null)
            {
                EventSystem.current.SetSelectedGameObject(gameObject);
            }
        }

        #endregion

        #region Close Groups

        [Button("Close All HUD")]
        public void CloseAllHUD()
        {
            foreach (var win in _windows.Values)
            {
                if (win.Key == UIKey.HUD && win.isOpen)
                    win.Close();
            }

            if (_UiWindowCurrent != null && _UiWindowCurrent.Key == UIKey.HUD)
            {
                _UiWindowCurrent = null;
                IsOpenUI = false;
            }
        }

        [Button("Close All Windows")]
        public void CloseAllWindow()
        {
            foreach (var win in _windows.Values)
            {
                if (win.Key == UIKey.Window && win.isOpen)
                    win.Close();
            }

            if (_UiWindowCurrent != null && _UiWindowCurrent.Key == UIKey.Window)
            {
                _UiWindowCurrent = null;
                IsOpenUI = false;
            }
        }

        [Button("Close All Overlays")]
        public void CloseAllOverlay()
        {
            foreach (var win in _windows.Values)
            {
                if (win.Key == UIKey.Popup && win.isOpen)
                    win.Close();
            }

            if (_UiWindowCurrent != null && _UiWindowCurrent.Key == UIKey.Popup)
            {
                _UiWindowCurrent = null;
                IsOpenUI = false;
            }
        }

        [Button("Close Everything")]
        public void CloseAll()
        {
            foreach (var win in _windows.Values)
                win.Close();

            _UiWindowCurrent = null;
            _popUpCurrent = null;
            IsOpenUI = false;
            _CanvasGroupUIPlayerHUD.alpha = 1;
        }

        #endregion


    }
}
