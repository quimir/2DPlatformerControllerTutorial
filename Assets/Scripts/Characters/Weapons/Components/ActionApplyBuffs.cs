using System.Collections.Generic;
using Characters.Buff.BuffData;
using Characters.Core;
using Characters.Core.CoreComponent;
using Characters.Weapons.Components.Attack;
using Characters.Weapons.Components.ComponentData;
using Characters.Weapons.Core;
using UnityEngine;

namespace Characters.Weapons.Components
{
    public class ActionApplyBuffs : WeaponComponent<ComponentDataApplyBuffs>
    {
        protected override void Start()
        {
            base.Start();
            weapon_.OnHitReceived.Subscribe(HandleApplyBuffs);
        }

        private bool HandleApplyBuffs(HitResult obj)
        {
            var buff_config = obj.Payload.damage_contexts[obj.AttackDataIndex];
            var buff_handle=obj.Target.GetCharacterComponent<CharacterBuffHandler>();

            if (!buff_handle)
            {
                return true;
            }

            if (buff_config.HitTriggerTiming==HitTriggerTiming.kOnHit)
            {
                foreach (var buff_base in buff_config.BuffsToApply)
                {
                    var buff_info=new BuffInfo(buff_base,character_core_,obj.Target);
                    buff_handle.AddBuff(buff_info);
                }
            }
            else
            {
                if (obj.IsHit)
                {
                    foreach (var buff_base in buff_config.BuffsToApply)
                    {
                        var buff_info=new BuffInfo(buff_base,character_core_,obj.Target);
                        buff_handle.AddBuff(buff_info);
                    }
                }
            }

            return true;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            weapon_.OnHitReceived.Unsubscribe(HandleApplyBuffs);
        }
    }
}