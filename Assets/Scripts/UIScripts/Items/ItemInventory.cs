using TMPro;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UIScripts.Items
{
    public class ItemInventory : ItemBase
    {
        public TextMeshProUGUI _quantity;
        public override void OnBeginDrag(PointerEventData eventData)
        {
            base.OnBeginDrag(eventData);
        }

        public override void OnDisable()
        {
            base.OnDisable();
        }

        public override void OnDrag(PointerEventData eventData)
        {
            base.OnDrag(eventData);
        }

        public override void OnEnable()
        {
            base.OnEnable();
        }

        public override void OnEndDrag(PointerEventData eventData)
        {
            base.OnEndDrag(eventData);
        }

        public override void OnInit()
        {
            base.OnInit();
            if (_item != null&&_quantity!=null )
            {               
                _quantity.text = _item._quantity.ToString();
            }
        }

        public override void Use()
        {
            base.Use();
        }

        protected override void Awake()
        {
            base.Awake();
        }
    }
}


