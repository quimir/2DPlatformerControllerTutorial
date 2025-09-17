using System;
using Characters.Weapons.Data;
using UI;
using UI.PlayerWeapon;
using UnityEngine;

namespace Scenes.InteractiveObject
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class WeaponPickup : MonoBehaviour,IInteractable
    {
        [SerializeField] private WeaponData_SO weapon_data_so_;

        private SpriteRenderer sprite_renderer_;

        private void Awake()
        {
            sprite_renderer_ = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            Initialize(weapon_data_so_);
            WeaponSwapUIManager.Instance.OnSwapUIClosed += OnWeaponCancel;
        }

        private void OnWeaponCancel()
        {
            is_interactive_ = true;
        }

        public void Initialize(WeaponData_SO data)
        {
            weapon_data_so_ = data;
            if (sprite_renderer_ && weapon_data_so_)
            {
                sprite_renderer_.sprite = weapon_data_so_.GetWeaponIcon();
            }
        }

        private bool is_interactive_ = true;

        public bool IsInteractive => is_interactive_;
        public void TriggerAction()
        {
            if (!IsInteractive)
            {
                return;
            }
            
            WeaponSwapUIManager.Instance.OpenSwapUI(weapon_data_so_,null);

            is_interactive_ = false;
        }

        private void OnDisable()
        {
            WeaponSwapUIManager.Instance.OnSwapUIClosed -= OnWeaponCancel;
        }
    }
}
