using System;
using Audio;
using Characters.Weapons.Data;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponUIManager : MonoBehaviour
    {
        [SerializeField] private WeaponUI_SO ui_data_;
        [SerializeField] private WeaponUIElementShaker shaker_;
        [SerializeField] private WeaponCooldownUI cooldown_ui_;
        [SerializeField] private Image weapon_icon_;
        [SerializeField] private ScreenFlashFeedback screen_flasher_;
        [SerializeField] private GameObject AmmDisplayObject;
        [SerializeField] private GameObject EmptyAmmDisplayObject;
        
        private PlayerAmmo ammo_display_;

        [Header("Feedback Settings")] [SerializeField]
        private float CoolDownShakeDuration = 0.2f;

        [SerializeField] private float CoolDownShakeStrength = 15f;

        [SerializeField] private AudioDefination cooldown_audio_;

        private void Start()
        {
            if (ui_data_)
            {
                ui_data_.OnWeaponShaker.AddListener(HandleShake);
                ui_data_.OnWeaponCoolStart.AddListener(cooldown_ui_.SetCooldown);
                ui_data_.OnWeaponChangeImage.AddListener(WeaponRestUI);
                ui_data_.OnAttackAttemptedOnCooldown.AddListener(WeaponCoolDown);
                ui_data_.OnOpenAmmDisplay.AddListener(WeaponAmmDisplay);
                ui_data_.OnAmmoEmpty.AddListener(HandleAmmoEmpty);
            }

            if (!EmptyAmmDisplayObject)
            {
                EmptyAmmDisplayObject.SetActive(false);
            }
        }

        private void HandleAmmoEmpty()
        {
            EmptyAmmDisplayObject.SetActive(true);

            if (shaker_)
            {
                shaker_.StartShake(CoolDownShakeDuration, CoolDownShakeStrength);
            }
        }

        private void WeaponAmmDisplay()
        {
            AmmDisplayObject.SetActive(true);
            ammo_display_ = AmmDisplayObject.GetComponentInChildren<PlayerAmmo>();
            
            ui_data_.OnAmmoChange.AddListener(HandleAmmoChange);
            ui_data_.OnDisableAmmDisplay.AddListener(HandleDisableAmmoDisplay);
        }

        private void HandleAmmoChange(int arg0, int arg1)
        {
            ammo_display_.UpdateAmmoDisplay(arg0, arg1);

            if (ammo_display_.CurrentAmmo>0)
            {
                EmptyAmmDisplayObject.SetActive(false);
            }
        }

        private void HandleDisableAmmoDisplay()
        {
            AmmDisplayObject.SetActive(false);
        }

        private void WeaponCoolDown()
        {
            if (shaker_) shaker_.StartShake(CoolDownShakeDuration, CoolDownShakeStrength);

            // 2. 触发全局屏幕红色闪现
            if (screen_flasher_)
            {
                // 调用闪现，设置颜色、总时长和最大不透明度
                screen_flasher_.PlayFlash(Color.red, 0.3f, 0.25f);
                cooldown_audio_.RaisePlayEvent();
            }
        }

        private void WeaponRestUI(Sprite weapon_icon)
        {
            if (weapon_icon_) weapon_icon_.sprite = weapon_icon;
        }

        private void OnDisable()
        {
            if (ui_data_)
            {
                ui_data_.OnWeaponShaker.RemoveListener(HandleShake);
                ui_data_.OnWeaponCoolStart.RemoveListener(cooldown_ui_.SetCooldown);
                ui_data_.OnWeaponChangeImage.RemoveListener(WeaponRestUI);
                ui_data_.OnAttackAttemptedOnCooldown.RemoveListener(WeaponCoolDown);
                ui_data_.OnOpenAmmDisplay.RemoveListener(WeaponAmmDisplay);
                ui_data_.OnAmmoEmpty.RemoveListener(HandleAmmoEmpty);
                if (ammo_display_)
                {
                    ui_data_.OnAmmoChange.RemoveListener(HandleAmmoChange);
                }
                
                ui_data_.OnDisableAmmDisplay.RemoveListener(HandleDisableAmmoDisplay);
                ui_data_.OnAmmoEmpty.RemoveListener(HandleAmmoEmpty);
            }
        }

        private void HandleShake(ShakeMode mode, float duration, float strength)
        {
            switch (mode)
            {
                case ShakeMode.kInstant:
                    shaker_.StartShake(duration, strength);
                    break;
                case ShakeMode.kSustained:
                    shaker_.StartSustainedShake(duration, strength);
                    break;
                case ShakeMode.kComposite:
                    shaker_.StartCompositeShake(0.2f, strength, duration, strength * 0.5f);
                    break;
            }
        }
    }
}