using CharacterScript.Base;
using CharacterScript.Enemy;
using CharacterScript.Player;
using UnityEngine;

namespace CharacterScript.Base {
    public abstract class BulletBase : MonoBehaviour
    {
        public float Speed;
        public int Damage;
        public bool isCrit;
        public float LifeTime;
        public float HitRadius = 0.5f;

        protected Vector3 Direction;
        private float _timer;

        public Character Target { get; private set; }
        public bool IsActive { get; private set; }

        public virtual void Init(Character target, Vector3 direction, int damage, bool _isCrit)
        {
            Target = target;
            Direction = direction.normalized;
            Damage = damage;
            _timer = 0f;
            IsActive = true;
            isCrit = _isCrit;          
            BulletManager.Instance.RegisterBullet(this);
        }

        public virtual void UpdateBullet(float deltaTime)
        {
            if (!IsActive) return;

            if (Target != null && Target.gameObject.activeInHierarchy)
            {
                Vector3 vector3 = new Vector3(Target.transform.position.x, Target.transform.position.y + 0.5f, Target.transform.position.z);
                Vector3 targetDir = (vector3 - transform.position).normalized;
                Direction = Vector3.Lerp(Direction, targetDir, 0.2f);
                float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            }

            transform.position += Direction * Speed * deltaTime;
            _timer += deltaTime;

            if (_timer >= LifeTime)
            {
                Deactivate();
                return;
            }

            CheckHitTarget();
        }


        protected virtual void CheckHitTarget()
        {
            if (Target == null)
            {
                Deactivate();
            }

            if (Target is MonoBehaviour targetMono)
            {
                float num1 = (float)Mathf.Abs(transform.position.x - targetMono.transform.position.x);
                float num2 = (float)Mathf.Abs(transform.position.y - targetMono.transform.position.y);               
                if (num1 <= HitRadius&& num2<+HitRadius)
                {
                    OnHit(Target);
                }
            }
        }

        public virtual void OnHit(Character target)
        {
            if(target is CharacterPlayer)
            {
                CharacterPlayer player = (CharacterPlayer)target;
                if (player != null)
                {
                    player.TakeDamage(Damage,isCrit);
                }
            }
            HitEffect(target);
            Deactivate();
        }

        protected virtual void HitEffect(Character target)
        {
            // Add VFX here
        }

        protected virtual  void Deactivate()
        {
            IsActive = false;
            Target=null;
            PoolingContronller.Instance.Despawn(gameObject);
            BulletManager.Instance.UnregisterBullet(this);
        }
    }

}


