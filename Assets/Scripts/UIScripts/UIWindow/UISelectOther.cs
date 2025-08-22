using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.UIWindow
{
    public class UISelectOther : UIBase
    {
        public int idplayer;
        [Header("Button")]
        [SerializeField] Button ShowInfo;
        [SerializeField] Button Friend;
        [SerializeField] Button Solo;
        [SerializeField] Button Trade;
        [SerializeField] Button InviteToClan;
        [SerializeField] Button InviteToParty;
        public override void Close()
        {
            base.Close();
            idplayer=int.MaxValue;
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }

        public override void Init()
        {
            base.Init();
            Trade.onClick.AddListener(() =>
            {
                GameServer.gI().TradeItem(0, idplayer);
                CloseMe();
            });
            ShowInfo.onClick.AddListener(() => { GameServer.gI().GetInfoPlayerOther(idplayer); });
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            gameObject.SetActive(true);
            base.Open();
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }

        public override void SetUITarget()
        {
            base.SetUITarget();
        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot = null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
    }
}

