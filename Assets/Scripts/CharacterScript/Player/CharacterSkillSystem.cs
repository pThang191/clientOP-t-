using CharacterScript.Enemy;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace CharacterScript.Player
{
    public class CharacterSkillSystem : MonoBehaviour
    {
        #region
        [Header("Component")]
        [ShowInInspector]
        private CharacterPlayer _characterPlayer;
        public int idskill;
        public List<sbyte> idskill1;
        #endregion
        private void Update()
        {
           
        }
        [Button]
        public void SendSkill(List<byte> idskill)
        {
            GameServer.gI().SendSkillStack(idskill1);

        }
        [Button]
        public void UseSkill(int idSkill)
        {
            var skillToUse = GameData.Instance._DataMain._Skills.Find(s => s._Id == idSkill);
            if (skillToUse == null|| TargetController.Instance._targetNow == null) return;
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
            if(TargetController.Instance._targetNow is EnemyCharacter)
            {
                bytes.Add((byte)TargetController.Instance._targetNow.GetComponent<EnemyCharacter>()._enemyData._indexEnemy);
                if (skillToUse._Id is 4 or 5 or 6)
                {
                    GameServer.gI().SendEffOther(skillToUse._Id, 0, (byte)TargetController.Instance._targetNow.GetComponent<EnemyCharacter>()._enemyData._indexEnemy);
                }
                else
                {
                    GameServer.gI().AttackEnemy(skillToUse._Id, bytes);
                }
            }
            if (TargetController.Instance._targetNow is CharacterPlayer)
            {
                bytes.Add((byte)TargetController.Instance._targetNow.GetComponent<CharacterPlayer>()._CharData._playerId);
                if (skillToUse._Id is 11 or 14)
                {
                    GameServer.gI().SendEffOther(skillToUse._Id, 0, (byte)TargetController.Instance._targetNow.GetComponent<EnemyCharacter>()._enemyData._indexEnemy);
                }
                else
                {
                    GameServer.gI().AttackPlayer(skillToUse._Id, bytes);
                }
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

