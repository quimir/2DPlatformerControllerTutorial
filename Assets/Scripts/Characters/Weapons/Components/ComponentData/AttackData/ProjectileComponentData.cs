using System;
using Audio.Data;
using Characters.Weapons.Components.ComponentData.ComponentBaseData;
using Characters.Weapons.Data;
using Characters.Weapons.ProjectileWeapon;
using Characters.Weapons.ProjectileWeapon.Data;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.AttackData
{
    [Serializable]
    public class ProjectileComponentData : WeaponComponentBaseData
    {
        [Header("核心设置")] [Tooltip("要生成的飞行物预制件。该预制件上必须挂载 Projectile 脚本和配置好的 ProjectileData")]
        public GameObject ProjectilePrefab;

        [Tooltip("飞行物数据")] public BaseProjectileData_SO ProjectileData;

        [Tooltip("飞行物数据源")] public AmmoType_SO AmmoTypeData;
        
        [Tooltip("飞行物攻击源数据")] public EffectPayload_SO EffectPayload;
        
        [Header("基础设定")]
        [Tooltip("由武器提供的基础飞行速度")] public float InitialSpeed = 20f;
        [Tooltip("弹药数量, -1 代表无限")] public int AmmoCount = 10;
        [Tooltip("弹药缺失/没有时音效")] public AudioClipData NoAmmoSound;

        [Header("连发设定")] [Tooltip("当前武器是否允许连发")]
        public bool CanChainFire = false;

        [Tooltip("连发数量")] public int ChainFireCount = 1;
        
        [Tooltip("每次连发之间的延迟时间(s)")]
        public float ChainFireDelay = 0.1f;

        [Header("充能奖励 (可选)")] [Tooltip("是否允许充能来增加初始速度")]
        public bool EnableCharging = false;

        [Tooltip("每按住一秒所增加的额外速度")] public float ChargeSpeedBonusPerSecond = 5f;
        [Tooltip("通过充能可获得的最大额外速度")] public float MaxChargeSpeedBonus = 15f;

        [Header("散射")] [Tooltip("射击的扩散角度。0代表完美精度。值越大，弹道越分散")] [Range(0f, 45f)]
        public float SpreadAngle = 0f;

        [Header("回收设置")] [Tooltip("飞行物是否能被玩家回收")]
        public bool CanBePickedUp = true;

        [Tooltip("回收时返还的弹药数量")] public int AmmoToReload = 1;
        [Tooltip("发射后，飞行物变得可被回收前的延迟时间")] public float PickupDelay = 0.5f;

        [Tooltip("可被回收的飞行物所在的物理层")] public LayerMask PickupLayer;
    }
}