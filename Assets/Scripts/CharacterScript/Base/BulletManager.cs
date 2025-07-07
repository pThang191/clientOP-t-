using CharacterScript.Base;
using System.Collections.Generic;
using UnityEngine;
namespace CharacterScript.Base
{
    public class BulletManager : MonoBehaviour
    {
        public static BulletManager Instance { get; private set; }

        private List<BulletBase> activeBullets = new List<BulletBase>();

        private void Awake()
        {
            Instance = this;
        }

        public void RegisterBullet(BulletBase bullet)
        {
            activeBullets.Add(bullet);
        }

        public void UnregisterBullet(BulletBase bullet)
        {
            activeBullets.Remove(bullet);
        }

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            for (int i = activeBullets.Count - 1; i >= 0; i--)
            {
                activeBullets[i].UpdateBullet(deltaTime);
            }
        }
    }
}

