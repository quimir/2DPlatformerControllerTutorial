using System;
using Characters.Weapons.Data;
using UnityEngine;

namespace UI.Data
{
    public enum WeaponSwapState
    {
        kChoosing,
        kConfirmingLeft,
        kConfirmingRight,
    }
    [CreateAssetMenu(fileName = "NewWeaponSwapStateChannel",menuName = "Events/Weapon Swap State Channel")]
    public class WeaponSwapStateChannel_SO : ScriptableObject
    {
        public event Action<WeaponSwapState> OnStateChanged;
        public event Action<int> OnSlotSelected;
        public event Action<WeaponData_SO, int> OnWeaponSwapped;
        public event Action OnSwapCancelled;

        private WeaponSwapState current_state_;
        private int selected_slot_ = -1;
        
        public WeaponSwapState CurrentState => current_state_;
        public int SelectedSlot => selected_slot_;
        public bool CanConfirm => selected_slot_ >= 0;

        public void NotifyStateChanged(WeaponSwapState new_state)
        {
            current_state_ = new_state;
            OnStateChanged?.Invoke(new_state);
        }

        public void NotifySlotSelected(int slot)
        {
            selected_slot_ = slot;
            OnSlotSelected?.Invoke(slot);
        }

        public void NotifyWeaponSwapped(WeaponData_SO weapon, int slot)
        {
            OnWeaponSwapped?.Invoke(weapon,slot);
        }

        public void NotifySwapCancelled()
        {
            selected_slot_ = -1;
            OnSwapCancelled?.Invoke();       
        }

        public void Reset()
        {
            current_state_ = WeaponSwapState.kChoosing;
            selected_slot_ = -1;
        }
    }
}
