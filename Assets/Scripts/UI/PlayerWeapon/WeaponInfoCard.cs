using System.Collections;
using System.Collections.Generic;
using System.Text;
using Characters.Weapons.Data;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponInfoCard : MonoBehaviour
    {
        [SerializeField] private Image weaponIcon;
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private TextMeshProUGUI descriptionText;
    
        [Header("对象池相关")]
        [SerializeField] private RectTransform statsContent; // StatsScrollView 的 Content
        [SerializeField] private GameObject statTextPrefab; // 用于显示单条属性的文本预制件
        
        // 用于追踪当前正在使用的、从池中取出的对象
        private readonly List<GameObject> activeStatObjects_ = new();

        /// <summary>
        /// Populates the weapon information card with data from the provided weapon.
        /// Displays the weapon icon, name, description, and relevant stats.
        /// </summary>
        /// <param name="data">The WeaponData_SO object containing detailed weapon information to populate the card.</param>
        public void Populate(WeaponData_SO data)
        {
            if (!data)
            {
                gameObject.SetActive(false);
                return;
            }
            gameObject.SetActive(true);

            weaponIcon.sprite = data.GetWeaponIcon();
            weaponNameText.text = data.WeaponName;
            descriptionText.text = FormatDescription(data.Description, data.Highlights);
            
            foreach (var statObject in activeStatObjects_)
            {
                // 返回池中
                GameObjectInstanceManager.Instance.ReturnGameObjectInstance(statTextPrefab, statObject);
            }
            activeStatObjects_.Clear();

            // 2. 从池中取出新的对象来显示属性
            if (data.Stats != null)
            {
                foreach (var stat in data.Stats)
                {
                    GameObject statInstance = GameObjectInstanceManager.Instance.CreateGameObjectInstance(
                        statTextPrefab, 
                        Vector2.zero, // 位置由 Layout Group 管理，给个默认值即可
                        Quaternion.identity, 
                        statsContent
                    );

                    var statTmp = statInstance.GetComponent<TextMeshProUGUI>();
                    if (statTmp)
                    {
                        statTmp.text = $"{stat.StatName}: {stat.StatValue}";
                    }
                
                    // 将新取出的对象加入追踪列表
                    activeStatObjects_.Add(statInstance);
                }
            }
        }

        private IEnumerator AutoScrollView(ScrollRect scroll_rect)
        {
            yield return new WaitForSecondsRealtime(0.5f); // 等待UI稳定
            if (scroll_rect.verticalNormalizedPosition < 1f) yield break; // 如果内容没超出就不滚动

            float duration = 1.5f;
            float time = 0;
            while (time < duration)
            {
                // 从上到下
                scroll_rect.verticalNormalizedPosition = Mathf.Lerp(1f, 0f, time / duration);
                time += Time.unscaledDeltaTime; // 使用 unscaledDeltaTime 因为游戏已暂停
                yield return null;
            }
            // 再从下到上
            time = 0;
            while (time < duration)
            {
                scroll_rect.verticalNormalizedPosition = Mathf.Lerp(0f, 1f, time / duration);
                time += Time.unscaledDeltaTime;
                yield return null;
            }
        }


        private string FormatDescription(string originalText, List<KeywordHighlight> highlights)
        {
            if (string.IsNullOrEmpty(originalText)) return "";
            if (highlights == null || highlights.Count == 0) return originalText;

            var sb = new StringBuilder(originalText);

            // 处理关键字高亮
            foreach (var highlight in highlights)
            {
                var colorHex = ColorUtility.ToHtmlStringRGB(highlight.HighlightColor);
                sb.Replace(highlight.Keyword, $"<color=#{colorHex}>{highlight.Keyword}</color>");
            }

            // 在这里也可以添加对图标的处理，例如将 "[ICON_FIRE]" 替换为 "<sprite name=\"fire_icon\">"
            // 这需要你预先在 TextMeshPro 中创建 Sprite Asset
            // sb.Replace("[ICON_FIRE]", "<sprite name=\"fire_icon\">");

            return sb.ToString();
        }
    }
}