using CharacterScript.Enemy;
using CharacterScript.NPC;
using System.Linq;
using UnityEngine;
namespace CharacterScript.Player
{
    public class CharacterAuto : MonoBehaviour
    {

        public Vector3 target;

        private Vector2 currentDirection;
        public CharacterPlayer player;
        public CharacterMovement characterMovement=>player._Movment;
        InputController inputController => InputController.Instance;
        TargetController targetController => TargetController.Instance;
        public void DoUpdate()
        {
            if(player._Animation._isSkill)return;
            if (inputController.isAuto && player._isMain)
            {
                if (inputController.GetMove() !=6) { inputController.isAuto = false; inputController.isAttack = false; inputController.isDoubleEnter = false; return; }
                float distance = 0;
                if (inputController.isAttack)
                {
                    if (targetController._targetNow != null)
                    {
                        target = targetController._targetNow.transform.position;
                        distance = GetdistanceSkill();
                    }
                    else
                    {
                        if (targetController._target2 != null)
                        {
                            target = targetController._target2.transform.position;
                            distance = GetdistanceSkill();
                        }
                        else
                        {
                            inputController.isAuto = false;
                            inputController.isAttack = false;
                            inputController.isDoubleEnter = false;
                        }
                       
                    }
                    
                }
                else
                {
                    distance = 0.5f;
                    target = inputController.clickPosition;
                }
              
                if (Vector2.Distance(player.transform.position, target) > distance)
                {
                    if (target.x < player.transform.position.x)
                    {
                        player._Movment.HandleDirection(-1);
                    }
                    else
                    {
                        player._Movment.HandleDirection(1);
                    }
                    if (player._Animation._currentStatus != PlayerAnimationState.PlayerRun.ToString())
                    {
                        player._Animation.PlayAnimation(PlayerAnimationState.PlayerRun,true);
                    }
                   
                    player.transform.position = Vector2.MoveTowards(player.transform.position, target, player._CharData._Speed * Time.deltaTime);
                }
                else
                {
                    player._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle,true);
                    if (inputController.isAttack)
                    {     
                        if(targetController._targetNow is null)
                        {
                            if (targetController._target2 != null)
                            {
                                targetController.TarGetNow(targetController._target2);
                            }
                        }
                        if (targetController._targetNow != null)
                        {
                            if (targetController._targetNow is NpcCharacter)
                            {
                                NpcCharacter npcCharacter = TargetController.Instance._targetNow as NpcCharacter;
                                npcCharacter.Selectobject();
                                inputController.isAuto = false;
                                inputController.isAttack = false;
                            }
                            if (targetController._targetNow is EnemyCharacter)
                            {
                                EnemyCharacter enemyCharacter = targetController._targetNow as EnemyCharacter;
                                enemyCharacter.Selectobject();
                                return;
                            }
                        }
                       
                    }
                   inputController.isAuto=false;
                  inputController.isAttack = false;
                  inputController.isDoubleEnter = false;
                }
                if (!characterMovement.IsGroundedDown() || !characterMovement.IsGroundedLeft() || !characterMovement.IsGroundedRight() || !characterMovement.IsGroundedUp())
                {
                    //InputController.Instance.isAuto = false;
                    //InputController.Instance.isAttack = false;
                }
            }
           
        }
        public float GetdistanceSkill()
        {

            Skill skill = GameData.Instance._DataMain._Skills.FirstOrDefault(x => x._Id == GameController.Instance._mainCharacter._SkillSystem.idskill);
            return skill._dx-0.1f;
        }


    }

}
