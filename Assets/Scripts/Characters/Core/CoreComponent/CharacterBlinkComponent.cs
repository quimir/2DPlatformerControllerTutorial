using System;
using System.Collections;
using UnityEngine;

namespace Characters.Core.CoreComponent
{
    public class CharacterBlinkComponent : CharacterComponent
    {
        private Renderer render_;
        private Color original_color_;
        private Coroutine blink_coroutine_;

        [SerializeField] [Tooltip("闪缩的目标源，如果不指定默认为父类的Render")]
        private Transform target_;

        // 可以作为一个可调参数，控制最暗时的透明度
        [SerializeField] [Range(0f, 1f)] private float min_alpha_ = 0.3f;

        private void Start()
        {
            render_ = target_ ? target_.GetComponent<Renderer>() : transform.root.GetComponent<SpriteRenderer>();
            if (render_ != null) original_color_ = render_.material.color;
        }

        public void StartBlinking(float duration, int blinks)
        {
            if (!render_ || blinks <= 0 || duration <= 0)
            {
                // 如果参数无效，确保恢复原始状态
                StopBlinking();
                return;
            }

            if (blink_coroutine_ != null) StopCoroutine(blink_coroutine_);

            blink_coroutine_ = StartCoroutine(BlinkCoroutine(duration, blinks));
        }

        public void StopBlinking()
        {
            if (blink_coroutine_ != null)
            {
                StopCoroutine(blink_coroutine_);
                blink_coroutine_ = null;
            }

            if (render_) render_.material.color = original_color_;
        }

        private IEnumerator BlinkCoroutine(float duration, int blinks)
        {
            var elapsed_time = 0f;
            // 关键改动：使用一个从0到duration的主计时器

            try
            {
                while (elapsed_time < duration)
                {
                    // 1. 计算当前时间进度占单次闪烁所需时间的比例
                    //    Mathf.PingPong(t, length) 会在 [0, length] 之间来回摆动
                    //    我们希望一次完整的闪烁 (不透明 -> 透明 -> 不透明) 完成
                    //    我们设定摆动的 "length" 为 1，代表从 0 -> 1 -> 0 的一个完整周期
                    //    (elapsed_time / duration) 是总进度的百分比 (0 到 1)
                    //    乘以 blinks，意味着在总时长内，我们希望完成 blinks 次这样的摆动
                    var pingpong_value = Mathf.PingPong(elapsed_time / duration * blinks * 2, 1.0f);

                    // 2. 将 [0, 1] 的摆动值映射到 [min_alpha, original_alpha]
                    //    当 pingpong_value 为 0 时 (周期的开始和结束)，alpha 为原始值
                    //    当 pingpong_value 为 1 时 (周期的中点)，alpha 为最小值
                    var target_alpha = Mathf.Lerp(original_color_.a, min_alpha_, pingpong_value);

                    render_.material.color = new Color(original_color_.r, original_color_.g, original_color_.b,
                        target_alpha);

                    elapsed_time += Time.deltaTime;
                    yield return null;
                }
            }
            finally
            {
                // 无论协程因为什么原因结束（正常完成或被StopCoroutine），都确保恢复原始颜色
                if (render_) render_.material.color = original_color_;
                blink_coroutine_ = null;
            }
        }

        private void OnDestroy()
        {
            if (render_ != null) render_.material.color = original_color_;
        }
    }
}