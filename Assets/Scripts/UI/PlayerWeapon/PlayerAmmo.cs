using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class PlayerAmmo : MonoBehaviour
    {
        [Header("弹药数值")] public int max_ammo_ = 7;
        private int current_ammo_;
        public int CurrentAmmo => current_ammo_;

        [Header("UI引用")] public Image fill_image_;

        private void Start()
        {
            current_ammo_ = max_ammo_;
            UpdateAmmoUI();
        }

        private void UpdateAmmoUI()
        {
            if (fill_image_!=null)
            {
                float fill_amount = current_ammo_ / (float) max_ammo_;
                fill_image_.fillAmount = fill_amount;
            }
        }
        
        public void UpdateAmmoDisplay(int currentAmmo, int maxAmmo)
        {
            max_ammo_ = maxAmmo;
            if (maxAmmo <= 0) // 防止除以零
            {
                fill_image_.fillAmount = 0;
                return;
            }
        
            // 核心逻辑：根据当前弹药比例设置填充量
            fill_image_.fillAmount = (float)currentAmmo / maxAmmo;
        }
    }
}
