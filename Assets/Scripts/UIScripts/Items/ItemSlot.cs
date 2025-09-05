using Cysharp.Threading.Tasks;
using System.ComponentModel;
using UIScripts.SystemUI;
using UIScripts.UIOverlay;
using UIScripts.UIWindow;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace UIScripts.Items
{
   public enum TypeItemSlot { Inventory,Equiment,Upgrade,Skill,Shop,TradeItem,Party,MemberParty}
    public class ItemSlot : MonoBehaviour, IDropHandler, IPointerClickHandler, IDeselectHandler, ISelectHandler, IPointerExitHandler
    {
        public GameObject _vfx;
        public RectTransform rectTransform;
        public Button Button;
        public Item Item=new Item();
        public ItemBase ItemBase;
        public Skill _Skill;
        public TypeItemSlot typeItemSlot;
        public UIManager uIManager=>UIManager.Instance;
        private void Awake()
        {
            //Button.onClick.AddListener(Onselect);
        }
        public virtual void OnDrop(PointerEventData eventData)
        {
            if (transform.childCount > 0) return;
            ItemBase cardrag = eventData.pointerDrag.GetComponent<ItemBase>();
            if (cardrag != null)
            {
                ItemSlot itemSlot= cardrag._mparent.gameObject.GetComponent<ItemSlot>();
                if (itemSlot != null)
                {
                    itemSlot.Item=new Item();
                }
                cardrag._mparent = this.transform;
                Item= cardrag._item;
                uIManager.SelectUI(rectTransform);
            }

        }
        public virtual void Onselect()
        {
            SeletecMe();
        }
        public void OnPointerClick(PointerEventData eventData)
        {
           
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                SeletecMe();
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                switch (typeItemSlot)
                {
                    case TypeItemSlot.Equiment:
                        GameServer.gI().GetItem(3, (short)Item._template._typeBody);
                        
                        break;
                    case TypeItemSlot.Upgrade:
                        break;
                    case TypeItemSlot.Skill:

                        break;
                    case TypeItemSlot.Inventory:
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_MenuMe)
                        {
                            GameServer.gI().UseItem((short)Item._indexUI);
                        }
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_Upgrade)
                        {
                            uIManager.Get<UIUpgarde>(WindowType.UI_Upgrade).AddItemToUpgrade(Item);
                        }
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_Shop)
                        {
                            GameServer.gI().SellItem(0, 1, (short)Item._indexUI);
                        }

                        break;
                    case TypeItemSlot.Shop:
                        GameServer.gI().BuyItem(0, (short)Item._itemId, 1);
                        break;
                }
              
            }
        }
       
     
        public void OnPointerExit(PointerEventData eventData)
        {
            
        }
        public virtual void OnDeselect(BaseEventData eventData)
        {
            //UIManager.Instance.SelectUI(null);

        }
        public virtual void OnSelect(BaseEventData baseEventData)
        {
           //SeletecMe();
        }
        public virtual void SeletecMe()
        {
            if(typeItemSlot is not TypeItemSlot.Shop && typeItemSlot is not TypeItemSlot.Upgrade)
            {
                uIManager.SelectUI(rectTransform);

            }
            uIManager.ItemSlottarget = this;
            //UIManager.Instance.ShowItem(Item, this, _Skill);
            UIShowItem uIShowItem = uIManager.Get<UIShowItem>(WindowType.UI_ShowItem);
           
            switch (typeItemSlot)
            {
                case TypeItemSlot.Inventory:
                    if (Item._quantity > 0&& ItemBase.gameObject.activeInHierarchy)
                    {                       
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_MenuMe)
                        {
                            ButtonItem item = uIShowItem.CreateButtonItem();
                            item.text.text = "Sử Dụng";
                            item.button.onClick.AddListener(() =>
                            {
                                GameServer.gI().UseItem((short)Item._indexUI);
                                uIShowItem.CloseMe();
                            });
                            ButtonItem item1 = uIShowItem.CreateButtonItem();
                            item1.text.text = "Xóa Bỏ";
                            item1.button.onClick.AddListener(() =>
                            {
                                GameServer.gI().ThrowItem((short)Item._indexUI, 0);
                                uIShowItem.CloseMe();

                            });
                            ButtonItem item2 = uIShowItem.CreateButtonItem();
                            item2.text.text = "Bán";
                            item2.button.onClick.AddListener(() =>
                            {
                                GameServer.gI().SellItem(0, 1, (short)Item._indexUI);
                                uIShowItem.CloseMe();

                            });

                        }
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_Upgrade)
                        {
                            UIUpgarde uIUpgarde = uIManager.Get<UIUpgarde>(WindowType.UI_Upgrade);
                            if (uIUpgarde != null)
                            {
                                if (uIUpgarde._typeSend == 6)
                                {

                                    ButtonItem item1 = uIShowItem.CreateButtonItem();
                                    item1.text.text = "Thêm Vào Chuyển Hóa";
                                    item1.button.onClick.AddListener(() =>
                                    {
                                        
                                        uIShowItem.CloseMe();
                                    });
                                   
                                }
                                ButtonItem item = uIShowItem.CreateButtonItem();
                                item.text.text = "Nâng Cấp";
                                item.button.onClick.AddListener(() =>
                                {
                                    uIManager.Get<UIUpgarde>(WindowType.UI_Upgrade).AddItemToUpgrade(Item);
                                    uIShowItem.CloseMe();
                                });
                            }
                           
                        }
                        if (uIManager._UiWindowCurrent.WindowType == WindowType.UI_Shop)
                        {
                            ButtonItem item = uIShowItem.CreateButtonItem();
                            item.text.text = "Bán";
                            item.button.onClick.AddListener(() =>
                            {
                                GameServer.gI().SellItem(0, 1, (short)Item._indexUI);
                                uIShowItem.CloseMe();
                            });
                           
                        }
                        uIShowItem.ShowItem(uIShowItem.GetPlayerInfoStringBuilder(Item));
                        uIShowItem.LoadItem(Item);
                        return;
                    }
                    break;
                case TypeItemSlot.Equiment:
                    if (Item._quantity > 0 && ItemBase.gameObject.activeInHierarchy)
                    {
                        ButtonItem item = uIShowItem.CreateButtonItem();
                        item.text.text = "Tháo Xuống";
                        item.button.onClick.AddListener(() =>
                        {
                            GameServer.gI().GetItem(3, (short)Item._template._typeBody);
                            uIShowItem.CloseMe();
                        });
                        uIShowItem.ShowItem(uIShowItem.GetPlayerInfoStringBuilder(Item));
                        uIShowItem.LoadItem(Item);
                        return;
                    }
                    break;
                case TypeItemSlot.Upgrade:
                    if (Item._quantity > 0 && ItemBase.gameObject.activeInHierarchy)
                    {
                        ButtonItem item = uIShowItem.CreateButtonItem();
                        item.text.text = "Bỏ ra";
                        item.button.onClick.AddListener(() =>
                        {
                           
                            uIManager.Get<UIUpgarde>(WindowType.UI_Upgrade).RemoveItemSlot(this);
                            uIShowItem.CloseMe();
                        });
                        uIShowItem.ShowItem(uIShowItem.GetPlayerInfoStringBuilder(Item));
                        uIShowItem.LoadItem(Item);
                        return;
                    }
                    break;
                case TypeItemSlot.Skill:
                    
                    if (_Skill._Id >-1 )
                    {
                        uIManager.Get<UIInfoMe>(WindowType.UI_MenuMe).UISkill._currentItemSelect = _Skill;
                        if (_Skill._isActive)
                        {
                            ButtonItem item = uIShowItem.CreateButtonItem();
                            item.text.text = "Gán Phím Tắt";
                            item.button.onClick.AddListener(() =>
                            {
                                uIShowItem.CloseMe();
                                UIDelaySystem.WaitUntil(() => !uIShowItem.gameObject.activeInHierarchy, () => uIManager.Get<UIInfoMe>(WindowType.UI_MenuMe).UISkill.AssignSkill(), this).Forget();


                            });
                            ButtonItem item1 = uIShowItem.CreateButtonItem();
                            item1.text.text = "Cộng";
                            item1.button.onClick.AddListener(() =>
                            {
                                uIShowItem.CloseMe();
                                UIDelaySystem.WaitUntil(() => !uIShowItem.gameObject.activeInHierarchy, () => uIManager.Get<UIInfoMe>(WindowType.UI_MenuMe).UISkill.UpSkill(), this).Forget();


                            });
                        }
                       
                        uIShowItem.ShowItem(uIShowItem.GetSkillInfo(_Skill));
                      
                        return;
                    }
                    break;
                case TypeItemSlot.Shop:
                    
                    {
                       /* ButtonItem item = uIShowItem.CreateButtonItem();
                        item.text.text = "Mua";
                        item.button.onClick.AddListener(() =>
                        {
                            GameServer.gI().BuyItem(0, (short)Item._itemId, 1);
                            uIShowItem.CloseMe();
                        });*/
                        uIShowItem.ShowItem(uIShowItem.GetPlayerInfoStringBuilder(Item));
                        uIShowItem.LoadItem(Item);
                      
                    }
                    break;
               
            }
        }

    }
}

