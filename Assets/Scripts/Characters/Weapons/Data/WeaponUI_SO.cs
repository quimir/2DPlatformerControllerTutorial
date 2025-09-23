using UI.PlayerWeapon;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Characters.Weapons.Data
{
    [CreateAssetMenu(fileName = "NewWeaponUIData", menuName = "Characters/Weapon Data/WeaponUI", order = 0)]
    public class WeaponUI_SO : ScriptableObject
    {
        public UnityEvent<float, float> OnWeaponUIShaker;

        public UnityEvent<ShakeMode, float, float> OnWeaponShaker;

        public UnityEvent<float> OnWeaponCoolStart;

        public UnityEvent<Sprite> OnWeaponChangeImage;

        public UnityEvent OnAttackAttemptedOnCooldown;

        public UnityEvent OnOpenAmmDisplay;
        
        public UnityEvent OnDisableAmmDisplay;
        
        public UnityEvent<int,int> OnAmmoChange;
        
        public UnityEvent OnAmmoEmpty;

        public void StartWeaponUIShaker(ShakeMode mode,float duration, float magnitude)
        {
            OnWeaponShaker?.Invoke(mode,duration,magnitude);
        }

        public void StartWeaponCool(float cool_timer)
        {
            OnWeaponCoolStart?.Invoke(cool_timer);
        }

        public void StartWeaponChangeImage(Sprite weapon_image)
        {
            OnWeaponChangeImage?.Invoke(weapon_image);
        }

        public void StartWeaponAttackAttemptedOnCooldown()
        {
            OnAttackAttemptedOnCooldown?.Invoke();
        }

        public void ResetWeaponCol()
        {
            OnWeaponCoolStart?.Invoke(0f);
        }
        
        public void StartOpenAmmDisplay()
        {
            OnOpenAmmDisplay?.Invoke();
        }
    }
}
