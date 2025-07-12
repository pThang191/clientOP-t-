using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.Items
{
    public enum ItemUsageType
    {
        Usable,
        NonUsable
    }
    public enum ItemUIType
    {
        Inventory,
        Shop,
        Upgrade,
        Chest,
        Clan,
        Body,
        Skill,
        Equipment

    }
    [System.Serializable]
    public abstract class ItemBase:MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Item _item;
        public Image _icon;        
        public ItemUIType _UiType;
        public ItemUsageType _itemUsage;
        public Button _Button;
        public bool _isCanDrag;
        public Transform _mparent = null;
        public CanvasGroup _canvasGroup;
        public RectTransform _rectTransform;
       
        public virtual void OnInit()
        {         
           /* _icon.sprite = Resources.Load<Sprite>("Item/" + _item._itemId);
            if (_icon.sprite == null)
            {
                _icon.sprite = Resources.Load<Sprite>("Item/" + 7);
            }*/
        }
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (!_isCanDrag)return;
            _mparent = this.transform.parent;
            this.transform.SetParent(this.transform.parent.parent.parent.parent);
            _canvasGroup.blocksRaycasts = false;
        }
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (!_isCanDrag) return;
            this.transform.position = eventData.position;

        }
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            if (!_isCanDrag) return;
            this.transform.SetParent(_mparent);
            this.transform.position = _mparent.position;
            _canvasGroup.blocksRaycasts = true;
        }
        protected virtual void Awake()
        {
        }
        public virtual void OnEnable()
        {
            //_Button.onClick.AddListener(Use);

        }
        public virtual void OnDisable()
        {
            //_Button.onClick.RemoveListener(Use);

        }
        private void OnDestroy()
        {
            //_Button.onClick.RemoveListener(Use);

        }
        public virtual void Use()
        {
            if (_item != null)
            {
                UIShowItem uiShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
                uiShowItem.SetDataItem(_item, this);
            }
            MainLog.Log("UseItem", $"{_item._itemId}", ReadColor.Gold);
        }             
    }
   

}
