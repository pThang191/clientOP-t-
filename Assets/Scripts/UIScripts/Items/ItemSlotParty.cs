using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.Items
{
    public class ItemSlotParty : ItemSlot
    {
        public Image _IconParty;
        public TextMeshProUGUI _nameParty;
        public TextMeshProUGUI _CaptainParty;
        public TextMeshProUGUI _MemberParty;
        public Button _JoinParty;
        public PartyMember _partyMember;
        public Party _party=new Party();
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
    }
}

