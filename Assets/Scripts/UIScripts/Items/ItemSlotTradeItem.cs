using UnityEngine;
using UIScripts.Items;
using UnityEngine.EventSystems;
using UIScripts.UIOverlay;
using UIScripts.SystemUI;
using UIScripts;
using UIScripts.UIWindow;
public class ItemSlotTradeItem : ItemSlot
{
    public int type;
    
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
        UIShowItem uIShowItem = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
        UITradeIitem uITradeIitem = UIManager.Instance.Get<UITradeIitem>(WindowType.UI_TradeItem);
        switch (typeItemSlot) {
            case TypeItemSlot.TradeItem:
                if (Item._quantity > 0 && ItemBase.gameObject.activeInHierarchy)
                {
                    
                    if (type is 1)
                    {
                        ButtonItem item = uIShowItem.CreateButtonItem();
                        item.text.text = "Giao Dịch";
                        item.button.onClick.AddListener(() =>
                        {
                            if (Item._quantity is 1)
                            {
                                GameServer.gI().TradeItem(2, 0, (short)Item._indexUI, 1);
                            }
                            else
                            {
                                UIManager.Instance.Get<UIInput>(WindowType.UI_Input).SetTypeInput(TypeInput.TradeItem1, 0, "Nhập số lượng muốn trao đổi", Item);
                            }

                            uIShowItem.CloseMe();
                        });
                    }
                    if (type is 0 && !uITradeIitem._isLock)
                    {
                        ButtonItem item = uIShowItem.CreateButtonItem();
                        item.text.text = "Lấy ra";
                        item.button.onClick.AddListener(() =>
                        {
                            if (Item._quantity is 1)
                            {
                                GameServer.gI().TradeItem(4, 0, (short)Item._indexUI);
                                uITradeIitem.RemoveItemTrade(Item);
                                UIManager.Instance.SelectUI(null);
                                Destroy(this.gameObject);
                            }
                          
                            uIShowItem.CloseMe();
                        });
                    }
                    
                    


                    uIShowItem.ShowItem(uIShowItem.GetPlayerInfoStringBuilder(Item));
                    uIShowItem.LoadItem(Item);
                    return;
                }
                break;
        }
    }
}
