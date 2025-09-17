using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    [RequireComponent(typeof(Image))]
    public class ScreenFlashFeedback : MonoBehaviour
    {
        private Image flash_image_;
        private Sequence current_flash_sequence_;

        private void Awake()
        {
            flash_image_ = GetComponent<Image>();
            flash_image_.color = new Color(flash_image_.color.r, flash_image_.color.g, flash_image_.color.b, 0);
        }
        
        /// <summary>
        /// 播放一次屏幕闪现效果。
        /// </summary>
        /// <param name="flashColor">闪现的颜色。</param>
        /// <param name="duration">总持续时间。</param>
        /// <param name="maxAlpha">闪现时达到的最大不透明度。</param>
        public void PlayFlash(Color flashColor, float duration, float maxAlpha = 0.3f)
        {
            // 杀死上一个动画，以处理快速连续触发的情况
            current_flash_sequence_?.Kill();

            // 设置颜色，但保持透明
            flash_image_.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0);

            // 使用DOTween序列来创建淡入淡出动画
            current_flash_sequence_ = DOTween.Sequence();
            current_flash_sequence_.Append(flash_image_.DOFade(maxAlpha, duration * 0.2f)) // 快速淡入
                .Append(flash_image_.DOFade(0f, duration * 0.8f));      // 较慢淡出
        }
    }
}
