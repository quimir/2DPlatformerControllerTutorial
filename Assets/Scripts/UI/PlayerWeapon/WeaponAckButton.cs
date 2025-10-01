using System;
using TMPro;
using UI.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponAckButton : MonoBehaviour
    {
        [Header("UI组件")] [SerializeField] private TextMeshProUGUI button_text_;
        [SerializeField] private InputGlyphController glyph_controller_;
        [SerializeField] private Button button_;
        [SerializeField] private Image button_image_;

        private WeaponButtonConfig_SO config_;
        private WeaponSwapStateChannel_SO state_channel_;
        private WeaponButtonActionChannel_SO action_channel_;

        private void Awake()
        {
            if (!button_)
            {
                button_ = GetComponent<Button>();
            }

            if (!button_text_)
            {
                button_text_ = GetComponentInChildren<TextMeshProUGUI>();
            }

            if (!glyph_controller_)
            {
                glyph_controller_ = GetComponentInChildren<InputGlyphController>();
            }
        }

        public void Initialize(WeaponButtonConfig_SO config, WeaponSwapStateChannel_SO state_channel,
            WeaponButtonActionChannel_SO action_channel)
        {
            config_ = config;
            state_channel_ = state_channel;
            action_channel_ = action_channel;

            if (button_text_)
            {
                button_text_.text = config_.DefaultText;
            }

            if (glyph_controller_ && glyph_controller_.GlyphMap)
            {
                glyph_controller_.GlyphMap = config_.GlyphMap;
            }

            if (button_)
            {
                button_.onClick.RemoveAllListeners();
                button_.onClick.AddListener(OnButtonClicked);
            }

            UpdateInteractability();
        }

        public void UpdateInteractability()
        {
            if (!button_)
            {
                return;
            }
            
            button_.interactable = CanExecuteAction();
        }

        private void OnButtonClicked()
        {
            if (!CanExecuteAction())
            {
                ShowWarning();
                return;
            }
            
            action_channel_?.RequestAction(config_.ActionType);
        }

        private void ShowWarning()
        {
            if (config_.ShowWarningOnInvalid)
            {
                Debug.LogWarning($"[WeaponButton] {config_.WarningMessage}");
            }
        }

        private bool CanExecuteAction()
        {
            if (!state_channel_||!config_)
            {
                return false;
            }

            if (config_.RequiresSlotSelected)
            {
                return state_channel_.CanConfirm;
            }

            return true;
        }
    }
}
