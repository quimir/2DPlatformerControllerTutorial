using System;
using Audio.Data;
using Audio.ScriptableObjects;
using UnityEngine;

namespace Audio
{
    [Serializable]
    public class AudioDefination
    {
        [SerializeField]private PlayerAudioEvent_So playerAudioEvent;
        public PlayerAudioEvent_So PlayerAudioEvent => playerAudioEvent;
        [SerializeField]private AudioClipData audioClipData;
        public AudioClipData AudioClipData => audioClipData;
        
        public void RaisePlayEvent(Vector3? position = null)
        {
            playerAudioEvent.RaisePlayEvent(audioClipData,position);
        }
        
        public void RaiseStopEvent(string audioId)
        {
            playerAudioEvent.RaiseStopEvent(audioId);
        }
        
        public void RaiseAudioPlayedEvent(string audioId)
        {
            playerAudioEvent.RaiseAudioPlayedEvent(audioId);
        }
        
        public void RaisePauseEvent(string audioId)
        {
            playerAudioEvent.RaisePauseEvent(audioId);
        }
    }
}
