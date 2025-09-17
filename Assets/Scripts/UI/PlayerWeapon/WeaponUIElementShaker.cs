using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace UI.PlayerWeapon
{
    public class WeaponUIElementShaker : MonoBehaviour
    {
        private RectTransform rect_transform_;
        private Vector3 original_position_;

        private Coroutine shake_coroutine_;

        // Sustained 模式参数
        private float sustainedStrength;
        private float sustainedDuration;
        private float sustainedTimer;
        private bool isSustained;

        private void Awake()
        {
            rect_transform_ = GetComponent<RectTransform>();
            original_position_ = rect_transform_.anchoredPosition;
        }

        /// <summary>
        /// 使用 DOTween 开始震动效果。
        /// </summary>
        /// <param name="duration">震动持续时间。</param>
        /// <param name="strength">震动强度。</param>
        public void StartShake(float duration, float strength)
        {
            // 在开始新的震动前，最好先杀死旧的震动动画，防止冲突
            rect_transform_.DOComplete(); // 或 DOTween.Kill(rectTransform);

            // DOShakeAnchorPos 是专门为UI RectTransform设计的震动方法
            // 参数: duration, strength, vibrato, randomness, snapping, fadeOut
            rect_transform_.DOShakeAnchorPos(duration, strength, 20, 90, false, true)
                .OnComplete(() =>
                {
                    // 震动结束后，确保其回到原始位置
                    rect_transform_.anchoredPosition = original_position_;
                });
        }

        /// <summary>
        /// 可持续震动（Update 随机偏移）
        /// </summary>
        public void StartSustainedShake(float duration, float strength)
        {
            sustainedDuration = duration;
            sustainedStrength = strength;
            sustainedTimer = 0;
            isSustained = true;
        }

        public void StartCompositeShake(float instantDuration, float instantStrength, float sustained_duration,
            float sustained_strength)
        {
            StartShake(instantDuration, instantStrength);
            StartSustainedShake(sustained_duration, sustained_strength);
        }

        private void Update()
        {
            if (!isSustained) return;

            sustainedTimer += Time.deltaTime;
            if (sustainedTimer > sustainedDuration)
            {
                rect_transform_.anchoredPosition = original_position_;
                isSustained = false;
                return;
            }

            var offsetX = Random.Range(-1f, 1f) * sustainedStrength;
            var offsetY = Random.Range(-1f, 1f) * sustainedStrength;
            rect_transform_.anchoredPosition = original_position_ + new Vector3(offsetX, offsetY, 0f);
        }
    }
}