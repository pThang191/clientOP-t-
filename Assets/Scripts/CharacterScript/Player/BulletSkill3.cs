using UnityEngine;
using UIScripts.SystemUI;
using CharacterScript.Base;
namespace CharacterScript.Player
{
    public class BulletSkill3 : BulletBase
    {
        public bool isSend;
        public CharacterTarger _characterTarger;
        public override void Init(Character target, Vector3 direction, int damage, bool _isCrit)
        {
            base.Init(target, direction, damage, _isCrit);
            isSend=false;
        }

        public override void OnHit(Character target)
        {
            if (isSend)
            {
                GameServer.gI().SendEffOther((short)_characterTarger._idSkill, 0, _characterTarger._mobDatas[0]._indexEnemy, 1);

            }        
            Deactivate();
        }

        public override void UpdateBullet(float deltaTime)
        {
            base.UpdateBullet(deltaTime);
        }

        protected override void CheckHitTarget()
        {
            base.CheckHitTarget();
        }

        protected override void Deactivate()
        {
            base.Deactivate();
        }

        protected override void HitEffect(Character target)
        {
            base.HitEffect(target);
        }
    }
}

