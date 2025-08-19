using CharacterScript.Enemy;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UIScripts.SystemUI;
using UIScripts.UIHUD;
using UnityEngine;
namespace CharacterScript.Player
{
    public class CharacterSkillSystem : MonoBehaviour
    {
        #region
        [Header("Component")]
        [SerializeField]private CharacterPlayer _characterPlayer;
        public int idskill;
        public List<sbyte> idskill1;

        private void Start()
        {
           

        }
        public void Init()
        {
            if (_characterPlayer._isMain)
            {
                idskill1 = new List<sbyte>()
            {
                0,0,0,0,0
            };
                for (int i = 0; i < idskill1.Count; i++)
                {
                    if (GameData.Instance._DataMain._Skills.Count >= i + 1)
                    {
                        idskill1[i] = (sbyte)GameData.Instance._DataMain._Skills[i]._Id;
                    }
                }
                idskill = idskill1[0];
                GameServer.gI().SendSkillStack(idskill1);
            }

        }
        #endregion
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                GameServer.gI().SendSkillStack(idskill1);

            }
            if (Input.GetKeyDown(KeyCode.N))
            {
                UseSkill(idskill);

            }
            if(InputController.HasInstance 
                && UIManager.HasInstance 
                && !UIManager.Instance.IsOpenUI  
                &&  InputController.Instance.CheckInputKeyboard() > 0 
                && InputController.Instance.CheckInputKeyboard()<6)
            {
                UISkillHUD uIActionHUD = UIManager.Instance.Get<UISkillHUD>(WindowType.UI_SkillHUD);
                if (uIActionHUD != null)
                {
                    uIActionHUD._skillSlots[InputController.Instance.CheckInputKeyboard()-1]._use.onClick.Invoke();
                }
            }
        }

        public void SendSkill(List<byte> idskill)
        {
            GameServer.gI().SendSkillStack(idskill1);

        }

        public void UseSkill(int idSkill)
        {
            var skillToUse = GameData.Instance._DataMain._Skills.Find(s => s._Id == idSkill);
            if (skillToUse._Id==18)
            {
                GameServer.gI().SendEff((short)idSkill);
                return;
            }
            if (skillToUse == null || TargetController.Instance._targetNow == null) return;
            /* long currentTime = CurrentTimeMillis();
             if (skillToUse.lastTimeUseThisSkill > currentTime) return;
             bool hasEnoughMana = skillToUse._Type switch
             {
                 0 => GameData.Instance._DataMain._mp >= skillToUse._manaUse,
                 1 => GameData.Instance._DataMain._mp >= (GameData.Instance._DataMain._mpFull * skillToUse._manaUse / 100),
                 _ => false
             };
             if (!hasEnoughMana) { return; }
             if(!IsSkillInRange(skillToUse))return;*/
            List<byte> bytes = new List<byte>();
            if (TargetController.Instance._targetNow is EnemyCharacter)
            {
                bytes.Add((byte)TargetController.Instance._targetNow.GetComponent<EnemyCharacter>()._enemyData._indexEnemy);
                GameServer.gI().SendEffOther(skillToUse._Id, 0, (byte)TargetController.Instance._targetNow.GetComponent<EnemyCharacter>()._enemyData._indexEnemy);

            }
            if (TargetController.Instance._targetNow is CharacterPlayer)
            {
                bytes.Add((byte)TargetController.Instance._targetNow.GetComponent<CharacterPlayer>()._CharData._playerId);
                GameServer.gI().SendEffOther(skillToUse._Id, 1, TargetController.Instance._targetNow.GetComponent<CharacterPlayer>()._CharData._playerId);

            }


        }
        private bool IsSkillInRange(Skill skill)
        {
            float dx = CheckDistanceX();
            float dy = CheckDistanceY();

            return dx < skill._dx && dy < skill._dy;
        }
        public float CheckDistanceX()
        {
            if (TargetController.Instance._targetNow != null)
            {
                return Mathf.Abs(_characterPlayer.transform.position.x - TargetController.Instance._targetNow.transform.position.x);
            }
            else
            {
                return 0;
            }

        }
        public float CheckDistanceY()
        {
            if (TargetController.Instance._targetNow != null)
            {
                return Mathf.Abs(_characterPlayer.transform.position.y - TargetController.Instance._targetNow.transform.position.y);
            }
            else
            {
                return 0;
            }

        }
        public long CurrentTimeMillis()
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (DateTime.UtcNow.Ticks - dateTime.Ticks) / 10000;
        }
    }
}

