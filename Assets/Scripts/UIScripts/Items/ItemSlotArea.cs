using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace UIScripts.Items
{
    public class ItemSlotArea : ItemSlot
    {
        public TextMeshProUGUI _textArea;
        public int id;
        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
        }

        public override void OnDrop(PointerEventData eventData)
        {
            base.OnDrop(eventData);
        }

        public override void Onselect()
        {
            base.Onselect();
        }

        public override void OnSelect(BaseEventData baseEventData)
        {
            base.OnSelect(baseEventData);
        }
        private void OnDestroy()
        {
            Button.onClick.RemoveAllListeners();
        }
    }
}

