using System.Collections.Generic;
using System.Text;
using UIScripts.Items;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIScripts.UIOverlay
{
    public class UILoading : UIBase
    {
        
        public Image _BackGround;
        public List<Sprite> _Sprite;
        public int pt;
        public bool _isLoading;
        public override void Init()
        {
            pt = 0;
            base.Init();
        }

        public override void OnPointerClick(PointerEventData pointerEventData)
        {
            base.OnPointerClick(pointerEventData);
        }

        public override void Open()
        {
            base.Open();

            _BackGround.sprite = _Sprite[pt];
            if (pt < _Sprite.Count-1)
            {
                pt++;
            }else pt=0;
            Invoke("CloseMe", 1);
        }

        public override void OpenMe()
        {
            base.OpenMe();
        }
        public override void Close()
        {
            base.Close();
            gameObject.SetActive(false);
        }

        public override void CloseMe()
        {
            base.CloseMe();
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

