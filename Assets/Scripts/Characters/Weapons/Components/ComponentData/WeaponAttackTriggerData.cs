using System;
using Characters.Weapons.Components.ComponentData.AttackData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    public class WeaponAttackTriggerData : WeaponSingleComponentData<AttackTriggerData>
    {
        [Tooltip("那些图层可以进入检测的范围")]public LayerMask DetectionMask;
        public override Type ComponentDependencyType => typeof(WeaponAttackTrigger);
    }
}
