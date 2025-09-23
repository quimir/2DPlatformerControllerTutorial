using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Components.ComponentData.EditorData;
using Characters.Weapons.Core;
using Scenes.Camera.Data;
using UnityEngine;
using UnityEngine.Serialization;
using ValidationLevel = Characters.Weapons.Components.ComponentData.EditorData.ValidationLevel;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class WeaponAttackCameraShakeData:WeaponComponentData<AttackCameraShakeData>
    {
        [FormerlySerializedAs("camera_shake_event_")] public CameraShakeEvent_SO cameraShakeEventSo;
        public override Type ComponentDependencyType => typeof(WeaponCameraShakeComponent);
        
        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            List<Type> list = base.GetRequiredDataDependencies().ToList();
            if (BaseData.Any(n=>n.EnableChargeShake))
            {
                list.Add(typeof(WeaponChargeData));
            }

            return list;
        }

        public override List<ValidationResult> OnValidate()
        {
            List<ValidationResult> list = new List<ValidationResult>();

            if (!cameraShakeEventSo)
            {
                var shake_event_ = new ValidationResult("警告，目前没有配置相机震动事件", ValidationLevel.Warning);
                list.Add(shake_event_);
            }

            return list;
        }
    }
}
