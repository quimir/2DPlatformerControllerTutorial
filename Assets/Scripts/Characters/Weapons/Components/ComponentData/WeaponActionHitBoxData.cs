using System;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData.AttackData;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData
{
    [Serializable]
    public class WeaponActionHitBoxData : WeaponSingleComponentData<WeaponAttackActionHitBox>
    {
        [SerializeField] [Tooltip("可进入判定的图层也即可受到攻击的图层")]
        private LayerMask detection_mask_;

        public LayerMask DetectionMask => detection_mask_;
        public override Type ComponentDependencyType => typeof(WeaponActionHitBox);
    }
}