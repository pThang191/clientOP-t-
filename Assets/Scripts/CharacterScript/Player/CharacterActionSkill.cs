using Data;
using System.Collections.Generic;
using UIScripts.SystemUI;
using UnityEngine;
namespace CharacterScript.Player
{
    public class CharacterActionSkill : MonoBehaviour
    {
        [SerializeField] private CharacterPlayer player;
        public void Attack(CharacterTarger characterTarger)
        {
            if (characterTarger == null) return;
            if (characterTarger._charid == player._CharData._playerId)
            {

            }
        }

        public void ActionSkill(int id)
        {
            if (player._isBoss)
            {
                ActionSkillBoss(id);
            }
            else
            {
                ActionSkillPlayer(id);
            }
        }
        private void ActionSkillPlayer(int id)
        {
            switch (id)
            {
                case 13001:
                   
                    break;
                case 13002:
                    player._Animation._isSkill = false;
                    break;
            }
        }
        private void ActionSkillBoss(int id)
        {

        }
    }
    public class CharacterTarger
    {
        public int _charid;
        public int _idSkill;
        public int _skillid;
        public List<MobData> _mobDatas;
        public List<CharData> _charDatas;
    }
}


