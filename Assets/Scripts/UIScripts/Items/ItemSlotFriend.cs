using TMPro;
using UIScripts.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.Items
{
    public class ItemSlotFriend : ItemSlot
    {
        public Image _icon;
        public TextMeshProUGUI _name;
        public TextMeshProUGUI _online;
        public Friend _friend;
        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
        }
        public void Onset()
        {
            if (_friend != null)
            {
                _name.text=$"{_friend._name}---{_friend._level}";
                _online.text = _friend._isOnline ? "Online" : "Offline";

            }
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
    }
}

