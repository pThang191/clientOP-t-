using DG.Tweening;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIOverlay
{
    public class UIShowItem : UIBase
    {
        #region UI References

        public Item _item;
        public ItemBase _itemBase;

        [Header("info")]
        public Image _eff;
        public Image _ImageItem;
        public TextMeshProUGUI _nameItem;
        public TextMeshProUGUI _descriptionItem;
        public ButtonConfirm _confirmItem;
        public List<ButtonConfirm> _select;
        public GameObject listButton;

        [Header("ShowItem")]
        public RectTransform _panelShow;
        public Canvas _canvas;

        [Header("ButtonItem")]
        public GameObject _parent;
        public List<ButtonItem> buttonItems;
        public ButtonItem _buttonItemPre;
        public Image _icon;
        [Header("Puching")]
        public GameObject puchingEff;
        public List<Image> puchingImage;
        #endregion

        #region Settings

        private Vector2 size;
        private readonly float delayBetween = 0.05f;
        private readonly float moveDuration = 0.1f;
        public Ease easeType;
        public static StringBuilder _sb = new StringBuilder();

        #endregion

        #region Init / Unity Lifecycle

        public override void Init()
        {
            base.Init();
            size = new Vector2(150, 150);
        }

        protected override void OnEnable() => base.OnEnable();
        protected override void OnDisable() => base.OnDisable();
        protected override void OnDestroy() => base.OnDestroy();

        #endregion

        #region UIBase Overrides

        public override void Open()
        {
            base.Open();
            ShowList();
        }

        public override void Close()
        {
            foreach (var data in buttonItems)
                Destroy(data.gameObject);

            buttonItems.Clear();
            HideItem();
            HideList();
            gameObject.SetActive(false);
            base.Close();
        }

        public override void OpenMe() => base.OpenMe();
        public override void CloseMe() => base.CloseMe();
        public override void OnPointerClick(PointerEventData eventData) => base.OnPointerClick(eventData);

        #endregion

        #region UI Logic

        public ButtonItem CreateButtonItem()
        {
            var btn = Instantiate(_buttonItemPre, _parent.transform);
            buttonItems.Add(btn);
            btn.gameObject.SetActive(true);
            return btn;
        }

        public ButtonConfirm CreateButtonconfirm()
        {
            var btn = Instantiate(_confirmItem, listButton.transform);
            _select.Add(btn);
            btn.transform.SetParent(listButton.transform, false);
            btn.gameObject.SetActive(true);
            return btn;
        }

        public static string ColorWrap(string text, string colorHex) => $"<color={colorHex}>{text}</color>";

        public void SetDataItem(Item item, ItemBase itemBase)
        {
            _item = item;
            _itemBase = itemBase;
            OpenMe();
        }

        public void LoadItem(Item item)
        {
            _icon.sprite = Resources.Load<Sprite>($"Item/{item._itemId}") ?? Resources.Load<Sprite>("Item/7");
        }

        #endregion

        #region Show / Hide List & Tooltip

        public void ShowList()
        {
            UIManager.Instance.SetSelectUICurrent(null);
            int count = _select.Count;
            float totalWidth = count * size.x + (count - 1) * 10;
            float startX = -totalWidth / 2 + size.x / 2;

            for (int i = 0; i < count; i++)
            {
                var nav = _select[i].button.navigation;
                nav.mode = Navigation.Mode.Explicit;
                nav.selectOnLeft = _select[(i - 1 + count) % count].button;
                nav.selectOnRight = _select[(i + 1) % count].button;
                _select[i].button.navigation = nav;

                _select[i].rectTransform.sizeDelta = size;
                float xPos = startX + i * (size.x + 10);
                Vector2 startPos = new Vector2(xPos, -UIManager.Instance.GetResCanvaScale().y / 2 - (size.y / 2));
                _select[i].rectTransform.anchoredPosition = startPos;

                Vector2 endPos = new Vector2(startPos.x, -420);
                Tween tween = _select[i].rectTransform.DOAnchorPos(endPos, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);

                if (i == count - 1)
                    tween.OnComplete(() => UIManager.Instance.SetSelectUICurrent(_select[0].gameObject));
            }
        }

        public void HideList()
        {
            for (int i = 0; i < _select.Count; i++)
            {
                var btn = _select[i];
                btn.rectTransform.sizeDelta = size;
                Vector2 startPos = btn.rectTransform.anchoredPosition;
                Vector2 endPos = new Vector2(startPos.x, -UIManager.Instance.GetResCanvaScale().y / 2 - size.y);

                Tween tween = btn.rectTransform.DOAnchorPos(endPos, moveDuration)
                    .SetEase(easeType)
                    .SetDelay(i * delayBetween);

                if (i == _select.Count - 1)
                    tween.OnComplete(() =>
                    {
                        _select.Clear();
                        foreach (Transform item in listButton.transform)
                            Destroy(item.gameObject);
                        gameObject.SetActive(false);
                        UIManager.Instance._UiWindowCurrent?.SetUITarget();
                    });
            }
        }

        public void ShowItem(StringBuilder sb)
        {
            if (sb == null) return;

            string fullText = sb.ToString();
            int index = fullText.IndexOf('\n');

            _nameItem.text = index >= 0 ? fullText[..index] : fullText;
            _descriptionItem.text = index >= 0 ? fullText[(index + 1)..] : "";

            LayoutRebuilder.ForceRebuildLayoutImmediate(_panelShow);
            float w = _panelShow.rect.width;
            float h = _panelShow.rect.height;
            float sw = Screen.width;
            float sh = Screen.height;

            //Vector2 pos = Input.mousePosition + new Vector3(10, -10);
            Vector2 pos = UIManager.Instance.ItemSlottarget.rectTransform.position + new Vector3(10, -10);
            pos.x = Mathf.Clamp(pos.x, 10, sw - w - 10);
            pos.y = Mathf.Clamp(pos.y, h + 10, sh - 10);

            
          
            if (buttonItems.Count > 0)
            {
                UIManager.Instance.SetSelectUICurrent(buttonItems[0].gameObject);
                SetNavigation(buttonItems);
            }           
            OpenMe();
            _panelShow.transform.position = pos;
            _panelShow.gameObject.SetActive(true);
        }
        public void SetNavigation(List<ButtonItem> itemSlots)
        {
            for (int k = 0; k < itemSlots.Count; k++)
            {
                var navigation = itemSlots[k].button.navigation;
                navigation.mode = Navigation.Mode.Explicit;

                navigation.selectOnLeft = itemSlots[(k - 1 + itemSlots.Count) % itemSlots.Count].button;
                navigation.selectOnRight = itemSlots[(k + 1) % itemSlots.Count].button;

                int upIndex = k - 5;
                navigation.selectOnUp = upIndex >= 0 ? itemSlots[upIndex].button : null;

                int downIndex = k + 5;
                navigation.selectOnDown = downIndex < itemSlots.Count ? itemSlots[downIndex].button : null;

                itemSlots[k].button.navigation = navigation;
            }
        }

        public void HideItem()
        {
            _panelShow.gameObject.SetActive(false);
            puchingEff.SetActive(false);
            foreach(var data in puchingImage)
            {
                data.gameObject.SetActive(false);
            }
        }

        #endregion

        #region Helpers & Info Formatting

        string GetElementNameColored(int element) => element switch
        {
            1 => "<color=#FF5500>Hỏa</color>",
            2 => "<color=#3399FF>Thủy</color>",
            3 => "<color=#00FFCC>Phong</color>",
            _ => "Không có hệ"
        };

        public int FindLevelItem(Item item)
        {
            if (item._itemOption == null) return 0;
            foreach (var op in item._itemOption)
            {
                if (op._optionTemplate.id == 81)
                    return op._param;
            }
            return 0;
        }

        public StringBuilder GetPlayerInfoStringBuilder(Item item)
        {
            _sb.Clear();
            if (item == null || item._itemId < 0) return null;

            var sb = _sb;
            int level = item.FindLevelItem();
            sb.AppendLine(ColorWrap(item._template._name + (level > 0 ? $" +{level}" : ""), ReadColor.BrownDark));
            sb.AppendLine($"Mô Tả: {ColorWrap(item._template._description, ReadColor.Blue)}");
            sb.AppendLine(item._isLock ? ColorWrap("Đã Khóa", ReadColor.Red) : ColorWrap("Không Khóa", ReadColor.Green));

            string levelColor = GameData.Instance._DataMain._level < item._template._level ? ReadColor.Red : ReadColor.Green;
            sb.AppendLine(ColorWrap($"Yêu Cầu Trình Độ Cấp: {item._template._level}", levelColor));

           /* if (item._buyYen > 0)
                sb.AppendLine(ColorWrap($"Giá: {item._buyYen:N0} Vàng", GameData.Instance._DataMain._yen >= item._buyYen ? ReadColor.Green : ReadColor.Red));
            if (item._buyLuongKhoa > 0)
                sb.AppendLine(ColorWrap($"Giá: {item._buyLuongKhoa:N0} Bery Khóa ", GameData.Instance._DataMain._luongKhoa >= item._buyLuongKhoa ? ReadColor.Green : ReadColor.Red));
            if (item._buyLuong > 0)
                sb.AppendLine(ColorWrap($"Giá: {item._buyLuong:N0} Bery", GameData.Instance._DataMain._luong >= item._buyLuong ? ReadColor.Green : ReadColor.Red));
*/
           /* if (item._element != 0)
                sb.AppendLine($"Hệ: {GetElementNameColored(item._element)}");*/

            if (item._itemOption != null && item._itemOption.Length > 0)
            {
                sb.AppendLine("Thuộc Tính:");
                foreach (var option in item._itemOption)
                {
                    if (option?._optionTemplate == null || option._optionTemplate.id == 8 || option._optionTemplate.id == 22) continue;
                    if (option._optionTemplate.id == 9)
                    {
                        puchingEff.SetActive(true);
                        for(int i = 0; i < option._param; i++)
                        {
                            puchingImage[i].gameObject.SetActive(true);
                        }
                        continue;
                    }
                    string name = option._optionTemplate.name.Replace("#", option._param.ToString());
                    string color = option._active == 1 ? ReadColor.Blue : ReadColor.Blue;
                    //string color = option._active == 1 ? ReadColor.Blue : ReadColor.WhiteFade;
                    sb.AppendLine($"- {ColorWrap(name, color)}");
                   /* if (option._type is 1 or 2 or 3)
                        sb.AppendLine($"{ColorWrap(name, ReadColor.Black)}:");
                    else
                        sb.AppendLine(option._min > 0 && option._max > 0 && UIManager.Instance._UiWindowCurrent.WindowType == WindowType.UI_Shop
                            ? $"- {ColorWrap(name, color)} {ColorWrap($"({option._min} - {option._max})", color)}"
                            : $"- {ColorWrap(name, color)}");*/
                }
            }

            return sb;
        }

        public StringBuilder GetSkillInfo(Skill skill)
        {
            _sb.Clear();
            if (skill == null || skill._SkillId == -1) return null;

            var sb = _sb;
            sb.AppendLine(ColorWrap(skill._Name, ReadColor.Gold));
            sb.AppendLine(ColorWrap(skill._Description, ReadColor.Gold));
            sb.AppendLine($"Cấp Hiện Tại: {ColorWrap(skill._Point.ToString(), ReadColor.Gold)}");
            sb.AppendLine(skill._Type == 0
                ? $"Mana Tiêu Hao: {ColorWrap(skill._manaUse.ToString(), ReadColor.Gold)}"
                : $"Mana Tiêu Hao: {ColorWrap(skill._manaUse.ToString(), ReadColor.Gold)} %");
            sb.AppendLine($"Thời Gian Hồi Chiêu: {ColorWrap((skill._coolDown / 1000f).ToString("0.00"), ReadColor.Gold)} giây");
            sb.AppendLine($"Tấn Công + {ColorWrap((skill._Damage).ToString(), ReadColor.Gold)} %");
            sb.AppendLine($"Tấn Công Hệ + {ColorWrap((skill._DamageElement).ToString(), ReadColor.Gold)} %");
            sb.AppendLine($"Phạm Vi Ảnh Hưởng: {ColorWrap(skill._dy.ToString(), ReadColor.Gold)}");
            sb.AppendLine($"Cấp Tối Đa: {ColorWrap(skill._maxPoint.ToString(), ReadColor.Gold)}");

            return sb;
        }

        #endregion
    }
}
