using System;
using Characters.Weapons.ProjectileWeapon;
using UnityEngine;

namespace Characters.Player
{
    public class PlayerPickupController : MonoBehaviour
    {
        [Header("拾取设置")]
        [SerializeField] private float pickupRadius = 2f;
        [SerializeField] private LayerMask pickupLayer;
        [SerializeField] private float pickupCheckInterval = 0.1f;

        // 预分配数组以避免每帧都产生GC
        private readonly Collider2D[] collidersInRange = new Collider2D[15]; 
        private float timer;
        
        private PlayerAmmoManager ammoManager;

        private void Awake()
        {
            ammoManager=GetComponent<PlayerAmmoManager>();
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= pickupCheckInterval)
            {
                timer = 0f;
                TryPickupProjectiles();
            }
        }
        
        private void TryPickupProjectiles()
        {
            // 核心改动：使用 OverlapCircleAll 来检测范围内的所有物体
            int count = Physics2D.OverlapCircleNonAlloc(transform.position, pickupRadius, collidersInRange, pickupLayer);

            if (count == 0) return;

            for (int i = 0; i < count; i++)
            {
                if (collidersInRange[i].TryGetComponent<Projectile>(out var projectile))
                {
                    // 检查是否可被拾取，并且拥有者是自己
                    if (projectile.CanBePickedUp && projectile.Owner == this.gameObject.transform.root.gameObject)
                    {
                        ammoManager.AddAmmo(projectile.AmmoType, projectile.AmmoToReload);

                        // 通知飞行物它已被回收
                        projectile.OnPickup();
                    }
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRadius);
        }
    }
}
