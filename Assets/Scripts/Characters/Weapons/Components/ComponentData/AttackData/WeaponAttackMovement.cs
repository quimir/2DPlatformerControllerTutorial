using System;
using UnityEngine;

namespace Characters.Weapons.Components.ComponentData.AttackData
{
    [Serializable]
    public class WeaponAttackMovement:WeaponAttackBaseData
    {
        [SerializeField]private Vector2 direction_;
        public Vector2 Direction => direction_;
        [SerializeField]private float velocity_;
        public float Velocity => velocity_;
    }
}