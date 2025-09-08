using CharacterScript.Base;
using UnityEngine;

public class StraightBullet : BulletBase
{
    public override void Init(Character target, Vector3 direction, int damage, bool _isCrit)
    {
        base.Init(target, direction, damage, _isCrit);
    }

    public override void OnHit(Character target)
    {
        base.OnHit(target);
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
