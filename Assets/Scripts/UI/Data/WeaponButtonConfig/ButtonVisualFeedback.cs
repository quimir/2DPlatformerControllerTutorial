using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UI.PlayerWeapon;
using UnityEngine;

namespace UI.Data.WeaponButtonConfig
{
    [Serializable]
    public struct ButtonVisualFeedback
    {
        [Header("警告效果")] public bool EnableWarningShake;

        [ShowIf("EnableWarningShake", "true")] [Tooltip("震动持续时间")]
        public float WarningShakeDuration;

        [ShowIf("EnableWarningShake", "true")] [Tooltip("震动的长度")]
        public float WarningShakeStrength;

        [ShowIf("EnableWarningShake", "true")] [Tooltip("是否开启颜色提示")]
        public bool EnableWarningColorFlash;

        [ShowIf("EnableWarningShake", "true")] [ShowIf("EnableWarningColorFlash", "true")] [Tooltip("警告的颜色")]
        public Color WarningColor;

        [ShowIf("EnableWarningShake", "true")] [ShowIf("EnableWarningColorFlash", "true")]
        public float WarningColorFlashDuration;

        [Header("启用效果")] [Tooltip("启用的时候是否有弹跳效果")]
        public bool EnableJumpOnEnable;

        [ShowIf("EnableJumpOnEnable", "true")] [Tooltip("弹跳的高度")]
        public float JumpHeight;

        [ShowIf("EnableJumpOnEnable", "true")] public float JumpDuration;

        [ShowIf("EnableJumpOnEnable", "true")] [Tooltip("弹跳的模式")]
        public Ease JumpEase;

        [ShowIf("EnableJumpOnEnable", "true")] [Tooltip("是否开启弹跳缩放")]
        public bool EnableScaleOnEnabled;

        [ShowIf("EnableJumpOnEnable", "true")] [ShowIf("EnableScaleOnEnabled", "true")]
        public Vector3 EnabledScale;

        [ShowIf("EnableJumpOnEnable", "true")] [ShowIf("EnableScaleOnEnabled", "true")]
        public float EnabledScaleDuration;

        [Header("禁用效果")] [Tooltip("是否开启禁用效果")] public bool EnableFadeOnDisable;

        [ShowIf("EnableFadeOnDisable", "true")]
        public float DisabledAlpha;

        [ShowIf("EnableFadeOnDisable", "true")]
        public float FadeDuration;

        [ShowIf("EnableFadeOnDisable", "true")] [Tooltip("是否开启材质的灰度开关，该选项需要材质支持")]
        public bool EnableGrayscaleOnDisable;

        [Header("点击效果")] public bool EnableClickScale;
        [ShowIf("EnableClickScale", "true")] public Vector3 ClickScale;
        [ShowIf("EnableClickScale", "true")] public float ClickScaleDuration;

        [Header("悬停效果")] public bool EnableHoverScale;
        [ShowIf("EnableHoverScale", "true")] public Vector3 HoverScale;
        [ShowIf("EnableHoverScale", "true")] public float HoverScaleDuration;
        [ShowIf("EnableHoverScale", "true")] public bool EnableHoverGlow;

        [ShowIf("EnableHoverScale", "true")] [ShowIf("EnableHoverGlow", "true")]
        public Color HoverGlowColor;

        public void ExecuteWarning(WeaponAckButton button)
        {
            if (!button)
            {
                return;
            }

            var transform = button.transform;
            
        }
    }
}