using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using CharacterScript.Player;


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

        private Tweener cooldownTweener;

        public void Init()
        {
            imageSkill.gameObject.SetActive(idSkill != -1);

            _use.onClick.AddListener(() =>
            {
                if(characterSkillSystem is null)
                {
                    characterSkillSystem = GameController.Instance._mainCharacter.GetComponentInChildren<CharacterSkillSystem>();
                }
                if (idSkill >0)
                {
                    if (characterSkillSystem is not null)
                    {
                      characterSkillSystem.UseSkill(idSkill);
                    }
                }
            });
        }

        public void SetCoolDown(float time)
        {
            time /= 1000;
            if (cooldownTweener != null && cooldownTweener.IsActive()) cooldownTweener.Kill();

            pannelCoolDow.SetActive(true);
            fillAmountl.fillAmount = 1f;
            _time.text = time.ToString("0.0"); 

            float currentTime = time;

            cooldownTweener = DOTween.To(() => currentTime, x => {
                currentTime = x;
                fillAmountl.fillAmount = currentTime / time;
                _time.text = currentTime.ToString("0.0"); 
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
