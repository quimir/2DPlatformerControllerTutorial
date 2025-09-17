using UnityEngine;

namespace Audio.Data
{
    /// <summary>
    /// Represents the type of audio, used for categorizing and managing audio clips within the system.
    /// </summary>
    public enum AudioType
    {
        /// <summary>
        /// 背景音乐
        /// </summary>
        [Tooltip("背景音乐，其可以放置到单独的音效池里面不进行混池应用")]BGM,
        /// <summary>
        /// 玩家音效
        /// </summary>
        [Tooltip("玩家音效")]SFX_Player,
        /// <summary>
        /// 敌人音效
        /// </summary>
        [Tooltip("敌人音效")]SFX_Enemy,
        /// <summary>
        /// UI音效
        /// </summary>
        [Tooltip("UI音效，其可以放置到单独的音效池里面不进行混池应")]SFX_UI,
        /// <summary>
        /// 环境音效
        /// </summary>
        [Tooltip("环境音效")]Ambience
    }
}
