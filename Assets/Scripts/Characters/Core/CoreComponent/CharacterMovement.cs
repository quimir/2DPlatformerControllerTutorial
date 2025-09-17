using System;
using Characters.Core.ComponentInterface;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public class CharacterMovement : CharacterComponent,IFacingProvider
    {
        public Rigidbody2D Rigidbody { get; private set; }
        
        public Vector2 CurrentVelocity { get; private set; }
        
        public bool CanSetVelocity { get; set; } = true;
        
        private Vector2 work_space_;

        [Tooltip("翻转判断，右为1，左为-1")] public int FacingDirection { get; private set; } = 1;
        public event Action<int> OnFacingChanged;

        private void Start()
        {
            FacingDirection = 1;
            CanSetVelocity = true;
        }

        protected override void OnAwake()
        {
            Rigidbody = GetComponentInParent<Rigidbody2D>();
        }

        public void SetVelocityZero()
        {
            Rigidbody.linearVelocity = Vector2.zero;
            CurrentVelocity = Vector2.zero;
        }

        public void SetVelocityX(float velocity)
        {
            work_space_.Set(velocity, Rigidbody.linearVelocityY);
            SetFinalVelocity();
        }

        public void SetVelocityY(float velocity)
        {
            work_space_.Set(Rigidbody.linearVelocityX, velocity);
            SetFinalVelocity();
        }

        public void AddForceY(float force)
        {
            Rigidbody.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        }

        public void ApplyKnockback(Vector3 direction, float fore, ForceMode2D mode=ForceMode2D.Impulse)
        {
            if (Rigidbody)
            {
                Rigidbody.AddForce(direction*fore,mode);
            }
        }

        public void SetVelocity(float velocity, Vector2 direction)
        {
            work_space_ = direction * velocity;
            SetFinalVelocity();
        }

        public void SetVelocity(float velocity, Vector2 angle, int direction)
        {
            angle.Normalize();
            work_space_.Set(angle.x * velocity * direction, angle.y * velocity);
            SetFinalVelocity();
        }

        protected override void OnFixedUpdate()
        {
            base.OnFixedUpdate();
            
            CurrentVelocity = Rigidbody.linearVelocity;
        }

        public void SetFinalVelocity()
        {
            if (CanSetVelocity)
            {
                Rigidbody.linearVelocity = work_space_;
                CurrentVelocity = work_space_;
            }
        }
        
        /// <summary>
        /// Determines whether the player character should flip its facing direction based on the input value.
        /// </summary>
        /// <param name="x_input">The horizontal input value indicating direction. Positive values represent right,
        /// and negative values represent left.</param>
        public void CheckShouldFlip(float x_input)
        {
            // 防止精度所带来的误差
            if (Mathf.Approximately(x_input, 0.0f)) return;

            var new_direction = (int)Mathf.Sign(x_input);

            if (new_direction != FacingDirection) Flip();
        }
        
        public void Flip()
        {
            FacingDirection *= -1;
            transform.root.Rotate(0f,180f,0f);
            OnFacingChanged?.Invoke(FacingDirection);
        }
    }
}
