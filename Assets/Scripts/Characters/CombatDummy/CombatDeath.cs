using Characters.Buff.EffectData;
using Characters.Core.CoreComponent;
using UnityEngine;

namespace Characters.CombatDummy
{
    public class CombatDeath : CharacterDeath
    {
        [SerializeField] private GameObject alive_go_;
        [SerializeField] private GameObject broken_top_go_;
        [SerializeField] private GameObject broken_bottom_go_;

        private Rigidbody2D rb_alive_;
        private Rigidbody2D rb_broken_top_;
        private Rigidbody2D rb_broken_bottom_;
        
        [SerializeField] private Vector2 knock_back_force_;
        [SerializeField] private Vector2 knock_back_death_force_;
        [SerializeField] private float knock_back_death_torque_;

        protected override void Start()
        {
            base.Start();

            if (!alive_go_)
            {
                alive_go_=transform.root.Find("Alive").gameObject;
            }
            rb_alive_=alive_go_.GetComponent<Rigidbody2D>();

            if (!broken_top_go_)
            {
                broken_top_go_=transform.root.Find("BrokenTop").gameObject;
            }
            rb_broken_top_=broken_top_go_.GetComponent<Rigidbody2D>();

            if (!broken_bottom_go_)
            {
                broken_bottom_go_=transform.root.Find("BrokenBottom").gameObject;
            }
            rb_broken_bottom_=broken_bottom_go_.GetComponent<Rigidbody2D>();     
            alive_go_.SetActive(true);
            broken_top_go_.SetActive(false);
            broken_bottom_go_.SetActive(false);
        }

        protected override void OnCharacterDeath(EffectContext obj)
        {
            base.OnCharacterDeath(obj);
            
            alive_go_.SetActive(false);
            broken_top_go_.SetActive(true);
            broken_bottom_go_.SetActive(true);
            
            broken_top_go_.transform.position = alive_go_.transform.position;
            broken_bottom_go_.transform.position = alive_go_.transform.position;

            float player_facing_direction = 1;
            if (obj.Source.TryGetCharacterComponent<CharacterMovement>(out var comp))
            {
                player_facing_direction = comp.FacingDirection;
            }
            
            rb_broken_bottom_.linearVelocity=new Vector2(knock_back_force_.x* player_facing_direction,knock_back_force_.y);
            rb_broken_top_.linearVelocity=new Vector2(knock_back_force_.x * player_facing_direction,knock_back_force_.y);
            rb_broken_top_.AddTorque(knock_back_death_torque_*-player_facing_direction,ForceMode2D.Impulse);
        }
    }
}
