using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UIScripts.Items
{
    public class ItemUpgrade : ItemBase
    {
        public TextMeshProUGUI _textInfo;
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

