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
            if (!_characterPlayer._isMain) return;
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
            if (skillToUse == null|| _characterPlayer._Animation._isSkill) return;
            long currentTime = MSystem.currentTimeMillis();
            if (skillToUse.lastTimeUseThisSkill > currentTime) return;
            if (skillToUse._Id is 18 or 4 or 6 or 8 or 9 or 11 or 12)
            {
                Debug.Log("Use Skill id: " + idSkill);
                GameServer.gI().SendEff((short)idSkill);
                return;
            }
            var t = TargetController.Instance;
            if (t._targetNow is null)
            {
                if(t._target2 != null)
                {
                    t._targetNow=t._target2;
                    t._target2 = null;
                }
            } 
            if ( t._targetNow == null) return;
                      
            var main = GameData.Instance._DataMain;         
            int needMP = 0;
            if (skillToUse._manaUse > 0) needMP += skillToUse._manaUse;
            if (skillToUse._perManaUse > 0) needMP += Mathf.CeilToInt(main._mpFull * (skillToUse._perManaUse / 100f));           
            int needHP = 0;
            if (skillToUse._perHpUse > 0) needHP += Mathf.CeilToInt(main._hpFull * (skillToUse._perHpUse / 100f));           
            if (main._mp < needMP) return;
            if (main._hp < needHP) return;           
            if (!IsSkillInRange(skillToUse)) return;

            List<byte> bytes = new List<byte>();
            if (t._targetNow is EnemyCharacter)
            {
                EnemyCharacter enemyCharacter = t._targetNow.GetComponent<EnemyCharacter>();
                bytes.Add((byte)enemyCharacter._enemyData._indexEnemy);
                GameServer.gI().SendEffOther(skillToUse._Id, 0, (byte)enemyCharacter._enemyData._indexEnemy);

                skillToUse.lastTimeUseThisSkill = MSystem.currentTimeMillis() + (long)skillToUse._coolDown;
            }
            if (t._targetNow is CharacterPlayer)
            {
                CharacterPlayer characterPlayer = t._targetNow.GetComponent<CharacterPlayer>();
                bytes.Add((byte)characterPlayer._CharData._playerId);
                GameServer.gI().SendEffOther(skillToUse._Id, 1, characterPlayer._CharData._playerId);
              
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

