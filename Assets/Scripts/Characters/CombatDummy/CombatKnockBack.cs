using Characters.Core.CoreComponent;
using UnityEngine;

namespace Characters.CombatDummy
{
    public class CombatKnockBack : CharacterKnockBack
    {
        [SerializeField] private GameObject alive_object_;
        
        private Rigidbody2D rb_;

        protected override void OnAwake()
        {
            base.OnAwake();

            if (!alive_object_)
            {
                alive_object_ = transform.root.Find("Alive").gameObject;
                rb_ = alive_object_.GetComponent<Rigidbody2D>();
            }
        }

        public override void KnockBack(Vector3 knockback_direction, float strength, ForceMode2D fore_mode = ForceMode2D.Impulse)
        {
            base.KnockBack(knockback_direction, strength, fore_mode);

            rb_.linearVelocity = new Vector2(strength * knockback_direction.x, strength);
        }
    }
}
