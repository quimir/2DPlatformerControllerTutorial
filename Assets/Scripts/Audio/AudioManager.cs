using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Audio.Data;
using Audio.ScriptableObjects;
using ExTools;
using ScriptableObjects;
using UnityEngine;
using AudioType = Audio.Data.AudioType;

namespace Audio
{
    /// <summary>
    /// Manages audio playback within a Unity project, including background music (BGM),
    /// sound effects (SFX), and user interface audio. Provides functionality to play,
    /// pause, resume, and stop audio clips, as well as dynamically manage audio sources.
    /// </summary>
    /// <remarks>
    /// This class is implemented as a singleton to provide a centralized audio management system.
    /// It interacts with audio source components and raises appropriate events for managing
    /// audio playback lifecycle.
    /// </remarks>
    public class AudioManager : SingletonMonoBehaviour<AudioManager>
    {
        [Header("事件引用")] public PlayerAudioEvent_So audioEvent;
        [Header("音频源配置")] public AudioSource bgmSource;
        public AudioSource uiSource;

        [Tooltip("音效预制体，需要提供关于音效的预制体以便动态生成/回收音效")]
        public AudioSource dynamicSourcePrefab;

        [Header("池配置")] [SerializeField] private int initialPoolSize = 10;
        [SerializeField] private int maxPoolSize = 20;

        private Queue<AudioSource> audioSourcePool;
        private Dictionary<string, AudioClipData> activeAudioClips; // ID -> AudioClipData
        private Dictionary<string, AudioClipData> pausedAudioClips; // 暂停的音频

        private void Start()
        {
            InitializeAudioSystem();

            if (audioEvent != null)
            {
                audioEvent.OnPlayAudio.AddListener(PlayAudioWrapper);
                audioEvent.OnStopAudio.AddListener(StopAudioWrapper);
                audioEvent.OnPauseAudio.AddListener(PauseAudioWrapper);
                audioEvent.OnResumeAudio.AddListener(ResumeAudioWrapper);
            }
        }

        private void InitializeAudioSystem()
        {
            audioSourcePool = new Queue<AudioSource>();
            activeAudioClips = new Dictionary<string, AudioClipData>();
            pausedAudioClips = new Dictionary<string, AudioClipData>();

            // 预创建音频源池
            for (var i = 0; i < initialPoolSize; i++) CreateNewAudioSource();
        }

        private AudioSource CreateNewAudioSource()
        {
            var newSource = Instantiate(dynamicSourcePrefab, transform);
            newSource.gameObject.SetActive(false);
            audioSourcePool.Enqueue(newSource);
            return newSource;
        }

        private void PlayAudioWrapper(AudioClipData audioData, Vector3? position)
        {
            PlayAudio(audioData, position);
        }

        private void StopAudioWrapper(string audioId)
        {
            StopAudio(audioId);
        }

        private void PauseAudioWrapper(string audioId)
        {
            PauseAudio(audioId);
        }

        private void ResumeAudioWrapper(string audioId)
        {
            ResumeAudio(audioId);
        }

        /// <summary>
        /// Plays an audio clip based on the provided audio data and optional position.
        /// </summary>
        /// <param name="audioData">The audio data containing information about the audio clip, such as type and settings.</param>
        /// <param name="position">An optional position where the audio will be played. Defaults to null.</param>
        /// <returns>The ID of the played audio, or null if playback fails.</returns>
        public string PlayAudio(AudioClipData audioData, Vector3? position = null)
        {
            if (!audioData.clip) return null;

            string played_id = audioData.Id;

            if (audioData.type == AudioType.BGM)
            {
                ConfigureAudioSource(bgmSource, audioData, position);
                bgmSource.Play();
                audioEvent.RaiseAudioPlayedEvent(played_id);
                return audioData.Id;
            }

            if (audioData.type == AudioType.SFX_UI)
            {
                ConfigureAudioSource(uiSource, audioData, position);
                uiSource.Play();
                audioEvent.RaiseAudioPlayedEvent(played_id);
                return audioData.Id;
            }

            var source = GetAvailableAudioSource();
            if (!source)
            {
                Debug.LogWarning($"无法播放音频 {audioData.audioName}：没有可用的AudioSource");
                return null;
            }

            // 配置音频源
            ConfigureAudioSource(source, audioData, position);
            
            // 设置运行时状态
            audioData.assignedSource = source;
            audioData.startTime = Time.time;
            audioData.isPaused = false;

            // 添加到激活列表
            activeAudioClips[audioData.Id] = audioData;

            // 播放
            source.Play();

            // 如果不循环，启动协程来回收
            if (!audioData.loop) StartCoroutine(ReturnToPoolWhenFinished(audioData));

            audioEvent.RaiseAudioPlayedEvent(played_id);
            return played_id;
        }

        /// <summary>
        /// Pauses the playback of an audio clip identified by the given audio ID.
        /// </summary>
        /// <param name="audioId">The unique identifier of the audio clip to be paused.</param>
        /// <returns>True if the audio was successfully paused; otherwise, false if the audio ID does not exist or the audio is not currently playing.</returns>
        public bool PauseAudio(string audioId)
        {
            if (activeAudioClips.TryGetValue(audioId, out var audioData))
                if (audioData.assignedSource && audioData.assignedSource.isPlaying)
                {
                    audioData.assignedSource.Pause();
                    audioData.isPaused = true;

                    // 移到暂停列表
                    activeAudioClips.Remove(audioId);
                    pausedAudioClips[audioId] = audioData;

                    return true;
                }

            return false;
        }

        /// <summary>
        /// Resumes playback of a paused audio clip identified by the provided audio ID.
        /// </summary>
        /// <param name="audioId">The unique identifier of the audio clip to resume.</param>
        /// <returns>True if the audio clip was successfully resumed; otherwise, false.</returns>
        public bool ResumeAudio(string audioId)
        {
            if (pausedAudioClips.TryGetValue(audioId, out var audioData))
                if (audioData.assignedSource)
                {
                    audioData.assignedSource.UnPause();
                    audioData.isPaused = false;

                    // 移回激活列表
                    pausedAudioClips.Remove(audioId);
                    activeAudioClips[audioId] = audioData;

                    return true;
                }

            return false;
        }

        /// <summary>
        /// Stops the playback of an audio clip identified by the provided audio ID.
        /// </summary>
        /// <param name="audioId">The unique identifier of the audio clip to be stopped.</param>
        /// <returns>A boolean indicating whether the audio clip was successfully stopped. Returns true if the audio clip was found and stopped, otherwise false.</returns>
        public bool StopAudio(string audioId)
        {
            var found = false;

            if (activeAudioClips.Remove(audioId, out var audioData))
                found = true;
            else if (pausedAudioClips.Remove(audioId, out audioData)) found = true;

            if (found && audioData.assignedSource)
            {
                audioData.assignedSource.Stop();
                ReturnAudioSourceToPool(audioData.assignedSource);
                audioData.assignedSource = null;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 根据名称暂停所有匹配的音频
        /// </summary>
        public void PauseAudioByName(string audioName)
        {
            var audiosToPause = activeAudioClips.Values
                .Where(audio_data => audio_data.audioName.Equals(audioName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var audio_data in audiosToPause) PauseAudio(audio_data.Id);
        }

        /// <summary>
        /// 根据类型暂停所有音频
        /// </summary>
        public void PauseAudioByType(AudioType audioType)
        {
            var audiosToPause = activeAudioClips.Values
                .Where(audio_data => audio_data.type == audioType)
                .ToList();

            foreach (var audio_data in audiosToPause) PauseAudio(audio_data.Id);
        }

        private AudioSource GetAvailableAudioSource()
        {
            AudioSource source = null;

            if (audioSourcePool.Count > 0)
            {
                source = audioSourcePool.Dequeue();
            }
            else if (GetTotalAudioSourceCount() < maxPoolSize)
            {
                source = CreateNewAudioSource();
                audioSourcePool.Dequeue(); // 立即取出刚创建的
            }
            else
            {
                // 池已满，尝试找到最低优先级的音频来替换
                source = FindLowestPrioritySource();
            }

            if (source) source.gameObject.SetActive(true);

            return source;
        }

        /// <summary>
        /// Finds and returns the audio source currently assigned to the audio clip with the lowest priority,
        /// excluding looped audio clips. If found, the associated audio is stopped before returning the source.
        /// </summary>
        /// <returns>The audio source associated with the audio clip of the lowest priority, or null if no suitable source is found.</returns>
        private AudioSource FindLowestPrioritySource()
        {
            var lowestPriorityAudio = activeAudioClips.Values
                .Where(audio_data => !audio_data.loop) // 不替换循环音频
                .OrderBy(audio_data => audio_data.priority)
                .FirstOrDefault();

            if (lowestPriorityAudio != null)
            {
                var source = lowestPriorityAudio.assignedSource;
                StopAudio(lowestPriorityAudio.Id);
                return source;
            }

            return null;
        }

        /// <summary>
        /// Configures an audio source with the specified audio clip data and optional spatial position.
        /// </summary>
        /// <param name="source">The audio source to configure.</param>
        /// <param name="audioData">The data describing the audio clip and its associated settings.</param>
        /// <param name="position">Optional position where the audio should be played, applicable if the audio is 3D.</param>
        private void ConfigureAudioSource(AudioSource source, AudioClipData audioData, Vector3? position)
        {
            source.clip = audioData.clip;
            source.volume = audioData.volume;
            source.priority = audioData.priority;
            source.loop = audioData.loop;
            source.pitch = audioData.pitch;
            source.playOnAwake = audioData.playOnAwake;

            if (audioData.is3D && position.HasValue)
            {
                source.transform.position = position.Value;
                source.spatialBlend = audioData.spatialBlend;
                source.maxDistance = audioData.maxDistance;
            }
            else
            {
                source.spatialBlend = 0f; // 2D音频
            }

            if (source.outputAudioMixerGroup)
            {
                source.outputAudioMixerGroup = audioData.outputGroup;
            }
        }

        private void ReturnAudioSourceToPool(AudioSource source)
        {
            if (source)
            {
                source.Stop();
                source.clip = null;
                source.gameObject.SetActive(false);
                audioSourcePool.Enqueue(source);
            }
        }

        /// <summary>
        /// Waits for the specified audio clip to finish playing and returns its associated audio source to the pool if applicable.
        /// </summary>
        /// <param name="audioData">The audio clip data containing the information about the currently playing audio, including its assigned audio source and playback status.</param>
        /// <returns>An IEnumerator used to track the coroutine execution for returning the audio source to the pool once playback is complete.</returns>
        private IEnumerator ReturnToPoolWhenFinished(AudioClipData audioData)
        {
            yield return new WaitWhile(() =>
                audioData.assignedSource &&
                audioData.assignedSource.isPlaying);

            if (activeAudioClips.ContainsKey(audioData.Id)) StopAudio(audioData.Id);
        }

        private int GetTotalAudioSourceCount()
        {
            return audioSourcePool.Count + activeAudioClips.Count + pausedAudioClips.Count;
        }

        private void OnDisable()
        {
            if (audioEvent)
            {
                audioEvent.OnPlayAudio.RemoveListener(PlayAudioWrapper);
                audioEvent.OnStopAudio.RemoveListener(StopAudioWrapper);
                audioEvent.OnPauseAudio.RemoveListener(PauseAudioWrapper);
                audioEvent.OnResumeAudio.RemoveListener(ResumeAudioWrapper);
            }
        }
    }
}