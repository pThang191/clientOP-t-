using System.Text;
using TMPro;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace UIScripts.UIOverlay
{
    public enum TypeConfirm
    {
        SellItem,
        DeleteItem,
        BuyItem,
        LogOut,
        Nothing,
        CleanPoint,
        CleanPointSkill
    }
    public class UIConfirm : UIBase
    {
        public GameObject _Panel;
        public Button _Confirm;
        public Button _Close;
        public TextMeshProUGUI _des;
        [Header("Confirm2")]
        public GameObject _Panel1;
        public Button _Confirm1;
        public Button _Close1;
        public TextMeshProUGUI _des1;
        public override void Init()
        {
            base.Init();
            _Close.onClick.AddListener(CloseMe);
        }
        public void SetConfirm(string des,TypeConfirm typeConfirm, int indexUI, int Quantity=1)
        {
            _des.text = des;
            _Panel.SetActive(true);
            switch (typeConfirm)
            {
                case TypeConfirm.SellItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().SellItem(1, 1, (short)indexUI);
                        CloseMe();
                    });
                   
                    break;
                case TypeConfirm.DeleteItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().ThrowItem((short)indexUI,1);
                        CloseMe();
                    });
                  
                    break ;
                case TypeConfirm.BuyItem:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().BuyItem(1, (short)indexUI, Quantity);
                        CloseMe();
                    });
                  
                    break;
                case TypeConfirm.LogOut:
                    _Confirm.onClick.AddListener(() =>
                    {
                        SceneManager.LoadScene(2);
                        CloseMe();
                    });

                    break;
                case TypeConfirm.Nothing:
                    _Confirm.onClick.AddListener(() =>
                    {
                       
                        CloseMe();
                    });

                    break;
                case TypeConfirm.CleanPoint:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().SendCleanPoint();
                        CloseMe();
                    });
                    break;
                case TypeConfirm.CleanPointSkill:
                    _Confirm.onClick.AddListener(() =>
                    {
                        GameServer.gI().SendCleanPointSKill();
                        CloseMe();
                    });
                    break;
            }
        }

        public void SetConfirm2(string name,int type,int idplayer,int code=-1)
        {
            _Panel1.SetActive(true);
            _des1.text = name;
            switch (type)
            {
                case 0:
                    _Confirm1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmParty(idplayer, 0);
                        CloseMe();
                    });
                    _Close1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmParty(idplayer, 1);
                        CloseMe();
                    });
                    break;
                case 1:
                    _Confirm1.onClick.AddListener(() =>
                    {
                        GameServer.gI().ConfirmInviteParrty(idplayer, code);
                        CloseMe();
                    });
                    _Close1.onClick.AddListener(() =>
                    {
                        
                        CloseMe();
                    });
                    
                    break;

            }
            OpenMe();
            Invoke("CloseMe", 10);
        }
        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();
            UIManager.Instance.SetSelectUICurrent(_Confirm.gameObject);
        }

        public override void OpenMe()
        {
            base.OpenMe();

        }

        public override void ShowInfoItem(StringBuilder sb, Item item, Skill skill = null, ItemSlot itemSlot=null)
        {
            base.ShowInfoItem(sb, item, skill, itemSlot);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _Close.onClick.RemoveAllListeners();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _Confirm.onClick.RemoveAllListeners();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
        }
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
            _Panel.SetActive(false);
            _Panel1.SetActive(false);
        }

        public override void CloseMe()
        {
            base.CloseMe();
        }

    }
}

