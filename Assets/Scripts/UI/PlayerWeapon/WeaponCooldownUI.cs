using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponCooldownUI : MonoBehaviour
    {
        private Image cooldown_overlay_;
        [SerializeField] private TextMeshProUGUI cooldown_text_;
        [SerializeField] private float text_display_threshold_=0.5f;
        
        private float cooldown_time_;
        private float toral_duration_;

        private void Awake()
        {
            cooldown_overlay_ = this.GetComponent<Image>();

            if (cooldown_overlay_)
            {
                cooldown_overlay_.fillAmount = 0;
            }

            if (cooldown_text_)
            {
                cooldown_text_.gameObject.SetActive(false);
            }
        }
        
        public void SetCooldown(float cooldown_time)
        {
            cooldown_time_ = cooldown_time;
            toral_duration_ = cooldown_time_;
            cooldown_overlay_.fillAmount = 1;
            
            if (toral_duration_ <= 0)
            {
                if (cooldown_overlay_)
                {
                    cooldown_overlay_.fillAmount = 0;
                }
                if (cooldown_text_)
                {
                    cooldown_text_.gameObject.SetActive(false);
                }
            }
            else // 否则，开始冷却动画
            {
                if (cooldown_overlay_)
                {
                    cooldown_overlay_.fillAmount = 1;
                }
            }
        }

        private void Update()
        {
            if (toral_duration_ > 0)
            {
                toral_duration_ -= Time.deltaTime;
            
                // 确保不会变成负数
                if (toral_duration_ < 0) toral_duration_ = 0;
            
                if (cooldown_overlay_)
                {
                    cooldown_overlay_.fillAmount = toral_duration_ / cooldown_time_;
                }

                if (cooldown_text_)
                {
                    if (toral_duration_ > text_display_threshold_)
                    {
                        cooldown_text_.gameObject.SetActive(true);
                        cooldown_text_.text = toral_duration_.ToString("F1");
                    }
                    else
                    {
                        cooldown_text_.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
