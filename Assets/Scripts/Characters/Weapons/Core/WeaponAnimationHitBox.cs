using System;
using System.Collections.Generic;
using Characters.Core;
using UnityEngine;

namespace Characters.Weapons.Core
{
    public class WeaponAnimationHitBox:MonoBehaviour
    {
        private readonly List<CharacterCore> detected_cores_ = new(); 
        public event Action<CharacterCore> OnHit; // 传递 CharacterCore
        private void OnEnable()
        {
            detected_cores_.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out CharacterHitbox hit_box))
            {
                return;
            }

            CharacterCore core = hit_box.CharacterCore;
            
            if (detected_cores_.Contains(core))
            {
                return;
            }
        
            detected_cores_.Add(core);
            
            OnHit?.Invoke(core);
        }
    }
}