using Characters.Player;
using ExTools;
using UnityEngine;

namespace Characters.CombatDummy
{
    public class CombatDummyController : MonoBehaviour
    {
        [SerializeField] private float max_health_ = 100f;
        private float current_health_;
        private float knock_back_start_;

        private int player_facing_direction_;
        private bool player_on_left_;
        private bool knock_back_;

        public bool ApplyKnockBack;

        public Vector2 KnockBackForce;
        public float KnockBackDuration;

        public Vector2 KnockBackDeathForce;
        public float KnockBackDeathTorque;

        private PlayerController player_controller_;

        private GameObject alive_go_;
        private GameObject broken_top_go_;
        private GameObject broken_bottom_go_;
        
        private Rigidbody2D rb_alive_;
        private Rigidbody2D rb_broken_top_;
        private Rigidbody2D rb_broken_bottom_;

        private Animator alive_animator_;

        private void Start()
        {
            current_health_ = max_health_;
            
            player_controller_=GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            
            alive_go_=transform.Find("Alive").gameObject;
            broken_top_go_=transform.Find("BrokenTop").gameObject;
            broken_bottom_go_=transform.Find("BrokenBottom").gameObject;
            
            rb_alive_=alive_go_.GetComponent<Rigidbody2D>();
            rb_broken_top_=broken_top_go_.GetComponent<Rigidbody2D>();
            rb_broken_bottom_=broken_bottom_go_.GetComponent<Rigidbody2D>();
            
            alive_animator_=alive_go_.GetComponent<Animator>();
            
            alive_go_.SetActive(true);
            broken_top_go_.SetActive(false);
            broken_bottom_go_.SetActive(false);
        }

        private void Update()
        {
            CheckKnockback();
        }

        private void Damage(float damage)
        {
            current_health_ -= damage;
            player_facing_direction_=player_controller_.PlayerFacingDirection();

            player_on_left_ = player_facing_direction_ == 1;
            
            alive_animator_.SetBool("PlayerOnLeft".ToAnimatorHash(),player_on_left_);
            alive_animator_.SetTrigger("Damage".ToAnimatorHash());

            if (ApplyKnockBack && current_health_>0.0f)
            {
                Knockback();
            }

            if (current_health_<=0.0f)
            {
                Die();
            }
        }

        private void Knockback()
        {
            knock_back_ = true;
            knock_back_start_ = Time.time;
            rb_alive_.linearVelocity=new Vector2(KnockBackForce.x* player_facing_direction_,KnockBackForce.y);
        }

        private void CheckKnockback()
        {
            if (Time.time >= knock_back_start_ + KnockBackDuration && knock_back_)
            {
                knock_back_ = false;
                rb_alive_.linearVelocity = new Vector2(0.0f, rb_alive_.linearVelocity.y);
            }
        }

        private void Die()
        {
            alive_go_.SetActive(false);
            broken_top_go_.SetActive(true);
            broken_bottom_go_.SetActive(true);

            broken_top_go_.transform.position = alive_go_.transform.position;
            broken_bottom_go_.transform.position = alive_go_.transform.position;
            
            rb_broken_bottom_.linearVelocity=new Vector2(KnockBackForce.x* player_facing_direction_,KnockBackForce.y);
            rb_broken_top_.linearVelocity=new Vector2(KnockBackDeathForce.x * player_facing_direction_,KnockBackDeathForce.y);
            rb_broken_top_.AddTorque(KnockBackDeathTorque*-player_facing_direction_,ForceMode2D.Impulse);
        }
    }
}
