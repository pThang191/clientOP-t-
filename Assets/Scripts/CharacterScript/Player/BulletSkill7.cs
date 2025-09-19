using CharacterScript.Base;
using NUnit.Framework;
using System.Collections.Generic;
using UIScripts.SystemUI;
using UnityEngine;
namespace CharacterScript.Player
{
    public class BulletSkill7 : BulletBase
    {
        public bool isSend;
        public CharacterTarger _characterTarger;
        public override void Init(Character target, Vector3 direction, int damage, bool _isCrit)
        {
            base.Init(target, direction, damage, _isCrit);
        }

        public override void OnHit(Character target)
        {
            if (isSend)
            {
                List<byte> list = new List<byte>();
                foreach (var b in _characterTarger._mobDatas)
                {
                    list.Add((byte)b._indexEnemy);
                }
                GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, list);
                UIManager.Instance._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);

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

