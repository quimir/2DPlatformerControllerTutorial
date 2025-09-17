using System;
using Cinemachine;
using Scenes.Camera.Data;
using UnityEngine;

namespace Scenes.Camera
{
    public class CameraControl : MonoBehaviour
    {
        private CinemachineConfiner2D confiner_;
        public CinemachineImpulseSource impulse_source_;
        
        public CameraShakeEvent CameraShakeEvent;

        private void Awake()
        {
            confiner_ = GetComponent<CinemachineConfiner2D>();
        }

        private void OnCameraShakeEvent(CameraShake shake)
        {
            impulse_source_.m_ImpulseDefinition.m_ImpulseShape = shake.Shape;
            impulse_source_.m_ImpulseDefinition.m_ImpulseDuration=shake.Duration;
            impulse_source_.m_DefaultVelocity = shake.Velocity;
            impulse_source_.GenerateImpulse();
        }

        private void Start()
        {
            GetNewCameraBounds();
            CameraShakeEvent.ShakeEvent.AddListener(OnCameraShakeEvent);
        }

        private void GetNewCameraBounds()
        {
            var obj = GameObject.FindGameObjectWithTag("Bounds");
            if (obj==null)
            {
                return;
            }
            
            confiner_.InvalidateCache();
            confiner_.m_BoundingShape2D=obj.GetComponent<Collider2D>();
        }

        private void OnDisable()
        {
            CameraShakeEvent.ShakeEvent.RemoveListener(OnCameraShakeEvent);
        }
    }
}
