using System;
using Characters.Player;
using ExTools;
using Scenes.InteractiveObject;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Android;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.iOS;
using UnityEngine.InputSystem.XInput;

namespace UI
{
    public class SignUI : MonoBehaviour
    {
        private PlayerInputHandler player_input_handler_;
        public GameObject sign_sprite_;
        private bool can_press_;
        private Animator animator_;
        public Transform player_;
        private SpriteRenderer sprite_renderer_;
        private bool is_active_;
        
        private Vector3 initial_sign_local_scale_;

        private IInteractable target_item_;

        private void Awake()
        {
            animator_ = sign_sprite_.GetComponent<Animator>();
            if (!player_) player_ = transform.root;

            player_input_handler_ = player_.GetComponent<PlayerInputHandler>();
            sprite_renderer_ = sign_sprite_.GetComponent<SpriteRenderer>();
            
            if (sign_sprite_ != null)
            {
                initial_sign_local_scale_ = sign_sprite_.transform.localScale;
            }
        }

        private void OnEnable()
        {
            InputSystem.onActionChange += OnActionChange;
        }

        private void OnActionChange(object obj, InputActionChange action_change)
        {
            if (action_change == InputActionChange.ActionStarted)
            {
                var device = ((InputAction)obj).activeControl.device;

                if (device is Keyboard)
                    animator_.SetBool("Keyboard".ToAnimatorHash(), true);
                else if (device is DualShockGamepad)
                    animator_.SetBool("PS".ToAnimatorHash(), true);
                else if (device is XInputController)
                    animator_.SetBool("Xbox".ToAnimatorHash(), true);
                else if (device is Gamepad)
                    // fallback: 其他类型手柄（Switch Pro, Generic 等）
                    animator_.SetBool("GenericPad".ToAnimatorHash(), true);
            }
        }

        private void Update()
        {
            if (can_press_ && !is_active_)
            {
                sprite_renderer_.enabled = true;
                is_active_ = true;
                
                float playerDirection = Mathf.Sign(player_.localScale.x);
                
                sign_sprite_.transform.localScale = new Vector3(
                    Mathf.Abs(initial_sign_local_scale_.x) * playerDirection,
                    initial_sign_local_scale_.y,
                    initial_sign_local_scale_.z
                );
            }

            if (player_input_handler_.ConfirmInput && can_press_)
            {
                target_item_.TriggerAction();
                
                player_input_handler_.UseConfirmInput();

                if (!target_item_.IsInteractive)
                {
                    can_press_ = false;
                    ResetAnimation();
                    sprite_renderer_.enabled = false;
                    is_active_ = false;
                }
            }
        }

        private void LateUpdate()
        {
            sign_sprite_.transform.rotation = Quaternion.identity;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("Interactable"))
            {
                if (other.GetComponent<IInteractable>()?.IsInteractive == false)
                {
                    return;
                }
                can_press_ = true;
                animator_.SetBool("Active".ToAnimatorHash(), true);
                target_item_=other.GetComponent<IInteractable>();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Interactable"))
            {
                can_press_ = false;
                ResetAnimation();
                sprite_renderer_.enabled = false;
                is_active_ = false;
            }
        }

        private void ResetAnimation()
        {
            animator_.SetBool("Active".ToAnimatorHash(), false);
            animator_.SetBool("Keyboard".ToAnimatorHash(), false);
            animator_.SetBool("PS".ToAnimatorHash(), false);
            animator_.SetBool("Xbox".ToAnimatorHash(), false);
        }

        private void OnDisable()
        {
            InputSystem.onActionChange -= OnActionChange;
        }
    }
}