using CharacterScript.Base;
using CharacterScript.Enemy;
using CharacterScript.Player;
using UnityEngine;

namespace CharacterScript.Base {
    public abstract class BulletBase : MonoBehaviour
    {
        /// <summary>
        /// Tốc độ di chuyển của đối tượng.
        /// </summary>
        public float Speed;

        /// <summary>
        /// Sát thương gây ra khi va chạm.
        /// </summary>
        public int Damage;

        /// <summary>
        /// Đánh dấu đây là đòn chí mạng hay không.
        /// </summary>
        public bool isCrit;

        /// <summary>
        /// Thời gian tồn tại của đối tượng (tính từ lúc được kích hoạt).
        /// </summary>
        public float LifeTime;

        /// <summary>
        /// Bán kính va chạm (để kiểm tra va chạm với mục tiêu).
        /// </summary>
        public float HitRadius = 0.5f;

        /// <summary>
        /// Hướng di chuyển của đối tượng.
        /// </summary>
        protected Vector3 Direction;

        /// <summary>
        /// Bộ đếm thời gian nội bộ để kiểm soát thời gian sống.
        /// </summary>
        private float _timer;

        /// <summary>
        /// Mục tiêu hiện tại của đòn tấn công.
        /// </summary>
        public Character Target { get; private set; }

        /// <summary>
        /// Đánh dấu đòn tấn công có đang hoạt động hay không.
        /// </summary>
        public bool IsActive { get; private set; }


        /// <summary>
        /// Khởi tạo thông tin ban đầu cho đạn/phép/hiệu ứng tấn công.
        /// </summary>
        /// <param name="target">Mục tiêu mà đòn tấn công đang hướng tới.</param>
        /// <param name="direction">Hướng bay của đòn tấn công (sẽ được chuẩn hóa).</param>
        /// <param name="damage">Sát thương gây ra khi va chạm.</param>
        /// <param name="_isCrit">Đòn đánh có phải là chí mạng không.</param>
        /// <remarks>
        /// - Đặt hướng bay và sát thương.
        /// - Reset timer về 0 để bắt đầu tính thời gian tồn tại.
        /// - Gán trạng thái <c>IsActive = true</c>.
        /// - Đăng ký đối tượng này với <see cref="BulletManager"/> để quản lý.
        /// </remarks>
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


        /// <summary>
        /// Cập nhật vị trí, hướng bay và thời gian sống của đạn mỗi frame.
        /// </summary>
        /// <param name="deltaTime">Thời gian trôi qua giữa các frame (thường là <c>Time.deltaTime</c>).</param>
        /// <remarks>
        /// - Nếu <see cref="Target"/> còn sống và hoạt động:
        ///     - Cập nhật hướng bay dần về phía mục tiêu bằng <see cref="Vector3.Lerp"/>.
        ///     - Cập nhật góc xoay của đạn để khớp với hướng bay.
        /// - Cập nhật vị trí di chuyển theo hướng và tốc độ.
        /// - Tăng thời gian tồn tại của đạn.
        /// - Nếu thời gian tồn tại vượt quá <see cref="LifeTime"/> thì <see cref="Deactivate"/>.
        /// - Gọi <see cref="CheckHitTarget"/> để kiểm tra va chạm.
        /// </remarks>
        public virtual void UpdateBullet(float deltaTime)
        {
            if (!IsActive) return;

            // Nếu mục tiêu còn sống, cập nhật hướng bay "homing"
            if (Target != null && Target.gameObject.activeInHierarchy)
            {
                Vector3 vector3 = new Vector3(Target.transform.position.x, Target.transform.position.y + 0.5f, Target.transform.position.z);
                Vector3 targetDir = (vector3 - transform.position).normalized;

                Direction = Vector3.Lerp(Direction, targetDir, 0.2f); // làm mượt hướng bay
                float angle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle)); // quay đạn theo hướng
            }

            // Di chuyển đạn
            transform.position += Direction * Speed * deltaTime;

            // Tăng thời gian tồn tại
            _timer += deltaTime;

            // Hết thời gian sống
            if (_timer >= LifeTime)
            {
                Deactivate();
                return;
            }

            // Kiểm tra va chạm với mục tiêu
            CheckHitTarget();
        }



        /// <summary>
        /// Kiểm tra xem đạn đã chạm tới mục tiêu hay chưa.
        /// Nếu va chạm xảy ra trong phạm vi <see cref="HitRadius"/>, gọi <see cref="OnHit(Character)"/>.
        /// </summary>
        /// <remarks>
        /// - Tính khoảng cách tuyệt đối theo trục X và Y giữa đạn và mục tiêu.
        /// - Nếu nhỏ hơn hoặc bằng <c>HitRadius</c> → xử lý va chạm.
        /// - Nếu <see cref="Target"/> là null → hủy đạn.
        /// </remarks>
        protected virtual void CheckHitTarget()
        {
            if (Target == null)
            {
                Deactivate();
            }

            if (Target is MonoBehaviour targetMono)
            {
                float num1 = Mathf.Abs(transform.position.x - targetMono.transform.position.x);
                float num2 = Mathf.Abs(transform.position.y - targetMono.transform.position.y);

                if (num1 <= HitRadius && num2 <= HitRadius)
                {
                    OnHit(Target);
                }
            }
        }


        /// <summary>
        /// Xử lý khi đạn va chạm với mục tiêu.
        /// </summary>
        /// <param name="target">Mục tiêu bị trúng đạn.</param>
        /// <remarks>
        /// - Nếu mục tiêu là người chơi (<see cref="CharacterPlayer"/>) thì gây sát thương.
        /// - Gọi hiệu ứng va chạm qua <see cref="HitEffect"/> (nếu có).
        /// - Hủy kích hoạt đạn bằng <see cref="Deactivate"/>.
        /// </remarks>
        public virtual void OnHit(Character target)
        {
            if (target is CharacterPlayer player)
            {
                player.TakeDamage(Damage, isCrit);
            }

            HitEffect(target);
            Deactivate();
        }


        protected virtual void HitEffect(Character target)
        {
            // Add VFX here
        }

        /// <summary>
        /// Hủy kích hoạt đạn hiện tại và trả nó về object pool.
        /// </summary>
        /// <remarks>
        /// - Đặt trạng thái <see cref="IsActive"/> về false.
        /// - Xóa mục tiêu hiện tại (<see cref="Target"/>).
        /// - Gọi <c>PoolingContronller.Despawn</c> để trả game object về pool.
        /// - Gỡ bỏ đạn khỏi hệ thống quản lý trong <see cref="BulletManager"/>.
        /// </remarks>
        protected virtual void Deactivate()
        {
            IsActive = false;
            Target = null;

            PoolingContronller.Instance.Despawn(gameObject);
            BulletManager.Instance.UnregisterBullet(this);
        }

    }

}


