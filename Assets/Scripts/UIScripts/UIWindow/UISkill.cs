using Cysharp.Threading.Tasks;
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
    public class UISkill : MonoBehaviour
    {
        #region UI References

        public TextMeshProUGUI _pointSkill;                       
        public List<ItemSlot> _listSkillBase;                    
        public List<ItemSlot> _listSkillMagic;                    
        public Skill _currentItemSelect;       
        public int _point;

        #endregion

        #region Unity Lifecycle

        public  void Init()
        {
            try
            {
                            
                if (GameData.HasInstance)
                {
                    UpdePointSkill();
                    SetAllSkill(GameData.Instance._DataMain._SkillsAll);
                    CreateSkill();
                }

                GameEvent.Instance.Subscribe(ListEvent.UpdateSkill.ToString(), CreateSkill);
                GameEvent.Instance.Subscribe(ListEvent.UseItem.ToString(), ShowUseItem);
                GameEvent.Instance.Subscribe(ListEvent.UpdatePointSkill.ToString(), UpdePointSkill);
                GameEvent.Instance.Subscribe<List<Skill>>(ListEvent.GetallSkill.ToString(), SetAllSkill);
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Xảy ra lỗi khi Khởi Tạo:", $"\n{errorDetail}", ReadColor.Silver);
            }
            
        }

       

        protected  void OnDestroy()
        {
           
            GameEvent.Instance.Unsubscribe(ListEvent.UpdateSkill.ToString(), CreateSkill);
            GameEvent.Instance.Unsubscribe(ListEvent.UpdatePointSkill.ToString(), UpdePointSkill);
            GameEvent.Instance.Unsubscribe(ListEvent.UseItem.ToString(), ShowUseItem);
            GameEvent.Instance.Unsubscribe<List<Skill>>(ListEvent.GetallSkill.ToString(), SetAllSkill);
        }

        #endregion

        #region UIBase Overrides                
        #endregion

        #region Skill Logic
        private void SetAllSkill(List<Skill> skills)
        {
            int indexz = 0;
            int indexc = 0;
            for(int i=0; i < skills.Count; i++)
            {
                switch (skills[i]._isMagicSkill)
                {
                    case true:
                        _listSkillMagic[indexz]._Skill = skills[i];
                        indexz++;
                        break;
                    case false:
                        _listSkillBase[indexc]._Skill = skills[i];
                        indexc++;
                        break;

                }
            }        
        }
        public void UpdePointSkill()
        {
            _point = GameData.Instance._DataMain._skillPoint;
            _pointSkill.text ="Điểm Khả Dụng: " +_point.ToString();
        }

        public void CreateSkill()
        {
            UIManager.Instance.SelectUI(null);
            var skillList = GameData.Instance._DataMain._Skills;

            foreach (var skill in skillList)
            {
                foreach (var baseSlot in _listSkillBase)
                {
                    if (baseSlot._Skill._Id == skill._Id)
                    {
                        baseSlot._Skill = skill;
                        break; // dừng vì đã cập nhật
                    }
                }

                foreach (var magicSlot in _listSkillMagic)
                {
                    if (magicSlot._Skill._Id == skill._Id)
                    {
                        magicSlot._Skill = skill;
                        break;
                    }
                }
            }



        }

        public void UpSkill()
        {
            var uiShow = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
          

            if (uiShow != null && _currentItemSelect != null)
            {
                var addOne = uiShow.CreateButtonconfirm();
                addOne._des.text = "Cộng";
                addOne.button.onClick.AddListener(() =>
                {
                    GameServer.gI().SendUpSkill(_currentItemSelect._Id, 1);
                    uiShow.CloseMe();
                  
                });

                if (_point > 1)
                {
                    var addMore = uiShow.CreateButtonconfirm();
                    addMore._des.text = "Cộng Nhiều";
                    addMore.button.onClick.AddListener(() =>
                    {
                        uiShow.CloseMe();
                        var input = UIManager.Instance.Get<UIInput>(WindowType.UI_Input);
                        if (input != null)
                        {
                            input.SetTypeInput(TypeInput.PlusSkill, _currentItemSelect._Id, "Nhập Điểm Kỹ Năng");
                            input.OpenMe();
                            input._Ok.onClick.AddListener(() =>
                            {
                                
                            });
                        }
                    });
                }

                uiShow.OpenMe();
            }
        }

        public void AssignSkill()
        {
            var uiShow = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);
            var Uiskill = UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD);
            if (uiShow != null )
            {
                for (int i = 0; i < GameData.Instance._DataMain._skillbar.Count; i++)
                {
                    if (GameData.Instance._DataMain._skillbar[i] != _currentItemSelect._Id)
                    {                      
                        int index = i;
                        var btn = uiShow.CreateButtonconfirm();
                        btn._des.text = $"Gán Vào Ô {index + 1}";
                        btn.button.onClick.AddListener(() =>
                        {
                            for (int j = 0; j < GameData.Instance._DataMain._skillbar.Count; j++)
                            {
                                if (GameData.Instance._DataMain._skillbar[j] == (sbyte)_currentItemSelect._Id)
                                {
                                    GameData.Instance._DataMain._skillbar[j] = -1;
                                    Uiskill._skillSlots[j].idSkill = -1;
                                    Uiskill._skillSlots[j].Init();
                                    Uiskill._skillSlots[j].gameObject.SetActive(false);
                                }
                            }

                            GameData.Instance._DataMain._skillbar[index] = (sbyte)_currentItemSelect._Id;
                            Uiskill._skillSlots[index].idSkill = (sbyte)_currentItemSelect._Id;
                            Uiskill._skillSlots[index].Init();
                            Uiskill._skillSlots[index].gameObject.SetActive(true);
                            GameServer.gI().SendSkillStack(GameData.Instance._DataMain._skillbar);
                            uiShow.CloseMe();
                            
                        });
                    }
                }

                uiShow.OpenMe();
            }
        }

        public void ShowUseItem()
        {
            if (!gameObject.activeInHierarchy) return;
          

           /* var uiShow = UIManager.Instance.Get<UIShowItem>(WindowType.UI_ShowItem);

            if (uiShow != null && _currentItemSelect != null)
            {
                var btnAdd = uiShow.CreateButtonconfirm();
                btnAdd._des.text = "Cộng";
                btnAdd.button.onClick.AddListener(() =>
                {
                    uiShow.CloseMe();
                  
                UIDelaySystem.WaitUntil(() => !uiShow.gameObject.activeInHierarchy, () => UpSkill(),this).Forget();
                });

                var btnAssign = uiShow.CreateButtonconfirm();
                btnAssign._des.text = "Gán";
                btnAssign.button.onClick.AddListener(() =>
                {
                    uiShow.CloseMe();
                 
                    UIDelaySystem.WaitUntil(() => !uiShow.gameObject.activeInHierarchy, () => AssignSkill(),this).Forget();
                });

                uiShow.OpenMe();
            }*/
        }

        #endregion
    }
}


