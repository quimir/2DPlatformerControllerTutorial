using UnityEngine;

namespace ScriptableObjects.PlayerData
{
    [CreateAssetMenu(fileName = "NewEntityData",menuName = "Characters/Entity Data/Entity Base Data")]
    public class EntityData_SO : ScriptableObject
    {
        public float MaxHealth = 30f;

        public float DamageHopSpeed = 3f;
        
        public float WallCheckDistance = 0.2f;
        public float LedgeCheckDistance = 0.4f;
        public float GroundCheckRadius = 0.3f;

        public float MinAgroDistance = 3f;
        public float MaxAgroDistance = 4f;

        public float StunResistance = 3f;
        public float StunRecoveryTime = 2f;

        public float CloseRangeActionDistance = 1f;

        public GameObject HitParticle;

        public LayerMask WhatIsGround;
        public LayerMask WhatIsPlayer;
    }
}
