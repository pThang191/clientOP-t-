using Spine.Unity;
using TMPro;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.Items
{
    public class ItemSlotMemBerParty : ItemSlot
    {
        public TextMeshProUGUI _namePlayer;
        public SkeletonGraphic _skeleton;
        public Button _Invite;
        public PartyMember _member;
        public GameObject _panel;
        public Button _Info;
        public Button _Leader;
        public Button _kick;
        public Button _close;
        public void Init()
        {
            _panel.SetActive(false);
            _Info.onClick.AddListener(() => {
               GameServer.gI().GetInfoPlayerOther(_member._partyMemberId);
            });
            _kick.onClick.AddListener(() => {
                GameServer.gI().RemoveMemberParty(_member._partyMemberId,0);
            });
            _close.onClick.AddListener(() => { _panel.SetActive(false); });
        }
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

        public override void SeletecMe()
        {
            base.SeletecMe();
          
            switch (typeItemSlot)
            {
                case TypeItemSlot.MemberParty:
                    UIParty uIParty = UIManager.Instance.Get<UIParty>(WindowType.UI_Party);
                    if (uIParty != null)
                    {
                        foreach(var data in uIParty._itemSlotMemberParty)
                        {
                            data._panel.SetActive(false);
                        }
                    }
                    if (_member._partyMemberId != -1 && _member._partyMemberId!=GameData.Instance._DataMain._playerId)
                    {
                        _panel.SetActive(true);
                    }
                   
                    break;
            }
        }
    }
}

