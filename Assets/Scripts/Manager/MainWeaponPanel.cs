using System;
using Characters.Particle;
using Characters.Weapons.Data;
using ExTools;
using UnityEngine;
using UnityTimer;

namespace Manager
{
    public class MainWeaponPanel : SingletonMonoBehaviour<MainWeaponPanel>
    {
        public event Action<WeaponData_SO> OnPanelOpened;
        public event Action OnPanelClosed;
        public event Action<int?> OnSlotSelected;
        public event Action<int> OnSwapConfirmed;
        public event Action<string> OnSwapFailed;

        [SerializeField] private GameObject root_canvas_objects_;

        private WeaponData_SO pending_weapon_data_;
        private GameObject source_pickup_object_;
        private int? selected_slot_index_;
        
        private float origin_time_scale_;

        protected override void OnAwake()
        {
            base.OnAwake();
            if (root_canvas_objects_!=null)
            {
                root_canvas_objects_.SetActive(false);
            }
        }

        public void ShowPanel(WeaponData_SO new_weapon, GameObject pickup_object)
        {
            pending_weapon_data_ = new_weapon;
            source_pickup_object_ = pickup_object;
            selected_slot_index_ = null;
            
            root_canvas_objects_.SetActive(true);
            origin_time_scale_ = Time.timeScale;
            Time.timeScale = 0f;
            
            OnPanelOpened?.Invoke(pending_weapon_data_);
        }

        public void HidePanel()
        {
            root_canvas_objects_.SetActive(false);
            Time.timeScale = origin_time_scale_;
            OnPanelClosed?.Invoke();
        }

        public void SetSelectedSlot(int? slot_index)
        {
            if (selected_slot_index_==slot_index)
            {
                return;
            }

            selected_slot_index_ = slot_index;
            OnSlotSelected?.Invoke(slot_index);
        }

        public void ConfirmSwap()
        {
            if (selected_slot_index_.HasValue)
            {
                int slot = selected_slot_index_.Value;
                OnSwapConfirmed?.Invoke(slot);

                ExecuteSwapLogic(slot);
            }
            else
            {
                OnSwapFailed?.Invoke("No slot selected");
            }
        }

        public void CancelSwap()
        {
            HidePanel();
        }

        private void ExecuteSwapLogic(int slot_index)
        {
            var old_weapon_data = PlayerWeaponManager.Instance.EquipWeapon(pending_weapon_data_, slot_index);
            if (old_weapon_data)
            {
                PlayerWeaponManager.Instance.DropWeapon(old_weapon_data);
            }

            if (source_pickup_object_)
            {
                var pooled_effect = source_pickup_object_.GetComponent<PooledEffect>();
                if (pooled_effect && pooled_effect.OriginPrefab)
                {
                    GameObjectInstanceManager.Instance.ReturnGameObjectInstance(pooled_effect.OriginPrefab,source_pickup_object_);
                }
                else
                {
                    Debug.LogWarning($"The object '{source_pickup_object_.name}' is not a pooled object. Destroying it directly.");
                    Destroy(source_pickup_object_);
                }

                Timer.Register(0.5f, HidePanel);
            }
        }
    }
}
