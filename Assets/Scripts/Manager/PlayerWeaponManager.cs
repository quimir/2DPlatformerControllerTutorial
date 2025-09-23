using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Core;
using Characters.Weapons.Data;
using DG.Tweening;
using ExTools;
using Scenes.InteractiveObject;
using UnityEngine;
using UnityEngine.Events;

namespace Manager
{
    public class PlayerWeaponManager : SingletonMonoBehaviour<PlayerWeaponManager>
    {
        [Header("武器槽")] [SerializeField] private GameObject primary_weapon_;
        [SerializeField] private GameObject secondary_weapon_;

        [Header("初始武器")] [SerializeField] private WeaponManagerData_SO weapon_manager_data_;

        [Header("武器掉落预制体")] [SerializeField] private GameObject weapon_pickup_prefab_;

        public WeaponData_SO PrimaryWeaponData { get; private set; }
        public WeaponData_SO SecondaryWeaponData { get; private set; }

        private WeaponGenerator primary_weapon_slot_;
        private WeaponGenerator secondary_weapon_slot_;

        public UnityEvent<WeaponData_SO, int> OnWeaponChanged;

        [SerializeField] [Tooltip("玩家本体")] private GameObject player_object_;

        [SerializeReference] [HideInInspector]
        private Dictionary<WeaponData_SO, float> weapon_cooldowns_ = new();

        private WeaponBase primary_weapon_instance_;
        private WeaponBase secondary_weapon_instance_;

        [Header("掉落动画参数")] [SerializeField] [Tooltip("卡片下落的总时间")]
        private float drop_total_duration_ = 0.8f;

        [SerializeField] [Tooltip("卡片弹跳的高度")] private float drop_bounce_height_ = 0.5f;
        [SerializeField] [Tooltip("卡片弹跳次数")] private int drop_bounce_count_ = 1;
        
        [Header("掉落物理检测")]
        [SerializeField][Tooltip("用于检测地面的层级")] private LayerMask ground_layer_;
        [SerializeField][Tooltip("射线检测的最大距离")] private float ground_check_distance_ = 10f;

        protected override void OnAwake()
        {
            base.OnAwake();
            if (!weapon_manager_data_) return;

            primary_weapon_ = primary_weapon_
                ? primary_weapon_
                : GameObject.FindWithTag("Player").transform.Find("PrimaryWeapon").gameObject;

            if (primary_weapon_)
            {
                primary_weapon_slot_ = primary_weapon_.GetComponent<WeaponGenerator>();
                primary_weapon_instance_ = primary_weapon_.GetComponent<WeaponBase>();
            }

            secondary_weapon_ = secondary_weapon_
                ? secondary_weapon_
                : GameObject.FindWithTag("Player").transform.Find("SecondaryWeapon").gameObject;

            if (secondary_weapon_)
            {
                secondary_weapon_slot_ = secondary_weapon_.GetComponent<WeaponGenerator>();
                secondary_weapon_instance_ = secondary_weapon_.GetComponent<WeaponBase>();
            }

            if (!player_object_) player_object_ = GameObject.FindGameObjectWithTag("Player");
        }

        private void Start()
        {
            if (weapon_manager_data_.PrimaryWeaponData != null)
            {
                PrimaryWeaponData = weapon_manager_data_.PrimaryWeaponData;
                primary_weapon_slot_.GenerateWeapon(PrimaryWeaponData);
            }

            if (weapon_manager_data_.SecondaryWeaponData != null)
            {
                SecondaryWeaponData = weapon_manager_data_.SecondaryWeaponData;
                secondary_weapon_slot_.GenerateWeapon(SecondaryWeaponData);
            }
        }

        private void Update()
        {
            if (weapon_cooldowns_.Count == 0) return;

            foreach (var weapon_data in weapon_cooldowns_.Keys.ToList())
            {
                weapon_cooldowns_[weapon_data] -= Time.deltaTime;
                if (weapon_cooldowns_[weapon_data] <= 0) weapon_cooldowns_.Remove(weapon_data);
            }
        }

        /// <summary>
        /// Equips a new weapon to the specified weapon slot, replacing the existing weapon if present.
        /// </summary>
        /// <param name="new_weapon_data">The weapon data for the new weapon that will be equipped.</param>
        /// <param name="slot_index">The index of the weapon slot where the new weapon will be equipped. Typically, 0 for primary and 1 for secondary.</param>
        /// <returns>The weapon data of the old weapon that was replaced, or null if no weapon was previously equipped.</returns>
        public WeaponData_SO EquipWeapon(WeaponData_SO new_weapon_data, int slot_index)
        {
            WeaponData_SO old_weapon_data = null;
            WeaponBase new_weapon_instance = null;

            if (slot_index == 0)
            {
                if (primary_weapon_instance_ && primary_weapon_instance_.IsOnCooldown)
                    weapon_cooldowns_[PrimaryWeaponData] = primary_weapon_instance_.RemainingCooldown;

                old_weapon_data = PrimaryWeaponData;
                PrimaryWeaponData = new_weapon_data;
                new_weapon_instance = primary_weapon_slot_.GenerateWeapon(PrimaryWeaponData);
                primary_weapon_instance_ = new_weapon_instance;
            }
            else if (slot_index == 1)
            {
                if (secondary_weapon_instance_ && secondary_weapon_instance_.IsOnCooldown)
                    weapon_cooldowns_[SecondaryWeaponData] = secondary_weapon_instance_.RemainingCooldown;

                old_weapon_data = SecondaryWeaponData;
                SecondaryWeaponData = new_weapon_data;
                new_weapon_instance = secondary_weapon_slot_.GenerateWeapon(SecondaryWeaponData);
                secondary_weapon_instance_ = new_weapon_instance;
            }

            if (new_weapon_data && new_weapon_instance)
            {
                if (weapon_cooldowns_.TryGetValue(new_weapon_data, out var remainingCooldown))
                {
                    new_weapon_instance.ApplyExistingCooldown(remainingCooldown);
                    weapon_cooldowns_.Remove(new_weapon_data);
                }
                else
                {
                    new_weapon_instance.ResetCooldown();
                }
            }

            OnWeaponChanged?.Invoke(new_weapon_data, slot_index);
            return old_weapon_data;
        }

        public void DropWeapon(WeaponData_SO weapon_data)
        {
            if (!weapon_data || !weapon_pickup_prefab_) return;
            
            Vector2 spawn_center = player_object_.transform.position;
            Vector2 start_position = spawn_center + new Vector2(0, 1.2f);

            RaycastHit2D hit = Physics2D.Raycast(start_position, Vector2.down, ground_check_distance_, ground_layer_);

            var ground_hit_point = hit.collider ? hit.point : spawn_center;
            
            var dropped_weapon_obj = GameObjectInstanceManager.Instance.CreateGameObjectInstance(
                weapon_pickup_prefab_, 
                start_position, // 动画从起始点开始
                Quaternion.identity);
            
            if (!dropped_weapon_obj) return;

            DOTween.Kill(dropped_weapon_obj.transform);

            var pickup = dropped_weapon_obj.GetComponent<WeaponPickup>();
            var col2d = dropped_weapon_obj.GetComponent<BoxCollider2D>();

            if (pickup)
            {
                pickup.Initialize(weapon_data);
            }
            else
            {
                Debug.LogError("Weapon Pickup Prefab 没有挂载 WeaponPickup 脚本!", weapon_pickup_prefab_);
                GameObjectInstanceManager.Instance.ReturnGameObjectInstance(weapon_pickup_prefab_,dropped_weapon_obj);
                return;
            }
            
            Vector2 final_drop_position = ground_hit_point;
            if (hit.collider && col2d)
            {
                var weapon_transform = dropped_weapon_obj.transform;
        
                // 1. 计算缩放后的碰撞体半高和偏移
                float scaled_half_height = (col2d.size.y / 2) * weapon_transform.localScale.y;
                float scaled_offset_y = col2d.offset.y * weapon_transform.localScale.y;
        
                // 2. 最终目标Y = 地面接触点 + 缩放后的半高 - 缩放后的偏移
                final_drop_position.y = ground_hit_point.y + scaled_half_height - scaled_offset_y;
            }
            
            if (col2d) col2d.enabled = false;

            // 添加一点随机性
            var random_duration = drop_total_duration_ * Random.Range(0.9f, 1.1f);
            var random_height = drop_bounce_height_ * Random.Range(0.8f, 1.2f);
            var random_offset = new Vector2(Random.Range(-0.2f, 0.2f), 0);
            var final_pos_with_random = final_drop_position + random_offset;
            
            dropped_weapon_obj.transform.DOJump(
                    final_pos_with_random, random_height,
                    drop_bounce_count_,
                    random_duration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    DOVirtual.DelayedCall(0.2f, () =>
                    {
                        if (col2d) col2d.enabled = true;
                    });
                });

            // 生成一个旋转动画
            dropped_weapon_obj.transform
                .DORotate(new Vector3(0, 0, 360), drop_total_duration_, RotateMode.FastBeyond360)
                .SetEase(Ease.Linear);
        }
    }
}