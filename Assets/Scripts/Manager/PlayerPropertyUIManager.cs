using System;
using Characters.Core;
using Characters.Core.CoreComponent;
using ExTools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Manager
{
    public class PlayerPropertyUIManager : SingletonMonoBehaviour<PlayerPropertyUIManager>
    {
        public Image HealthImage;
        public Image HealthDelayImage;
        public Image PowerImage;
        public void OnPlayerHealthEvent(CharacterHealthComponent health_component)
        {
            var persentage=health_component.CurrentHealth/health_component.MaxHealth;
            HealthImage.fillAmount = persentage;
        }

        private void Update()
        {
            if (HealthDelayImage.fillAmount>HealthImage.fillAmount)
            {
                HealthDelayImage.fillAmount -= Time.deltaTime;
            }
        }
    }
}
