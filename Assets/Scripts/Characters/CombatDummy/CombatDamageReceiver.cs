using System;
using Characters.Buff.EffectData;
using Characters.Core;
using Characters.Core.CoreComponent;
using ExTools;
using UnityEngine;

namespace Characters.CombatDummy
{
    public class CombatDamageReceiver : CharacterHealthComponent
    {
        private Animator alive_animator_;

        protected override void OnStart()
        {
            base.OnStart();
            
            alive_animator_ = transform.root.GetComponent<Animator>();
        }

        public override void ProcessEffect(EffectContext context)
        {
            base.ProcessEffect(context);

            if (context is DamageEffectContext)
            {
                if (context.Source.TryGetCharacterComponent<CharacterMovement>(out var movement))
                {
                    var facing_direction_=movement.FacingDirection;
                    var player_on_left=facing_direction_ == 1;
                    alive_animator_.SetBool("PlayerOnLeft".ToAnimatorHash(),player_on_left);
                    alive_animator_.SetTrigger("Damage".ToAnimatorHash());
                }
            }
        }
    }
}