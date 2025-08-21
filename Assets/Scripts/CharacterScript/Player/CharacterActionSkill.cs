using CharacterScript.Base;
using CharacterScript.Enemy;
using Data;
using DG.Tweening;
using System.Collections.Generic;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
namespace CharacterScript.Player
{
    public class CharacterActionSkill : MonoBehaviour
    {
        [SerializeField] private CharacterPlayer player;
        public Character _character;
        public int typeTarget;
        public CharacterTarger _characterTarger;
        public List<byte> _bytes=new List<byte>();   
        public Vector2 _position;
        Tween moveTween;
        private void TargetMob()
        {
            if (_character != null)
            {
                float x = player.GetposX();
                float y = _character.GetposX();
                Debug.Log("vaooo aaaa:"+x+"___"+y);
                if (x>y)
                {
                    player._Movment.HandleDirection(-1);
                }
                else
                {
                    player._Movment.HandleDirection(1);
                }
            }
        }
        public void Attack(CharacterTarger characterTarger)
        {
            _characterTarger=null;
            _character=null;
            if (characterTarger == null) return;
            if (characterTarger._charid == player._CharData._playerId)
            {
                _characterTarger= characterTarger;
                List<byte> bytes = new List<byte>();
                if (characterTarger._mobDatas != null)
                {
                    for (int i = 0; i < characterTarger._mobDatas.Count; i++)
                    {
                        bytes.Add((byte)characterTarger._mobDatas[i]._indexEnemy);
                    }
                    _character = GameController.Instance.FindEnemyInMap(characterTarger._mobDatas[0]._indexEnemy);
                }
              
                _bytes= bytes;            
                switch (characterTarger._idSkill)
                {
                    case 13:
                       
                        if (_character != null)
                        {
                            player._Animation.SetPlaySkill(characterTarger._idSkill, characterTarger.countp);
                            if (player._isMain)
                            {
                                GameServer.gI().AttackEnemy(
                                (short)characterTarger._idSkill, bytes);
                                UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                            }

                        }

                        break;
                    case 14:
                       
                        if (_character != null)
                        {
                            TargetMob();
                            _position= new Vector2(player.GetposX(), player.GetposY());
                            player.transform.position = new Vector2(_character.GetposX(), _character.GetposY() + 1f);
                            player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                            GameServer.gI().AttackEnemy((short)characterTarger._idSkill, bytes);
                            UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case 15:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain)
                        {
                            
                            UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case  16:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain) { 
                            GameServer.gI().AttackEnemy((short)characterTarger._idSkill, bytes);
                            UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case 17:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        break;
                    case 18:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain)
                        {                          
                            UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                }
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
        private async void ActionSkillPlayer(int id)
        {
            switch (id)
            {
                case 13001  or 15001 or 16001 or 17001:
                    TargetMob();
                    break;
                case 14002:
                    player._Animation.PlayAnimation(PlayerAnimationState.PlayerFall);
                    moveTween = player.transform.DOMove(_position, 0.2f)
                                .SetEase(Ease.Linear);
                    await UIDelaySystem.WaitUntil(
                    () => ((Vector2)player.transform.position - _position).sqrMagnitude <= 0.01f * 0.01f, 
                    () => { player._Animation._isSkill = false; },this);

                    break;
                case 13002 or 15003 or 16002 or 17004 or 18001:                 
                    player._Animation._isSkill = false;
                    break;
                case 15002:
                    if (player._isMain) GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                    break;
                case 17002:
                    player._Animation.SetPlaySkill(_characterTarger._idSkill, 2);                  
                    if (_character != null)
                    {
                        player.transform.position = new Vector2(_character.GetposX(), _character.GetposY() + 2f);
                        
                    }
                    break;
                case 17003:                   
                    if (_character != null)
                    {
                        player.transform.position = new Vector2(_character.GetposX(), _character.GetposY());
                        player._Animation.SetPlaySkill(_characterTarger._idSkill, 3);
                        if (player._isMain) {
                            GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                            UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                        
                    }                  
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
        public int countp;
    }
}


