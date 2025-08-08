using CharacterScript.Base;
using System.Collections.Generic;
using UnityEngine;
namespace CharacterScript.Base
{
    /// <summary>
    /// Quản lý các đạn đang hoạt động trong scene.
    /// Duy trì danh sách các đạn, cập nhật chúng mỗi frame và hỗ trợ đăng ký/hủy đăng ký.
    /// </summary>
    public class BulletManager : MonoBehaviour
    {
        /// <summary>
        /// Singleton toàn cục của BulletManager.
        /// </summary>
        public static BulletManager Instance { get; private set; }

        /// <summary>
        /// Danh sách các đạn đang hoạt động (đã được khởi tạo và chưa bị hủy).
        /// </summary>
        private List<BulletBase> activeBullets = new List<BulletBase>();

        /// <summary>
        /// Khởi tạo singleton và đảm bảo <c>Instance</c> trỏ về đối tượng hiện tại.
        /// </summary>
        private void Awake()
        {
            Instance = this;
        }

        /// <summary>
        /// Đăng ký một đạn mới vào danh sách quản lý.
        /// </summary>
        /// <param name="bullet">Đối tượng đạn cần quản lý.</param>
        public void RegisterBullet(BulletBase bullet)
        {
            activeBullets.Add(bullet);
        }

        /// <summary>
        /// Hủy đăng ký một đạn ra khỏi danh sách quản lý.
        /// </summary>
        /// <param name="bullet">Đối tượng đạn cần gỡ bỏ.</param>
        public void UnregisterBullet(BulletBase bullet)
        {
            activeBullets.Remove(bullet);
        }

        /// <summary>
        /// Cập nhật tất cả các đạn đã đăng ký mỗi frame.
        /// </summary>
        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;

            // Lặp ngược để an toàn khi có đạn tự hủy trong quá trình update
            for (int i = activeBullets.Count - 1; i >= 0; i--)
            {
                activeBullets[i].UpdateBullet(deltaTime);
            }
        }
    }

}

