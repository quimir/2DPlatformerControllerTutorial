using System;
using System.Collections.Generic;
using UI.Data;
using UnityEngine;

namespace UI.PlayerWeapon
{
    public class WeaponButtonPanel : MonoBehaviour
    {
        [Header("预制体")] [SerializeField] private GameObject button_prefab_;

        [Header("按钮配置列表")] [SerializeField] private List<WeaponButtonConfig_SO> button_configs_;

        [Header("事件通道")] [SerializeField] private WeaponSwapStateChannel_SO state_channel_;
        [SerializeField] private WeaponButtonActionChannel_SO action_channel_;

        private readonly List<WeaponAckButton> active_buttons_ = new();

        private void Start()
        {
            InitializeButtons();
        }

        private void OnEnable()
        {
            if (state_channel_)
            {
                state_channel_.OnStateChanged += UpdateButtonStates;
            }
        }

        private void OnDisable()
        {
            if (state_channel_)
            {
                state_channel_.OnStateChanged -= UpdateButtonStates;
            }
        }

        private void UpdateButtonStates(WeaponSwapState obj)
        {
            foreach (var button in active_buttons_)
            {
                button.UpdateInteractability();
            }
        }

        private void InitializeButtons()
        {
            foreach (var btn in active_buttons_)
            {
                if (btn)
                {
                    Destroy(btn.gameObject);
                }
            }
            
            active_buttons_.Clear();

            foreach (var config in button_configs_)
            {
                if (!config)
                {
                    continue;
                }

                GameObject btn_obj = Instantiate(button_prefab_, transform);
                WeaponAckButton ack_button = btn_obj.GetComponent<WeaponAckButton>();

                if (!ack_button)
                {
                    ack_button = btn_obj.AddComponent<WeaponAckButton>();
                }
                
                ack_button.Initialize(config, state_channel_, action_channel_);
                active_buttons_.Add(ack_button);
            }
        }
    }
}
