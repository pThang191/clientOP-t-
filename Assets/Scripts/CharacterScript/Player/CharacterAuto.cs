using CharacterScript.Enemy;
using CharacterScript.NPC;
using UnityEngine;
namespace CharacterScript.Player
{
    public class CharacterAuto : MonoBehaviour
    {

        public Vector3 target;

        private Vector2 currentDirection;
        public CharacterPlayer player;
        public CharacterMovement characterMovement=>player._Movment;
        void Update()
        {
            if (InputController.Instance.isAuto && player._isMain)
            {


                if (InputController.Instance.isAttack)
                {
                    target = TargetController.Instance._targetNow.transform.position;
                }
                else
                {
                    target = InputController.Instance.clickPosition;
                }
                if (Vector2.Distance(player.transform.position, target) > 0.01f)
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
                    player._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle);
                    if (InputController.Instance.isAttack)
                    {
                        Debug.Log("Chay vao npc");
                        if (TargetController.Instance._targetNow is NpcCharacter  )
                        {
                           NpcCharacter npcCharacter= TargetController.Instance._targetNow as NpcCharacter;
                            npcCharacter.Selectobject();
                          
                        }
                        if(TargetController.Instance._targetNow is EnemyCharacter)
                        {
                            EnemyCharacter enemyCharacter= TargetController .Instance._targetNow as EnemyCharacter;
                            enemyCharacter.Selectobject();
                        }
                    }
                   InputController.Instance.isAuto=false;
                   InputController.Instance.isAttack = false;
                }
                if (!characterMovement.IsGroundedDown() || !characterMovement.IsGroundedLeft() || !characterMovement.IsGroundedRight() || !characterMovement.IsGroundedUp())
                {
                    //InputController.Instance.isAuto = false;
                    //InputController.Instance.isAttack = false;
                }
            }
           
        }


    }

}
