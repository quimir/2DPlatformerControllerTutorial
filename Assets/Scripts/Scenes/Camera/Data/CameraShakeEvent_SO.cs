using UnityEngine;
using UnityEngine.Events;

namespace Scenes.Camera.Data
{
    [CreateAssetMenu(fileName = "CameraShakeEvent", menuName = "Camera/CameraShakeEvent", order = 0)]
    public class CameraShakeEvent_SO : ScriptableObject
    {
        public UnityEvent<CameraShake> ShakeEvent;

        public void RaiseShakeEvent(CameraShake shake)
        {
            ShakeEvent?.Invoke(shake);
        }
    }
}
