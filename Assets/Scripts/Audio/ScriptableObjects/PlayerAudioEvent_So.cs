using Audio.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Audio.ScriptableObjects
{
    [CreateAssetMenu(fileName = "PlayerAudioEvent", menuName = "Events/PlayerAudioEvent")]
    public class PlayerAudioEvent_So : ScriptableObject
    {
        [Header("音频事件")]
        public UnityEvent<AudioClipData, Vector3?> OnPlayAudio;
        public UnityEvent<string> OnStopAudio;
        public UnityEvent<string> OnPauseAudio;
        public UnityEvent<string> OnResumeAudio;

        public AudioPlayResultEvent OnAudioPlayed;

        /// <summary>
        /// Raises an event to play an audio clip at the specified position.
        /// </summary>
        /// <param name="audioClip">The audio clip data to be played.</param>
        /// <param name="position">The optional position at which the audio should play.</param>
        public void RaisePlayEvent(AudioClipData audioClip, Vector3? position = null)
        {
            OnPlayAudio?.Invoke(audioClip, position);
        }

        /// <summary>
        /// Raises an event to stop the audio associated with the given audio identifier.
        /// </summary>
        /// <param name="audioId">The identifier of the audio to stop.</param>
        public void RaiseStopEvent(string audioId)
        {
            OnStopAudio?.Invoke(audioId);
        }

        /// <summary>
        /// Raises an event to pause the audio associated with the given audio identifier.
        /// </summary>
        /// <param name="audioId">The identifier of the audio to pause.</param>
        public void RaisePauseEvent(string audioId)
        {
            OnPauseAudio?.Invoke(audioId);
        }

        /// <summary>
        /// Raises an event to resume the audio associated with the given audio identifier.
        /// </summary>
        /// <param name="audioId">The identifier of the audio to resume.</param>
        public void RaiseResumeEvent(string audioId)
        {
            OnResumeAudio?.Invoke(audioId);
        }

        /// <summary>
        /// Raises an event indicating that an audio clip has been played.
        /// </summary>
        /// <param name="audioId">The unique identifier of the audio clip that was played.</param>
        public void RaiseAudioPlayedEvent(string audioId)
        {
            OnAudioPlayed?.Invoke(audioId);
        }
    }
}
