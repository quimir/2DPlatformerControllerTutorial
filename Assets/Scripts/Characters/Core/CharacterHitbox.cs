using System;
using UnityEngine;

namespace Characters.Core
{
    public class CharacterHitbox:MonoBehaviour
    {
        [SerializeField, Tooltip("该碰撞体所属的角色核心。通常在Prefab中预先设置好。")]
        private CharacterCore character_core_;
        
        public CharacterCore CharacterCore => character_core_;

#if UNITY_EDITOR
        private void Awake()
        {
            if (!character_core_)
            {
                character_core_ = transform.Find("Core").GetComponent<CharacterCore>();
            }
        }
#endif
    }
}