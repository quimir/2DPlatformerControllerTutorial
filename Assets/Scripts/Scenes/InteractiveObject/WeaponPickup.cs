using System;
using Characters.Particle;
using Characters.Weapons.Data;
using Manager;
using UI;
using UI.Data;
using UI.PlayerWeapon;
using UnityEngine;

namespace Scenes.InteractiveObject
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class WeaponPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private WeaponData_SO weapon_data_so_;

        private BoxCollider2D box_collider_;

        [SerializeField] private SpriteRenderer sprite_render_;

        public WeaponSwapUI_SO ui_so_;

        private void Awake()
        {
            box_collider_ = GetComponent<BoxCollider2D>();

            if (sprite_render_==null)
            {
                sprite_render_=GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void OnEnable()
        {
#if UNITY_EDITOR
            if (weapon_data_so_ != null) Initialize(weapon_data_so_);
#endif
        }

        private void Start()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return;
#endif
            Initialize(weapon_data_so_);
            ui_so_.OnCloseSwapUI.AddListener(OnWeaponCancel);
        }

        private void OnWeaponCancel()
        {
            is_interactive_ = true;
        }

        public void Initialize(WeaponData_SO data)
        {
            weapon_data_so_ = data;
            if (sprite_render_ && weapon_data_so_)
            {
                sprite_render_.sprite = weapon_data_so_.GetWeaponIcon();
                AdjustSpriteToCollider();
            }

            is_interactive_ = true;
        }

        private void AdjustSpriteToCollider()
        {
            if (!sprite_render_ || !sprite_render_.sprite || !box_collider_) return;
            
            transform.localScale = Vector3.one;
            // 将子对象的本地缩放重置为1，以获取原始尺寸进行计算
            sprite_render_.transform.localScale = Vector3.one;
        
            // 获取Sprite的原始尺寸（单位：世界单位）
            Vector2 sprite_size = sprite_render_.sprite.bounds.size;

            if (sprite_size.x == 0 || sprite_size.y == 0)
            {
                return;
            }

            // 获取BoxCollider2D的尺寸 (现在它不受父对象Scale影响，是真实尺寸)
            Vector2 collider_size = box_collider_.size;
        
            // 计算宽高比 (这部分逻辑完全不变)
            float sprite_aspect_ratio = sprite_size.x / sprite_size.y;
            float collider_aspect_ratio = collider_size.x / collider_size.y;

            float scale_factor;

            if (sprite_aspect_ratio > collider_aspect_ratio)
            {
                scale_factor = collider_size.x / sprite_size.x;
            }
            else
            {
                scale_factor = collider_size.y / sprite_size.y;
            }

            // 将计算出的缩放应用到子对象上！
            sprite_render_.transform.localScale = new Vector3(scale_factor, scale_factor, 1);
        }

        private bool is_interactive_ = true;

        public bool IsInteractive => is_interactive_;

        public void TriggerAction()
        {
            if (!IsInteractive) return;
            
            ui_so_.OnOpenSwapUI.Invoke(weapon_data_so_,gameObject);

            is_interactive_ = false;
        }

        private void OnDisable()
        {
            ui_so_.OnCloseSwapUI.RemoveListener(OnWeaponCancel);
        }
    }
}