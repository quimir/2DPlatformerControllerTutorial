using Characters.Buff.EffectData;
using Characters.Interfaces;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using UnityEngine;

namespace Characters.Weapons.Components.Attack
{
    public class WeaponDamage : WeaponComponent<WeaponDamageData>
    {
        protected override void Start()
        {
            base.Start();
            weapon_.OnHitReceived.Subscribe(HandleHitOccurred);
        }

        private bool HandleHitOccurred(HitResult obj)
        {
            if (!obj.IsHit || !obj.Target.TryGetCharacterComponent<IDamageable>(out var comp))
            {
                return true;
            }

            var pay_load = obj.Payload;
            var attack_index = obj.AttackDataIndex;
            
            if (pay_load== null || attack_index < 0 || attack_index >= pay_load.damage_contexts.Count)
            {
                Debug.LogWarning($"Invalid AttackDataIndex: {attack_index} for {pay_load.name}", pay_load);
                return true;
            }
            var base_damage = obj.Payload.damage_contexts[obj.AttackDataIndex].BaseDamage;
            var damage_context = new DamageEffectContext(obj.Source, obj.Target, base_damage,
                obj.Payload.CriticalMultiplier, obj.IsCritical, obj.Payload.SourceType);

            comp.ProcessEffect(damage_context);

            return true;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            weapon_.OnHitReceived.Unsubscribe(HandleHitOccurred);
        }
    }
}