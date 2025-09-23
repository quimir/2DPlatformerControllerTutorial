using Audio.Data;
using Audio.ScriptableObjects;
using Scenes.Camera;
using Scenes.Camera.Data;
using UnityEngine;
using UnityEngine.Serialization;

namespace Characters.Weapons.Data
{
    [CreateAssetMenu(fileName = "NewBlockFeedbackData", menuName = "Characters/Weapon Data/Block Feedback Data")]
    public class BlockFeedbackData_SO : ScriptableObject
    {
        [Header("音效引用")]
        public PlayerAudioEvent_So AudioEvent;
        [FormerlySerializedAs("CameraShakeEvent")] [Header("相机引用")]
        public CameraShakeEvent_SO cameraShakeEventSo;
        [Header("普通格挡反馈")] [Tooltip("成功格挡时的相机震动")]
        public CameraShake BlockSuccessShake;

        [Tooltip("成功格挡时的音效")] public AudioClipData BlockSuccessAudio;

        [Header("完美格挡反馈")] [Tooltip("完美格挡时的相机震动")]
        public CameraShake PerfectParryShake;

        [Tooltip("完美格挡时的音效")] public AudioClipData PerfectParryAudio;

        [Header("盾牌破碎反馈")] [Tooltip("盾牌破碎时的相机震动")]
        public CameraShake ShieldBreakShake;

        [Tooltip("盾牌破碎时的音效")] public AudioClipData ShieldBreakAudio;
    }
}