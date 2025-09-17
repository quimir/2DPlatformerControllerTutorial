using System;
using Characters.Player;
using Characters.Weapons.Core;
using Characters.Weapons.Data;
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

        public UnityEvent<WeaponData_SO,int> OnWeaponChanged;

        protected override void OnAwake()
        {
            base.OnAwake();
            if (!weapon_manager_data_)
            {
                return;
            }

            primary_weapon_ = primary_weapon_
                ? primary_weapon_
                : GameObject.FindWithTag("Player").transform.Find("PrimaryWeapon").gameObject;

            if (primary_weapon_)
            {
                primary_weapon_slot_ = primary_weapon_.GetComponent<WeaponGenerator>();
            }

            secondary_weapon_ = secondary_weapon_
                ? secondary_weapon_
                : GameObject.FindWithTag("Player").transform.Find("SecondaryWeapon").gameObject;

            if (secondary_weapon_)
            {
                secondary_weapon_slot_ = secondary_weapon_.GetComponent<WeaponGenerator>();
            }
        }

        private void Start()
        {
            if (weapon_manager_data_.PrimaryWeaponData!=null)
            {
                PrimaryWeaponData = weapon_manager_data_.PrimaryWeaponData;
                primary_weapon_slot_.GenerateWeapon(PrimaryWeaponData);
            }

            if (weapon_manager_data_.SecondaryWeaponData!=null)
            {
                SecondaryWeaponData = weapon_manager_data_.SecondaryWeaponData;
                secondary_weapon_slot_.GenerateWeapon(SecondaryWeaponData);
            }
        }

        public WeaponData_SO EquipWeapon(WeaponData_SO new_weapon_data, int slot_index)
        {
            WeaponData_SO old_weapon_data = null;

            if (slot_index==0)
            {
                old_weapon_data = PrimaryWeaponData;
                PrimaryWeaponData = new_weapon_data;
                primary_weapon_slot_.GenerateWeapon(PrimaryWeaponData);
                OnWeaponChanged?.Invoke(new_weapon_data,slot_index);
            }
            else if (slot_index==1)
            {
                old_weapon_data = SecondaryWeaponData;
                SecondaryWeaponData = new_weapon_data;
                secondary_weapon_slot_.GenerateWeapon(SecondaryWeaponData);
                OnWeaponChanged?.Invoke(new_weapon_data,slot_index);
            }

            return old_weapon_data;
        }

        public void DropWeapon(WeaponData_SO weapon_data, Vector3 position)
        {
            if (!weapon_data || !weapon_pickup_prefab_)
            {
                return;
            }
            
            GameObject dropped_weapon_obj=GameObjectInstanceManager.Instance.CreateGameObjectInstance(weapon_pickup_prefab_,position,Quaternion.identity);

            WeaponPickup pickup = dropped_weapon_obj.GetComponent<WeaponPickup>();

            if (pickup)
            {
                pickup.Initialize(weapon_data);
            }
            
            else
            {
                Debug.LogError("Weapon Pickup Prefab 没有挂载 WeaponPickup 脚本!", weapon_pickup_prefab_);
            }
        }
    }
}
