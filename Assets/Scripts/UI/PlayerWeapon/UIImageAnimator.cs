using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class UIImageAnimator : MonoBehaviour
    {
        public Image targetImage;   // UI Image
        public Sprite[] frames;     // PNG序列
        public float fps = 12f;     // 播放速度
        public float extraDelay = 1f; // 动画播放完之后的延迟（秒）

        private int currentFrame = 0;
        private float nextTime = 0f;
        private bool inDelay = false;

        void Update()
        {
            if (frames.Length == 0 || !targetImage) return;

            // 如果还没到播放时间 → 不做事
            if (Time.unscaledTime < nextTime) return;

            if (inDelay)
            {
                // 延迟阶段结束 → 重置并开始下一轮动画
                currentFrame = 0;
                inDelay = false;
            }

            // 更新图片
            targetImage.sprite = frames[currentFrame];
            currentFrame++;

            // 如果到最后一帧 → 进入延迟阶段
            if (currentFrame >= frames.Length)
            {
                inDelay = true;
                nextTime = Time.unscaledTime + extraDelay;
            }
            else
            {
                // 正常下一帧
                nextTime = Time.unscaledTime + (1f / fps);
            }
        }
    }
}
