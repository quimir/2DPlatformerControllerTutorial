using System;
using Cinemachine;
using UnityEngine;

namespace Scenes.Camera
{
    [Serializable]
    public struct CameraShake
    {
        /// <summary>
        /// Represents the type of impulse shape used for camera shake effects.
        /// </summary>
        [SerializeField][Tooltip("相机抖动效果的脉冲类型")] public CinemachineImpulseDefinition.ImpulseShapes Shape;

        /// <summary>
        /// Represents the duration of the camera shake effect in seconds.
        /// Higher values result in longer-lasting shake effects, while lower values create shorter effects.
        /// </summary>
        [Range(0.1f, 1000f)] [Tooltip("震动持续时间/s")]public float Duration;

        /// <summary>
        /// Represents the velocity of the camera shake effect, defining the direction and magnitude of the shake.
        /// </summary>
        [Tooltip("震动的幅度/强度")] public Vector3 Velocity;
        
        public CameraShake(CinemachineImpulseDefinition.ImpulseShapes shape, float duration, Vector3 velocity)
        {
            Shape = shape;
            Duration = duration;
            Velocity = velocity;
        }
    }
}
