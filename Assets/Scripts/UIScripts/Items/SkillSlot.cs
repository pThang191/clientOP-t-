using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using CharacterScript.Player;
using UIScripts.SystemUI;
using UIScripts.UIHUD;
using System.Collections.Generic;


namespace UIScripts.Items
{
    public class SkillSlot : MonoBehaviour
    {
        public int idSkill;
        public Image imageSkill;
        public Image eff;
        public Button _use;
        [Header("coolDown")]
        public GameObject pannelCoolDow;
        public TextMeshProUGUI _time;
        public TextMeshProUGUI _count;
        public Image fillAmountl;
        CharacterSkillSystem characterSkillSystem ;
        public List<int> idskillList = new List<int> { 4, 6, 18 ,8};
        private Tweener cooldownTweener;

        public void Init()
        {
            imageSkill.gameObject.SetActive(idSkill != -1);

            _use.onClick.AddListener(() =>
            {
                if(pannelCoolDow.activeInHierarchy)return;
                UISkillHUD uISkillHUD = UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD);
                if (uISkillHUD._skillSlotCurent != this)
                {
                    uISkillHUD._skillSlotCurent = this;
                    UIActionHUD uIActionHUD = UIManager.Instance.Get<UIActionHUD>(WindowType.UI_ActionHUD);
                    if (uIActionHUD != null)
                    {
                        uIActionHUD.CharacterSkillSystem.idskill = idSkill;
                    }
                    foreach (var data in uISkillHUD._skillSlots)
                    {
                        if (data == uISkillHUD._skillSlotCurent)
                        {
                            data.eff.gameObject.SetActive(true);
                        }
                        else
                        {
                            data.eff.gameObject.SetActive(false);
                        }
                    }

                }
                else
                {
                    if (characterSkillSystem is null)
                    {
                        characterSkillSystem = GameController.Instance._mainCharacter.GetComponentInChildren<CharacterSkillSystem>();
                    }
                  
                    if (idSkill > 0)
                    {
                        if (characterSkillSystem is not null)
                        {
                            bool hasSkill6 = idskillList.Contains(idSkill);
                            if (idSkill is 8 or 6 or 4 or 18 or 9 or 11 or 12)
                            {
                                characterSkillSystem.UseSkill(idSkill);
                                Debug.Log("Use Skill " + idSkill);

                            }
                            else
                            {
                                if (TargetController.Instance._target2 != null || TargetController.Instance._targetNow != null)
                                {

                                    InputController.Instance.isAuto = true;
                                    InputController.Instance.isAttack = true;
                                }
                               
                               
                            }
                            
                           
                        }
                    }
                }
               

            });
        }

        public void SetCoolDown(float time)
        {
            var skillToUse = GameData.Instance._DataMain._Skills.Find(s => s._Id == idSkill);
            skillToUse.lastTimeUseThisSkill = MSystem.currentTimeMillis() + (long)time;
            if (cooldownTweener != null && cooldownTweener.IsActive()) cooldownTweener.Kill();          
            time /= 1000;
            pannelCoolDow.SetActive(true);
            fillAmountl.fillAmount = 1f;
            _time.text = time.ToString("0.0")+"s";
           
            float currentTime = time;

            cooldownTweener = DOTween.To(() => currentTime, x => {
                currentTime = x;
                fillAmountl.fillAmount = currentTime / time;
                _time.text = currentTime.ToString("0.0")+"s"; 
            }, 0f, time).OnComplete(() => {
                pannelCoolDow.SetActive(false);
            }).SetEase(Ease.Linear);
        }

        private void OnDisable()
        {
            cooldownTweener.Kill();
        }
    }
}
