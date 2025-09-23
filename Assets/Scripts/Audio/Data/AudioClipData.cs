using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Data
{
    /// <summary>
    /// Represents the data structure for an audio clip, including settings and
    /// attributes for playback, 2D/3D effects, and additional metadata.
    /// </summary>
    [Serializable]
    public class AudioClipData
    {
        [SerializeField] [HideInInspector] private string id_ = Guid.NewGuid().ToString();

        /// <summary>
        /// Gets the unique identifier for the audio clip data.
        /// This identifier is automatically generated using a GUID
        /// and can be used to differentiate between different audio clips.
        /// </summary>
        public string Id => id_;

        /// <summary>
        /// Represents the customizable name of the audio clip.
        /// This name is user-defined and can be used for debugging,
        /// management, and identification purposes.
        /// </summary>
        [Header("基础信息")] [Tooltip("音效名称")] public string audioName = "";

        /// <summary>
        /// Provides a description or commentary for the audio clip.
        /// This text field can be used to explain the purpose or context
        /// of the audio clip, enhancing clarity and management within the
        /// project. It is particularly useful for longer notes or additional
        /// details about the audio asset.
        /// </summary>
        [Tooltip("音频的注释")] public string audioDescription;

        /// <summary>
        /// Represents the audio clip associated with this audio data.
        /// This audio clip is used as the source of sound playback and can be assigned
        /// to an audio source for various audio effects or behaviors within the application.
        /// </summary>
        [Tooltip("音效片段")] public AudioClip clip;

        /// <summary>
        /// Defines the category or type of an audio clip, used to classify the audio files.
        /// This allows the audio system to group and manage clips, such as background music (BGM),
        /// sound effects for players (SFX_Player), enemies (SFX_Enemy), user interface (SFX_UI),
        /// or environmental sounds (Ambience).
        /// </summary>
        [Tooltip("音效类型")] public AudioType type;

        /// <summary>
        /// Represents the volume level for the audio playback of this clip.
        /// This value ranges between 0.0 (silent) to 1.0 (full volume)
        /// and is used to control the audio loudness during playback.
        /// </summary>
        [Header("播放设置")] [Tooltip("音效的大小")] [Range(0f, 1f)]
        public float volume = 1f;

        /// <summary>
        /// Represents the priority of the audio clip.
        /// Determines the order in which audio clips are initialized and managed.
        /// Audio clips with higher values are prioritized during initialization
        /// and are less likely to be discarded when resources are constrained.
        /// </summary>
        [Tooltip("音效的优先级，这个权重越大越开始被初始化同时也越不会被淘汰")] [Range(0, 256)] public int priority = 128;

        /// <summary>
        /// Determines if the audio clip should automatically start playing
        /// when the application begins or when the associated AudioSource is initialized.
        /// Setting this to true allows the audio to play immediately without requiring
        /// explicit triggers or method calls. Defaults to false.
        /// </summary>
        [Tooltip("是否游戏刚开始就进行播放")] public bool playOnAwake = false;

        /// <summary>
        /// Determines whether the audio clip should loop when played.
        /// If set to true, the audio clip will continuously repeat until explicitly stopped.
        /// This property is useful for background music or persistent sound effects.
        /// </summary>
        [Tooltip("是否可以进入循环")] public bool loop = false;

        /// <summary>
        /// Represents the playback speed of the audio clip.
        /// A value of 1 plays the audio at its original speed, values greater than 1 increase the speed,
        /// and values less than 1 decrease the speed.
        /// An acceptable range is -3 to 3, where negative values play the audio in reverse.
        /// </summary>
        [Tooltip("音频的播放速度，当值为1时，以原始速度播放，小于时减慢音频播放速度，为负时反向播放音频")] [Range(-3f, 3f)]
        public float pitch = 1f;

        [Header("3D音频设置")] [Tooltip("是否开启3D音频")]
        public bool is3D = false;

        [Range(0f, 1f)] public float spatialBlend = 0f;
        public float maxDistance = 500f;
        
        [Header("混音器设置")]
        [Tooltip("将此音效输出到指定的混音器组")]
        public AudioMixerGroup outputGroup;

        // 运行时状态（不序列化）
        [NonSerialized] public AudioSource assignedSource;
        [NonSerialized] public float startTime;
        [NonSerialized] public bool isPaused;
    }
}