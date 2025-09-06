  using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIWindow
{
    public class UIParty : UIBase
    {
        #region Inspector Fields

        [TitleGroup("Prefab Reference")]
        [SerializeField, Required] private ItemSlotParty _itemSlotParty;
        [SerializeField, Required] public List<ItemSlotMemBerParty> _itemSlotMemberParty;
        [SerializeField, Required] private ItemInviteToParty _ItemInviteToPartyPre;

        [TitleGroup("UI Reference")]
        [SerializeField, Required] private GameObject _content;
        [SerializeField, Required] private GameObject _contentItemInvite;
        [SerializeField, Required] private TextMeshProUGUI _TextNoti;
        [SerializeField, Required] private Button _CreateParty;
        [SerializeField, Required] private Button _Chat;
        [SerializeField, Required] private Button _Find;
        [SerializeField, Required] private Button _Edit;       
        [SerializeField, Required] private GameObject _panel1;
        [SerializeField, Required] private GameObject _panel2;     
        [SerializeField, Required] private GameObject _panel3;     

        [TitleGroup("Runtime Data")]
        [ShowInInspector, ReadOnly] private List<Party> parties = new();
        [ShowInInspector, ReadOnly] private List<PartyMember> _partyMembers = new();
        [ShowInInspector, ReadOnly] private List<ItemSlotParty> itemSlots = new();       
        [ShowInInspector, ReadOnly] private List<ItemInviteToParty> _itemInvite = new();       
        #endregion

        #region Init

        public override void Init()
        {
            try
            {
                base.Init();

                _CreateParty.onClick.AddListener(() =>
                {
                    GameServer.gI().SendParty(1);
                    GameServer.gI().GetInfoPartyMe();
                });
                _Edit.onClick.AddListener(() => {
                    GameServer.gI().SendParty(5);
                });
                for (int i = 0; i < _itemSlotMemberParty.Count; i++)
                {
                    _itemSlotMemberParty[i]._namePlayer.text = string.Empty;
                    _itemSlotMemberParty[i]._Invite.gameObject.SetActive(true);
                    _itemSlotMemberParty[i]._skeleton.gameObject.SetActive(false);                  
                    _itemSlotMemberParty[i]._Invite.onClick.AddListener(() => {
                        CreateListInvite();
                    });
                    _itemSlotMemberParty[i].Init();
                }
                /* _Chat.onClick.AddListener(() =>
                 {
                     var uiMessage = UIManager.Instance.Get<UIMessage>(WindowType.UI_Message);
                     if (uiMessage != null)
                     {
                         uiMessage.OnTabClicked(uiMessage._listTitle[2]); // Tab Party
                         uiMessage.OpenMe();
                     }
                 });*/
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Error Init {WindowType}", $"\n{errorDetail}", ReadColor.Silver);
            }
        }

        #endregion
        private void CreateListInvite()
        {
            foreach (var item in _itemInvite)
            {
                Destroy(item.gameObject);
            }
            _itemInvite.Clear();
            foreach(var data in GameData.Instance._CharacterInMap)
            {
                var item = Instantiate(_ItemInviteToPartyPre, _contentItemInvite.transform);
                item._name.text = data._namePlayer;
                int x= data._playerId;
                item._inviteButton.onClick.AddListener(() =>
                {
                    GameServer.gI().InviteToParty(x);
                });
                item.gameObject.SetActive(true);
            }
            _panel3.gameObject.SetActive(true);
        }
        #region Party List

        public void Set(List<Party> partyList)
        {
            UIManager.Instance.SelectUI(null);
            //_TextNoti.text = string.Empty;           
            ClearList(itemSlots);
            parties = partyList;

            if (parties.Count < 1)
            {
                //_TextNoti.text = "Hiện Không có tổ đội nào";
            }

            foreach (var party in parties)
            {
                var slot = Instantiate(_itemSlotParty, _content.transform);
                slot._party = party;
                slot._nameParty.text= party._partyLeaderName;
                slot._CaptainParty.text=party._partyLeaderName;
                slot._MemberParty.text=$"{party._partyMemCount}/{party._partyMaxMemCount}";
                slot.gameObject.SetActive(true);
                slot._JoinParty.onClick.AddListener(() =>
                {
                    int x = party._partyID;
                    GameServer.gI().JoinParty(x);
                });
                itemSlots.Add(slot);

                
            }

            _panel1.gameObject.SetActive(true);
            _panel2.gameObject.SetActive(false);
            OpenMe();
        }

        #endregion

        #region Party Members

        public void SetMember(List<PartyMember> partyMembers)
        {
            UIManager.Instance.SelectUI(null);
            ClearList(itemSlots);
            _partyMembers = partyMembers;
            for (int i = 0; i < _itemSlotMemberParty.Count; i++)
            {
                _itemSlotMemberParty[i]._namePlayer.text = string.Empty;
                _itemSlotMemberParty[i]._Invite.gameObject.SetActive(true);
                _itemSlotMemberParty[i]._skeleton.gameObject.SetActive(false);
                _itemSlotMemberParty[i]._member = new PartyMember();
            }
            //_TextNoti.text = string.Empty;
            //_CreateParty.gameObject.SetActive(false);
            for (int i = 0; i < _partyMembers.Count; i++)
            {
                _itemSlotMemberParty[i]._namePlayer.text = _partyMembers[i]._partyMemberName;
                _itemSlotMemberParty[i]._Invite.gameObject.SetActive(false);
                _itemSlotMemberParty[i]._skeleton.gameObject.SetActive(true);
                _itemSlotMemberParty[i]._member = _partyMembers[i];
                _itemSlotMemberParty[i].Init();
            }
           

           // _Chat.gameObject.SetActive(true);
            _panel2.gameObject.SetActive(true);
            _panel1.gameObject.SetActive(false);
        }

        private void OnShow(PartyMember member)
        {
            var popup = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            if (popup == null) return;

            if (GameData.Instance._DataMain._roleInParty == 0) // Leader role
            {
                var btnLeave = popup.CreateButtonconfirm();
                btnLeave._des.text = "Hủy Tổ Đội";
                btnLeave.button.onClick.AddListener(() =>
                {
                    popup.CloseMe();
                    GameServer.gI().SendParty(5);
                });

                var btnKick = popup.CreateButtonconfirm();
                btnKick._des.text = "Kích Thành Viên";
                btnKick.button.onClick.AddListener(() =>
                {
                    popup.CloseMe();
                    GameServer.gI().RemoveMemberParty(member._partyMemberId, 0);
                });

                var btnTransfer = popup.CreateButtonconfirm();
                btnTransfer._des.text = "Chuyển Đội Trưởng";
                btnTransfer.button.onClick.AddListener(() =>
                {
                    popup.CloseMe();
                    GameServer.gI().RemoveMemberParty(member._partyMemberId, 1);
                });
            }

            var btnInfo = popup.CreateButtonconfirm();
            btnInfo._des.text = "Xem Thông Tin";
            btnInfo.button.onClick.AddListener(() =>
            {
                popup.CloseMe();
                GameServer.gI().GetInfoPlayerOther(member._partyMemberId);
            });

            popup.OpenMe();
        }

        #endregion

        #region Helper

        private void ClearList<T>(List<T> list) where T : Component
        {
            foreach (var obj in list)
                Destroy(obj.gameObject);
            list.Clear();
        }

        #endregion

        #region UIBase Overrides

        public override void OnPointerClick(PointerEventData pointerEventData) => base.OnPointerClick(pointerEventData);
        public override void Open() => base.Open();
        public override void OpenMe() => base.OpenMe();

        public override void Close()
        {
            base.Close();
            UIManager.Instance.SelectUI(null);
            ClearList(itemSlots);
            gameObject.SetActive(false);
            _Chat.gameObject.SetActive(false);
        }

        public override void CloseMe() => base.CloseMe();
        public override void SetUITarget() => base.SetUITarget();

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null) =>
            base.ShowInfoItem(sb, item, skill, itemSlot);

        protected override void OnDestroy() => base.OnDestroy();
        protected override void OnDisable() => base.OnDisable();
        protected override void OnEnable() => base.OnEnable();

        #endregion
    }
}
