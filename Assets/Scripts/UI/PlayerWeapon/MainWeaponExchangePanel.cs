using System;
using System.Collections;
using Characters.Particle;
using Characters.Weapons.Data;
using Manager;
using NUnit.Framework.Constraints;
using UI.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI.PlayerWeapon
{
    public class MainWeaponExchangePanel : MonoBehaviour
    {
        [Header("子面板引用")] [SerializeField] private WeaponDisplayPanel display_panel_;
        [SerializeField] private WeaponButtonPanel button_panel_;
        [SerializeField] private GameObject mask_bg_;
        [SerializeField] private GameObject main_weapon_exchange_panel_;

        [Header("事件通道")] [SerializeField] private WeaponSwapStateChannel_SO state_channel_;
        [SerializeField] private WeaponButtonActionChannel_SO action_channel_;
        [SerializeField] private WeaponSwapUI_SO ui_data_;

        [Header("输入系统")] [SerializeField] private PlayerInput player_input_;

        private InputAction navigate_action_, submit_action_, cancel_action_;
        private WeaponData_SO pending_weapon_data_;
        private GameObject source_pickup_object_;
        private bool is_processing_ = false;

        private float origin_time_scale_;
        private InputActionMap original_action_map_;

        private void Awake()
        {
            if (!player_input_) player_input_ = GameObject.FindWithTag("Player")?.GetComponent<PlayerInput>();
        }

        private void Start()
        {
            main_weapon_exchange_panel_.SetActive(false);
            if (mask_bg_) mask_bg_.SetActive(false);
        }

        private void OnEnable()
        {
            if (action_channel_) action_channel_.OnButtonActionRequested += HandleButtonAction;

            ui_data_.OnOpenSwapUI.AddListener(Open);

            state_channel_.OnSlotSelected += HandleSlotChange;
        }

        private void HandleSlotChange(int obj)
        {
            if (obj==-1)
            {
                return;
            }

            if (state_channel_.CurrentState==WeaponSwapState.kChoosing)
            {
                var current_state = obj == 0 ? WeaponSwapState.kConfirmingLeft : WeaponSwapState.kConfirmingRight;
                state_channel_.NotifyStateChanged(current_state);
            }
            else if(state_channel_.CurrentState==WeaponSwapState.kConfirmingLeft)
            {
                if (obj==0)
                {
                    return;
                }
                
                state_channel_.NotifyStateChanged(WeaponSwapState.kChoosing);
            }
            else if (state_channel_.CurrentState==WeaponSwapState.kConfirmingRight)
            {
                if (obj==1)
                {
                    return;
                }

                state_channel_.NotifyStateChanged(WeaponSwapState.kChoosing);
            }
        }

        private void OnDisable()
        {
            if (action_channel_) action_channel_.OnButtonActionRequested -= HandleButtonAction;

            ui_data_.OnOpenSwapUI.RemoveListener(Open);
            
            state_channel_.OnSlotSelected -= HandleSlotChange;
        }

        private void UnbindInputActions()
        {
            if (!player_input_ || player_input_.currentActionMap.name != "UI") return;

            navigate_action_.performed -= OnNavigate;
            submit_action_.performed -= OnSubmit;
            cancel_action_.performed -= OnCancel;

            player_input_.SwitchCurrentActionMap(original_action_map_.name);
        }

        public void Open(WeaponData_SO new_weapon, GameObject pickup_object)
        {
            if (is_processing_) return;

            origin_time_scale_ = Time.timeScale;
            Time.timeScale = 0f;
            pending_weapon_data_ = new_weapon;

            source_pickup_object_ = pickup_object;

            state_channel_?.Reset();

            main_weapon_exchange_panel_.SetActive(true);

            if (display_panel_)
                display_panel_.Initialize(new_weapon, PlayerWeaponManager.Instance.PrimaryWeaponData,
                    PlayerWeaponManager.Instance.SecondaryWeaponData);

            if (mask_bg_) mask_bg_.SetActive(true);

            state_channel_?.NotifyStateChanged(WeaponSwapState.kChoosing);

            BindInputActions();
        }

        public void Close()
        {
            if (display_panel_) display_panel_.ResetAllPositions();

            main_weapon_exchange_panel_.SetActive(false);

            if (mask_bg_) mask_bg_.SetActive(false);

            Time.timeScale = origin_time_scale_;
            is_processing_ = false;

            state_channel_?.NotifySwapCancelled();

            ui_data_.OnCloseSwapUI?.Invoke();

            UnbindInputActions();
        }

        private void BindInputActions()
        {
            if (!player_input_) return;

            original_action_map_ = player_input_.currentActionMap;
            player_input_.SwitchCurrentActionMap("UI");
            navigate_action_ = player_input_.actions["Navigate"];
            submit_action_ = player_input_.actions["Submit"];
            cancel_action_ = player_input_.actions["Cancel"];

            navigate_action_.performed += OnNavigate;
            submit_action_.performed += OnSubmit;
            cancel_action_.performed += OnCancel;
        }

        private void OnNavigate(InputAction.CallbackContext context)
        {
            if (is_processing_ || state_channel_ == null) return;

            var x = context.ReadValue<Vector2>().x;
            if (Mathf.Abs(x) < 0.5f) return;

            var current_state = state_channel_.CurrentState;

            if (x < 0)
            {
                if (current_state == WeaponSwapState.kChoosing)
                {
                    state_channel_.NotifySlotSelected(0);
                    state_channel_.NotifyStateChanged(WeaponSwapState.kConfirmingLeft);
                }
                else if (current_state == WeaponSwapState.kConfirmingRight)
                {
                    state_channel_.Reset();
                    state_channel_.NotifyStateChanged(WeaponSwapState.kChoosing);
                }
            }
            else
            {
                if (current_state == WeaponSwapState.kChoosing)
                {
                    state_channel_.NotifySlotSelected(1);
                    state_channel_.NotifyStateChanged(WeaponSwapState.kConfirmingRight);
                }
                else if (current_state == WeaponSwapState.kConfirmingLeft)
                {
                    state_channel_.Reset();
                    state_channel_.NotifyStateChanged(WeaponSwapState.kChoosing);
                }
            }
        }

        private void OnCancel(InputAction.CallbackContext obj)
        {
            if (is_processing_) return;

            HandleButtonAction(ButtonActionType.kCancel);
        }

        private void OnSubmit(InputAction.CallbackContext context)
        {
            if (is_processing_) return;

            HandleButtonAction(ButtonActionType.kConfirm);
        }

        private void HandleButtonAction(ButtonActionType obj)
        {
            switch (obj)
            {
                case ButtonActionType.kConfirm:
                    ConfirmSwap();
                    break;
                case ButtonActionType.kCancel:
                    CancelSwap();
                    break;
            }
        }

        private void CancelSwap()
        {
            if (!state_channel_) return;

            if (state_channel_.CurrentState == WeaponSwapState.kChoosing)
                Close();
            else
                state_channel_.NotifyStateChanged(WeaponSwapState.kChoosing);
        }

        private void ConfirmSwap()
        {
            if (!state_channel_ || !state_channel_.CanConfirm)
            {
                Debug.LogWarning("无法确认交换：未选择槽位");
                return;
            }

            var slot_index = state_channel_.SelectedSlot;
            StartCoroutine(ExecuteSwapCoroutine(slot_index));
        }

        private IEnumerator ExecuteSwapCoroutine(int slotIndex)
        {
            is_processing_ = true;

            if (display_panel_) yield return StartCoroutine(display_panel_.ExecuteSwapAnimation(slotIndex));

            var old_weapon_data = PlayerWeaponManager.Instance.EquipWeapon(pending_weapon_data_, slotIndex);
            if (old_weapon_data) PlayerWeaponManager.Instance.DropWeapon(old_weapon_data);

            if (source_pickup_object_)
            {
                var pooled_effect = source_pickup_object_.GetComponent<PooledEffect>();
                if (pooled_effect?.OriginPrefab)
                {
                    GameObjectInstanceManager.Instance.ReturnGameObjectInstance(pooled_effect.OriginPrefab,
                        source_pickup_object_);
                }
                else
                {
                    Debug.LogWarning($"对象 '{source_pickup_object_.name}' 不是池化对象，直接销毁");
                    Destroy(source_pickup_object_);
                }
            }

            state_channel_?.NotifyWeaponSwapped(pending_weapon_data_, slotIndex);

            yield return new WaitForSecondsRealtime(0.3f);
            Close();
        }
    }
}