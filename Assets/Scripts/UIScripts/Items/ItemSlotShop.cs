using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UIScripts.Items;
using UnityEngine.EventSystems;
using UIScripts.SystemUI;
namespace UIScripts.Items
{
    public class ItemSlotShop : ItemSlot
    {
        public Image _imageItemBuy;
        public TextMeshProUGUI _price;
        public Button _buyButton;
        public void Oninit()
        {
            string textPrice=string.Empty;
            if (Item._buyYen > 0)
            {
                textPrice= Item._buyYen.ToString();
            }
            if (Item._buyLuongKhoa > 0)
            {
                textPrice = Item._buyLuongKhoa.ToString();
            }
            if (Item._buyLuong > 0)
            {
                textPrice = Item._buyLuong.ToString();
            }
            if (Item._quantityItemTrade > 0)
            {
                textPrice = Item._quantityItemTrade.ToString();
            }
            _price.text = "x"+textPrice;
            _buyButton.onClick.AddListener(() => {
                if (Item._isMuaNhieu)
                {
                    UIInput uIInput = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                    if (uIInput != null)
                    {
                        uIInput.SetTypeInput(TypeInput.Shop, 0, "Nhập số lượng muốn mua", Item);
                        uIInput.OpenMe();
                    }
                }
                else
                {
                    GameServer.gI().BuyItem(0, (short)Item._itemId, 1);

                }
            });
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
    }
}

