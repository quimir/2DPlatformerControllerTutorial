using System;
using System.Collections.Generic;
using System.Linq;
using Characters.Weapons.Components.ComponentData.AttackData;
using Characters.Weapons.Core;
using Scenes.Camera.Data;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class WeaponAttackCameraShakeData:WeaponComponentData<AttackCameraShakeData>
    {
        public CameraShakeEvent camera_shake_event_;
        public override Type ComponentDependencyType => typeof(WeaponCameraShakeComponent);
        
        public override IEnumerable<Type> GetRequiredDataDependencies()
        {
            List<Type> list = base.GetRequiredDataDependencies().ToList();
            if (BaseData.Any(n=>n.EnableChargeShake))
            {
                list.Add(typeof(WeaponChargeData));
            }

            if (BaseData.Any(n=>n.EnableHitShake))
            {
                list.Add(typeof(WeaponActionHitBoxData));
            }

            return list;
        }
    }
}
