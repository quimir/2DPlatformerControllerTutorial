using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityTimer;

namespace Characters.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerInputHandler : MonoBehaviour
    {
        public PlayerInput player_input;
        private Camera camera_;

        private Vector2 RawMovementInput { get; set; }

        public Vector2 RawDashDirectionInput { get; private set; }
        

        [SerializeField] private Vector2 normalized_movement_input_;

        /// <summary>
        /// Represents the normalized movement input for the player in a two-dimensional vector.
        /// This property returns a Vector2 where the X and Y components of the input are normalized
        /// to ensure they are within the range of -1 to 1, allowing consistent input handling
        /// regardless of input magnitude or direction.
        /// It is primarily used to process user input for movement in player state logic.
        /// </summary>
        public Vector2 NormalizedMovementInput => normalized_movement_input_;

        public bool JumpInput { get; private set; }

        [SerializeField] private float input_hold_time_ = 0.2f;
        public bool JumpInputStop { get; private set; }

        public bool GrabInput { get; private set; }

        public bool DashInput { get; private set; }

        public bool DashInputStop { get; private set; }

        private Dictionary<CombatInputs, bool> attack_inputs_;

        public IReadOnlyDictionary<CombatInputs, bool> AttackInputs => attack_inputs_;
        
        public bool ConfirmInput { get;private set; }

        private InputAction move_action_;
        private InputAction dash_direction_;
        private InputAction confirm_action_;
        
        [SerializeField] private float confirm_input_hold_time_ = 0.2f;

        private void Awake()
        {
            if (!player_input) player_input = GetComponent<PlayerInput>();

            camera_ = Camera.main;

            attack_inputs_ = new Dictionary<CombatInputs, bool>();

            var input_types = Enum.GetValues(typeof(CombatInputs));

            foreach (CombatInputs input_type in input_types)
            {
                attack_inputs_.Add(input_type,false);
            }
        }

        private void Start()
        {
            move_action_ = player_input.actions["Move"];
            var jump_action = player_input.actions["Jump"];
            if (jump_action != null)
            {
                jump_action.started += OnJumpStarted;
                jump_action.canceled += OnJumpCanceled;
            }

            var grab_action = player_input.actions["Grab"];
            if (grab_action != null)
            {
                grab_action.started += OnGrabStarted;
                grab_action.canceled += OnGrabCanceled;
            }

            var dash_action = player_input.actions["Dash"];
            if (dash_action != null)
            {
                dash_action.started += OnDashInput;
                dash_action.canceled += OnDashInput;
            }
            
            dash_direction_ = player_input.actions["DashDirection"];
            confirm_action_=player_input.actions["Confirm"];

            if (confirm_action_!=null)
            {
                confirm_action_.started += OnConfirm;
                confirm_action_.canceled += OnConfirmCancel;
            }
        }

        private void OnConfirmCancel(InputAction.CallbackContext obj)
        {
            Timer.Register(confirm_input_hold_time_, () => ConfirmInput = false);
        }

        private void OnConfirm(InputAction.CallbackContext obj)
        {
            ConfirmInput = true;
        }

        public void UseConfirmInput()
        {
            ConfirmInput = false;
        }

        private void Update()
        {
            UpdateMoveInput();
        }
        
        public void OnDashDirectionChanged(InputAction.CallbackContext context)
        {
            if (dash_direction_==null)
            {
                return;
            }
            var dash_input = dash_direction_.ReadValue<Vector2>();

            if (player_input.currentControlScheme == "Keyboard&Mouse")
            {
                Vector3 mouse_position = dash_input;
                
                // 计算从相机到玩家所在平面的距离
                float plane_z = transform.position.z; // 获取玩家的Z坐标
                float distance_from_camera = Mathf.Abs(camera_.transform.position.z - plane_z);
                mouse_position.z = distance_from_camera;

                Vector3 world_point = camera_.ScreenToWorldPoint(mouse_position);

                // 计算从玩家指向鼠标世界位置的方向向量
                RawDashDirectionInput = (Vector2)(world_point - transform.position); // 结果转换为 Vector2
            }
            else if (player_input.currentControlScheme == "Gamepad")
            {
                // 手柄输入保持不变
                RawDashDirectionInput = dash_input;
            }
        }

        public void OnPrimaryAttackInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                attack_inputs_[CombatInputs.kPrimary] = true;
            }

            if (context.canceled)
            {
                attack_inputs_[CombatInputs.kPrimary] = false;
            }
        }

        public void OnSecondaryAttackInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                attack_inputs_[CombatInputs.kSecondary] = true;
            }

            if (context.canceled)
            {
                attack_inputs_[CombatInputs.kSecondary] = false;
            }
        }

        private void UpdateMoveInput()
        {
            RawMovementInput = move_action_.ReadValue<Vector2>();

            normalized_movement_input_ = RawMovementInput;

            const float deadZone = 0.1f; // 设置一个小的死区
            normalized_movement_input_.x =
                Mathf.Abs(RawMovementInput.x) > deadZone ? Mathf.Sign(RawMovementInput.x) : 0f;
            // Y轴同理
            normalized_movement_input_.y =
                Mathf.Abs(RawMovementInput.y) > deadZone ? Mathf.Sign(RawMovementInput.y) : 0f;
        }

        public void OnJumpStarted(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                JumpInput = true;
                JumpInputStop = false;
                Timer.Register(input_hold_time_, () => JumpInput = false);
            }
        }

        public void OnJumpCanceled(InputAction.CallbackContext context)
        {
            if (context.canceled) JumpInputStop = true;
        }

        public void OnGrabStarted(InputAction.CallbackContext context)
        {
            if (context.started) GrabInput = true;
        }

        public void OnGrabCanceled(InputAction.CallbackContext context)
        {
            if (context.canceled) GrabInput = false;
        }

        public void OnDashInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                DashInput = true;
                DashInputStop = false;
                Timer.Register(input_hold_time_, () => DashInput = false);
            }
            else if (context.canceled)
            {
                DashInputStop = true;
            }
        }

        public void UseDashInput()
        {
            DashInput = false;
        }

        public void UseJumpInput()
        {
            JumpInput = false;
        }

        private void OnDestroy()
        {
            var jump_action = player_input.actions["Jump"];
            jump_action.started -= OnJumpStarted;
            jump_action.canceled -= OnJumpCanceled;

            var grab_action = player_input.actions["Grab"];
            grab_action.started -= OnGrabStarted;
            grab_action.canceled -= OnGrabCanceled;

            var dash_action = player_input.actions["Dash"];
            dash_action.started -= OnDashInput;
            dash_action.canceled -= OnDashInput;
        }
    }

    public enum CombatInputs
    {
        kPrimary,
        kSecondary,
    }
}