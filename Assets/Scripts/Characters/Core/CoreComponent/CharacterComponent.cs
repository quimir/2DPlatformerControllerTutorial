using System;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public abstract class CharacterComponent : MonoBehaviour
    {
        protected CharacterCore character_core_;
        [SerializeField] [Tooltip("是否开启Gizmos调试")]protected bool OpenDrawGizmos;
        [SerializeField] [Tooltip("是否开启GizmosSelected调试")]protected bool OpenDrawGizmosSelected;

        private void Awake()
        {
            character_core_ = GetComponentInParent<CharacterCore>();
            if (character_core_ == null) Debug.LogError($"[{GetType().Name}] 找不到父级 CharacterCore。");
            OnAwake();
        }

        protected virtual void OnEnable()
        {
            if (character_core_ != null) character_core_.RegisterComponent(this);
        }

        protected virtual void OnDisable()
        {
            if (character_core_ != null) character_core_.UnregisterComponent(this);
        }

        protected virtual void OnAwake()
        {
        }

        private void FixedUpdate()
        {
            OnFixedUpdate();
        }

        protected virtual void OnFixedUpdate()
        {
        }

        private void Update()
        {
            OnUpdate();
        }

        protected virtual void OnUpdate()
        {
        }

        private void LateUpdate()
        {
            OnLateUpdate();
        }

        protected virtual void OnLateUpdate()
        {
        }

        public void OnDrawGizmos()
        {
            if (OpenDrawGizmos)
            {
                DrawGizmos();
            }
        }

        protected virtual void DrawGizmos()
        {
            
        }

        public void OnDrawGizmosSelected()
        {
            if (OpenDrawGizmosSelected)
            {
                DrawGizmosSelected();
            }
        }

        protected virtual void DrawGizmosSelected()
        {
            
        }
    }
}