using System;
using ExTools;
using ExTools.ObjectPool;
using Manager;
using UnityEngine;

namespace Characters.Player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerAfterImageSprite : MonoBehaviour
    {
        public Transform player;

        private SpriteRenderer sprite_render_;
        private SpriteRenderer player_sprite_render_;

        private Color color;
        [SerializeField]private float active_timer_ = 0.1f;
        private float time_activated_;
        private float alpha_;
        [SerializeField]private float alpha_set_ = 0.8f;
        [SerializeField] private float alpha_multiplier_ = 0.85f;

        private void Awake()
        {
            if (!player)
            {
                player = GameObject.FindGameObjectWithTag("Player").transform;
            }
            
            sprite_render_ = GetComponent<SpriteRenderer>();
            player_sprite_render_=player.GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            if (player)
            {
                alpha_ = alpha_set_;
                sprite_render_.sprite = player_sprite_render_.sprite;
                transform.position = player.position;
                transform.rotation = player.rotation;
                time_activated_ = Time.time;
            }
        }

        private void Update()
        {
            alpha_ *= alpha_multiplier_;
            color = new Color(1f, 1f, 1f, alpha_);

            sprite_render_.color = color;
            if (Time.time>=(time_activated_+active_timer_))
            {
                // Todo:将其返回对象池当中
                AfterImagePool.Instance.AddToPool(gameObject);
            }
        }
    }
}
